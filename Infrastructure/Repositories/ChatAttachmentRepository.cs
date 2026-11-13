using Application.UseCases.Chats;
using Domain.Communication;
using Domain.Files;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class ChatAttachmentRepository( TlPortalDbContext db ) : IChatAttachmentRepository
    {
        public Task<StoredFile?> GetForParticipantAsync( Guid applicationId, Guid messageId, Guid fileId,
            Guid accountId )
        {
            IQueryable<ChatParticipant> membership = ChatAccess.ActiveMembership( db, applicationId, accountId );

            return (
                from message in db.ChatMessages
                join attachment in db.MessageAttachments on message.Id equals attachment.MessageId
                join file in db.StoredFiles on attachment.FileId equals file.Id
                where message.ApplicationId == applicationId && message.Id == messageId &&
                      attachment.FileId == fileId && membership.Any()
                select file
            ).SingleOrDefaultAsync();
        }

        public void Add( StoredFile file )
        {
            db.StoredFiles.Add( file );
        }
    }
}