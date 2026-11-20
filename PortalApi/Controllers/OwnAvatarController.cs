using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Files;
using Contracts.IdentityDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Аватар" )]
    [Route( "api/me/profile/avatar" )]
    [Authorize]
    public sealed class OwnAvatarController( AvatarService avatars ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Скачать свой аватар" )]
        [EndpointDescription(
            "Возвращает изображение из профиля текущего аккаунта."
        )]
        [ProducesResponseType<FileStreamResult>( StatusCodes.Status200OK, "image/jpeg", "image/png" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status503ServiceUnavailable, "application/problem+json" )]
        public async Task<IActionResult> Download( CancellationToken cancellationToken )
        {
            OperationResult<FileDownload> result = await avatars.DownloadAsync( ActorId, cancellationToken );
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

        [HttpPut]
        [EndpointSummary( "Загрузить или заменить свой аватар" )]
        [EndpointDescription(
            "Принимает multipart/form-data с файлом JPEG или PNG до 5 МиБ. Возвращает идентификатор сохранённого файла."
        )]
        [ProducesResponseType<AvatarDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status503ServiceUnavailable, "application/problem+json" )]
        [Consumes( "multipart/form-data" )]
        [RequestSizeLimit( AvatarService.MaxBytes + 65536 )]
        public async Task<ActionResult<AvatarDto>> Upload(
            [FromForm] UploadAvatarForm form,
            CancellationToken cancellationToken
        )
        {
            await using Stream stream = form.File.OpenReadStream();
            FileUpload upload = new( stream, form.File.FileName, form.File.Length );
            OperationResult<Guid> result = await avatars.UploadAsync( ActorId, upload, cancellationToken );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( new AvatarDto
                {
                    AvatarFileId = result.Value
                } );
        }

        [HttpDelete]
        [EndpointSummary( "Удалить свой аватар" )]
        [EndpointDescription(
            "Снимает привязку аватара к профилям текущего аккаунта. Для профиля без аватара также возвращает 204."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Remove()
        {
            OperationResult result = await avatars.RemoveAsync( ActorId );
            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }

    public sealed class UploadAvatarForm
    {
        [Required]
        public IFormFile File { get; init; } = null!;
    }
}