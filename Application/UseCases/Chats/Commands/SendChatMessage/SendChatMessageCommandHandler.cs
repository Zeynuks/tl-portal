using Application.CQRSInterfaces;

namespace Application.UseCases.Chats.Commands.SendChatMessage
{
    internal sealed class SendChatMessageCommandHandler( ChatMessageWriter writer )
        : ICommandHandlerWithResult<SendChatMessageCommand, ChatMessageResult>
    {
        public Task<OperationResult<ChatMessageResult>> HandleAsync( SendChatMessageCommand command )
        {
            if ( string.IsNullOrWhiteSpace( command.Body ) )
            {
                return Task.FromResult( OperationResult<ChatMessageResult>.Failure( OperationError.Invalid ) );
            }

            return writer.WriteAsync( command.ApplicationId, command.ActorId, command.Body, [ ] );
        }
    }
}