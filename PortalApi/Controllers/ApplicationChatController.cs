using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Chats;
using Application.UseCases.Chats.Commands.MarkChatRead;
using Application.UseCases.Chats.Commands.SendChatMessage;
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
    [Route( "api/applications/{applicationId:guid}/chat" )]
    [Authorize]
    public sealed class ApplicationChatController( ChatMapper mapper ) : ControllerBase
    {
        [HttpGet]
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
        public async Task<ActionResult<ChatMessageDto>> Send(
            Guid applicationId,
            SendChatMessageRequest request,
            [FromServices] ICommandHandlerWithResult<SendChatMessageCommand, ChatMessageResult> handler,
            [FromServices] ChatNotifications notifications,
            CancellationToken cancellationToken
        )
        {
            SendChatMessageCommand command = new( applicationId, ActorId, request.Body );
            OperationResult<ChatMessageResult> result = await handler.HandleAsync( command );

            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            ChatMessageDto message = mapper.ToDto( result.Value! );
            await notifications.PublishMessageAddedAsync( applicationId, message.Id, cancellationToken );

            return StatusCode( StatusCodes.Status201Created, message );
        }

        [HttpPut( "read-state" )]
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

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}