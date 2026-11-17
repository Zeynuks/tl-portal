using Application.CQRSInterfaces;
using Domain.Communication;

namespace Application.UseCases.Chats.Commands.MarkChatRead
{
    internal sealed class MarkChatReadCommandHandler(
        IChatThreadRepository chatThreadRepository,
        IUnitOfWork unitOfWork
    ) : ICommandHandler<MarkChatReadCommand>
    {
        public Task<OperationResult> HandleAsync( MarkChatReadCommand command )
        {
            return unitOfWork.InTransactionAsync( async () =>
            {
                ChatThread? chat =
                    await chatThreadRepository.GetForParticipantAsync( command.ApplicationId, command.ActorId );
                if ( chat is null )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                ChatMessage? message =
                    await chatThreadRepository.GetMessageAsync( command.ApplicationId, command.ThroughMessageId );
                if ( message is null || chat.MarkRead( command.ActorId, message ).IsFailure )
                {
                    return OperationResult.Failure( OperationError.NotFound );
                }

                await unitOfWork.CommitAsync();

                return OperationResult.Success;
            } );
        }
    }
}