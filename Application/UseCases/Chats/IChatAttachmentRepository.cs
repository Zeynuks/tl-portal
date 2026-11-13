using Domain.Files;

namespace Application.UseCases.Chats
{
    public interface IChatAttachmentRepository
    {
        Task<StoredFile?> GetForParticipantAsync( Guid applicationId, Guid messageId, Guid fileId, Guid accountId );
        void Add( StoredFile file );
    }
}