using Domain.Communication;

namespace Application.UseCases.Chats
{
    public interface IChatThreadRepository
    {
        Task<ChatThread?> GetForParticipantAsync( Guid applicationId, Guid accountId );
        Task<ChatMessage?> GetMessageAsync( Guid applicationId, Guid messageId );
        Task<DateTime?> GetLastSentAtAsync( Guid applicationId );
        void Add( ChatThread thread );
        void Add( ChatMessage message );
    }
}