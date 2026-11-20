using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Chats;
using Application.UseCases.Chats.Commands.MarkChatRead;
using Application.UseCases.Chats.Commands.SendChatMessage;
using Application.UseCases.Chats.Commands.SendChatMessageWithAttachments;
using Application.UseCases.Chats.Queries.DownloadChatAttachment;
using Application.UseCases.Files;
using Application.UseCases.Chats.Queries.GetChat;
using Application.UseCases.Chats.Queries.ListChatMessages;
using Contracts.ChatDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;
using PortalApi.Realtime;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Чат отклика" )]
    [Route( "api/applications/{applicationId:guid}/chat" )]
    [Authorize]
    public sealed class ApplicationChatController( ChatMapper mapper, ChatNotifications notifications ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить сводку чата" )]
        [EndpointDescription(
            "Участник получает список собеседников, число непрочитанных сообщений и состояние прочтения."
        )]
        [ProducesResponseType<ChatSummaryDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<ChatSummaryDto>> Get(
            Guid applicationId,
            [FromServices] IQueryHandlerWithResult<GetChatQuery, ChatSummaryResult> handler
        )
        {
            OperationResult<ChatSummaryResult> result = await handler.HandleAsync(
                new GetChatQuery( applicationId, ActorId )
            );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpGet( "messages" )]
        [EndpointSummary( "Получить историю сообщений" )]
        [EndpointDescription(
            "Участник получает страницу сообщений. Для предыдущей страницы укажите ID сообщения в beforeMessageId."
        )]
        [ProducesResponseType<IReadOnlyList<ChatMessageDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<ChatMessageDto>>> List(
            Guid applicationId,
            [FromServices] IQueryHandlerWithResult<ListChatMessagesQuery, IReadOnlyList<ChatMessageResult>> handler,
            [FromQuery] Guid? beforeMessageId,
            [FromQuery] int limit = 50
        )
        {
            ListChatMessagesQuery query = new( applicationId, ActorId, beforeMessageId, limit );
            OperationResult<IReadOnlyList<ChatMessageResult>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpPost( "messages" )]
        [EndpointSummary( "Отправить текстовое сообщение" )]
        [EndpointDescription(
            "Добавляет сообщение от текущего участника чата. После сохранения SignalR рассылает уведомление MessageAdded."
        )]
        [ProducesResponseType<ChatMessageDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<ChatMessageDto>> Send(
            Guid applicationId,
            SendChatMessageRequest request,
            [FromServices] ICommandHandlerWithResult<SendChatMessageCommand, ChatMessageResult> handler,
            CancellationToken cancellationToken
        )
        {
            SendChatMessageCommand command = new( applicationId, ActorId, request.Body );
            OperationResult<ChatMessageResult> result = await handler.HandleAsync( command );

            return await SentResponseAsync( applicationId, result, cancellationToken );
        }

        [HttpPost( "messages/with-attachments" )]
        [EndpointSummary( "Отправить сообщение с вложениями" )]
        [EndpointDescription(
            "Принимает до пяти PDF, PNG или JPEG. До 10 МиБ на файл и до 20 МиБ суммарно. Текст сообщения необязателен."
        )]
        [ProducesResponseType<ChatMessageDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status503ServiceUnavailable, "application/problem+json" )]
        [Consumes( "multipart/form-data" )]
        [RequestSizeLimit( SendChatMessageWithAttachmentsCommand.MaxTotalBytes + 65536 )]
        public async Task<ActionResult<ChatMessageDto>> SendWithAttachments(
            Guid applicationId,
            [FromForm] SendChatMessageWithAttachmentsForm form,
            [FromServices] ICommandHandlerWithResult<SendChatMessageWithAttachmentsCommand, ChatMessageResult> handler,
            CancellationToken cancellationToken
        )
        {
            List<FileUpload> uploads = [ ];
            try
            {
                foreach ( IFormFile file in form.Files )
                {
                    uploads.Add( new FileUpload( file.OpenReadStream(), file.FileName, file.Length ) );
                }

                SendChatMessageWithAttachmentsCommand command = new(
                    applicationId,
                    ActorId,
                    form.Body,
                    uploads,
                    cancellationToken
                );
                OperationResult<ChatMessageResult> result = await handler.HandleAsync( command );

                return await SentResponseAsync( applicationId, result, cancellationToken );
            }
            finally
            {
                foreach ( FileUpload upload in uploads )
                {
                    await upload.Content.DisposeAsync();
                }
            }
        }

        [HttpGet( "messages/{messageId:guid}/attachments/{fileId:guid}" )]
        [EndpointSummary( "Скачать вложение сообщения" )]
        [EndpointDescription(
            "Файл доступен участникам чата и должен принадлежать указанному сообщению."
        )]
        [ProducesResponseType<FileStreamResult>( StatusCodes.Status200OK, "application/pdf", "image/jpeg",
            "image/png" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status503ServiceUnavailable, "application/problem+json" )]
        public async Task<IActionResult> DownloadAttachment(
            Guid applicationId,
            Guid messageId,
            Guid fileId,
            [FromServices] IQueryHandlerWithResult<DownloadChatAttachmentQuery, FileDownload> handler,
            CancellationToken cancellationToken
        )
        {
            DownloadChatAttachmentQuery query = new( applicationId, messageId, fileId, ActorId, cancellationToken );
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

        [HttpPut( "read-state" )]
        [EndpointSummary( "Отметить сообщения прочитанными" )]
        [EndpointDescription(
            "Обновляет состояние прочтения до сообщения, указанного в throughMessageId."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<IActionResult> MarkRead(
            Guid applicationId,
            MarkChatReadRequest request,
            [FromServices] ICommandHandler<MarkChatReadCommand> handler
        )
        {
            MarkChatReadCommand command = new( applicationId, ActorId, request.ThroughMessageId );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private async Task<ActionResult<ChatMessageDto>> SentResponseAsync(
            Guid applicationId,
            OperationResult<ChatMessageResult> result,
            CancellationToken cancellationToken
        )
        {
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            ChatMessageDto message = mapper.ToDto( result.Value! );
            await notifications.PublishMessageAddedAsync( applicationId, message.Id, cancellationToken );

            return StatusCode( StatusCodes.Status201Created, message );
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }

    public sealed class SendChatMessageWithAttachmentsForm
    {
        public string? Body { get; set; }
        public List<IFormFile> Files { get; set; } = [ ];
    }
}