using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.CandidateDocuments;
using Application.UseCases.CandidateDocuments.Commands.DeleteCandidateDocument;
using Application.UseCases.CandidateDocuments.Commands.UploadCandidateDocument;
using Application.UseCases.CandidateDocuments.Queries.DownloadCandidateDocument;
using Application.UseCases.CandidateDocuments.Queries.ListCandidateDocuments;
using Contracts.CandidateDocumentDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route( "api/candidates/{candidateId:guid}/documents" )]
    [Route( "api/me/documents" )]
    public sealed class CandidateDocumentsController( CandidateDocumentMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [Authorize( Policy = nameof( PermissionName.CandidateDocumentView ) )]
        public async Task<ActionResult<IReadOnlyList<CandidateDocumentDto>>> List(
            [FromRoute] Guid? candidateId,
            [FromServices]
            IQueryHandlerWithResult<ListCandidateDocumentsQuery, IReadOnlyList<CandidateDocumentResult>> handler,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListCandidateDocumentsQuery query = new( candidateId, ActorId, offset, limit );
            OperationResult<IReadOnlyList<CandidateDocumentResult>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpPost]
        [Authorize( Policy = nameof( PermissionName.CandidateDocumentManage ) )]
        [Consumes( "multipart/form-data" )]
        [RequestSizeLimit( DocumentUpload.MaxBytes + 65536 )]
        public async Task<ActionResult<CandidateDocumentDto>> Upload(
            [FromRoute] Guid? candidateId,
            [FromForm] UploadCandidateDocumentForm form,
            [FromServices] ICommandHandlerWithResult<UploadCandidateDocumentCommand, CandidateDocumentResult> handler,
            CancellationToken cancellationToken
        )
        {
            await using Stream stream = form.File.OpenReadStream();
            DocumentUpload upload = new( stream, form.File.FileName, form.File.Length, form.Label );
            UploadCandidateDocumentCommand command = new( candidateId, ActorId, upload, cancellationToken );
            OperationResult<CandidateDocumentResult> result = await handler.HandleAsync( command );

            return result.Error is { } error
                ? this.ToProblem( error )
                : StatusCode( StatusCodes.Status201Created, mapper.ToDto( result.Value! ) );
        }

        [HttpGet( "{fileId:guid}" )]
        [Authorize( Policy = nameof( PermissionName.CandidateDocumentView ) )]
        public async Task<IActionResult> Download(
            [FromRoute] Guid? candidateId,
            Guid fileId,
            [FromServices] IQueryHandlerWithResult<DownloadCandidateDocumentQuery, CandidateDocumentDownload> handler,
            CancellationToken cancellationToken
        )
        {
            DownloadCandidateDocumentQuery query = new( candidateId, ActorId, fileId, cancellationToken );
            OperationResult<CandidateDocumentDownload> result = await handler.HandleAsync( query );
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            CandidateDocumentDownload download = result.Value!;
            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.CacheControl = "no-store";
            Response.RegisterForDispose( download.Content );

            return File( download.Content.Stream, download.ContentType, download.Name );
        }

        [HttpDelete( "{fileId:guid}" )]
        [Authorize( Policy = nameof( PermissionName.CandidateDocumentManage ) )]
        public async Task<IActionResult> Delete(
            [FromRoute] Guid? candidateId,
            Guid fileId,
            [FromServices] ICommandHandler<DeleteCandidateDocumentCommand> handler,
            CancellationToken cancellationToken
        )
        {
            DeleteCandidateDocumentCommand command = new( candidateId, ActorId, fileId, cancellationToken );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }

    public sealed class UploadCandidateDocumentForm
    {
        [Required]
        public IFormFile File { get; set; } = null!;

        public string? Label { get; set; }
    }
}