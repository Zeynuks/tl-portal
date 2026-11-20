using Application.UseCases.Files;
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
    [Tags( "Документы кандидата" )]
    [Route( "api/candidates/{candidateId:guid}/documents" )]
    [Route( "api/me/documents" )]
    public sealed class CandidateDocumentsController( CandidateDocumentMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить список документов кандидата" )]
        [EndpointDescription(
            "Маршрут /api/me/documents возвращает собственные документы. Маршрут с candidateId проверяет служебный доступ к профилю."
        )]
        [ProducesResponseType<IReadOnlyList<CandidateDocumentDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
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
        [EndpointSummary( "Загрузить документ кандидата" )]
        [EndpointDescription(
            "Принимает один файл PDF, PNG или JPEG до 10 МиБ и необязательную метку. Для своего профиля используйте /api/me/documents."
        )]
        [ProducesResponseType<CandidateDocumentDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status503ServiceUnavailable, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.CandidateDocumentManage ) )]
        [Consumes( "multipart/form-data" )]
        [RequestSizeLimit( FileUpload.MaxBytes + 65536 )]
        public async Task<ActionResult<CandidateDocumentDto>> Upload(
            [FromRoute] Guid? candidateId,
            [FromForm] UploadCandidateDocumentForm form,
            [FromServices] ICommandHandlerWithResult<UploadCandidateDocumentCommand, CandidateDocumentResult> handler,
            CancellationToken cancellationToken
        )
        {
            await using Stream stream = form.File.OpenReadStream();
            FileUpload upload = new( stream, form.File.FileName, form.File.Length );
            UploadCandidateDocumentCommand command = new( candidateId, ActorId, upload, form.Label, cancellationToken );
            OperationResult<CandidateDocumentResult> result = await handler.HandleAsync( command );

            return result.Error is { } error
                ? this.ToProblem( error )
                : StatusCode( StatusCodes.Status201Created, mapper.ToDto( result.Value! ) );
        }

        [HttpGet( "{fileId:guid}" )]
        [EndpointSummary( "Скачать документ кандидата" )]
        [EndpointDescription(
            "Файл должен быть прикреплён к доступному профилю кандидата."
        )]
        [ProducesResponseType<FileStreamResult>( StatusCodes.Status200OK, "application/pdf", "image/jpeg",
            "image/png" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status503ServiceUnavailable, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.CandidateDocumentView ) )]
        public async Task<IActionResult> Download(
            [FromRoute] Guid? candidateId,
            Guid fileId,
            [FromServices] IQueryHandlerWithResult<DownloadCandidateDocumentQuery, FileDownload> handler,
            CancellationToken cancellationToken
        )
        {
            DownloadCandidateDocumentQuery query = new( candidateId, ActorId, fileId, cancellationToken );
            OperationResult<FileDownload> result = await handler.HandleAsync( query );
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            FileDownload download = result.Value!;
            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.CacheControl = "no-store";
            Response.RegisterForDispose( download.Content );

            return File( download.Content.Stream, download.ContentType, download.Name );
        }

        [HttpDelete( "{fileId:guid}" )]
        [EndpointSummary( "Удалить документ кандидата" )]
        [EndpointDescription(
            "Удалить документ может загрузивший его пользователь или администратор с доступом к профилю. При действующих ссылках возвращается 409."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status403Forbidden, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status503ServiceUnavailable, "application/problem+json" )]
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