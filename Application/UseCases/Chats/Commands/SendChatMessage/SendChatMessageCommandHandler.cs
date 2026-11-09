using Application.CQRSInterfaces;
using Domain.Common;
using Domain.Communication;

namespace Application.UseCases.Chats.Commands.SendChatMessage
{
    internal sealed class SendChatMessageCommandHandler(
        IChatThreadRepository chats,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    ) : ICommandHandlerWithResult<SendChatMessageCommand, ChatMessageResult>
    {
        public Task<OperationResult<ChatMessageResult>> HandleAsync( SendChatMessageCommand command )
        {
            if ( string.IsNullOrWhiteSpace( command.Body ) )
            {
                return Task.FromResult( OperationResult<ChatMessageResult>.Failure( OperationError.Invalid ) );
            }

            return unitOfWork.InTransactionAsync( async () =>
            {
                ChatThread? chat = await chats.GetForParticipantAsync( command.ApplicationId, command.ActorId );
                if ( chat is null )
                {
                    return OperationResult<ChatMessageResult>.Failure( OperationError.NotFound );
                }

                DateTime now = clock.GetUtcNow().UtcDateTime;
                DateTime sentAt = now.AddTicks( -( now.Ticks % TimeSpan.TicksPerMicrosecond ) );
                DateTime? last = await chats.GetLastSentAtAsync( command.ApplicationId );
                if ( last is { } previous && previous >= sentAt )
                {
                    sentAt = previous.AddTicks( TimeSpan.TicksPerMicrosecond );
                }

                Result<ChatMessage> sent = chat.Send( command.ActorId, command.Body, [ ], sentAt );
                if ( sent.IsFailure )
                {
                    return OperationResult<ChatMessageResult>.Failure( OperationError.Invalid );
                }

                ChatMessage message = sent.Value();
                chats.Add( message );
                await unitOfWork.CommitAsync();

                return OperationResult<ChatMessageResult>.Success(
                    new ChatMessageResult( message.Id, message.AuthorAccountId, message.Body, message.SentAt )
                );
            } );
        }
    }
}