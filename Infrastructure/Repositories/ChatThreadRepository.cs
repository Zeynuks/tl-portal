using Application.UseCases.Chats;
using Domain.Communication;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class ChatThreadRepository( TlPortalDbContext db ) : IChatThreadRepository
    {
        public Task<ChatThread?> GetForParticipantAsync( Guid applicationId, Guid accountId )
        {
            IQueryable<ChatParticipant> membership = ChatAccess.ActiveMembership( db, applicationId, accountId );

            return db.ChatThreads.Include( thread => thread.Participants )
                .SingleOrDefaultAsync( thread => thread.ApplicationId == applicationId && membership.Any() );
        }

        public Task<ChatMessage?> GetMessageAsync( Guid applicationId, Guid messageId )
        {
            return db.ChatMessages.SingleOrDefaultAsync( message =>
                message.ApplicationId == applicationId && message.Id == messageId );
        }

        public Task<DateTime?> GetLastSentAtAsync( Guid applicationId )
        {
            return db.ChatMessages.Where( message => message.ApplicationId == applicationId )
                .MaxAsync( message => ( DateTime? )message.SentAt );
        }

        public void Add( ChatMessage message )
        {
            db.ChatMessages.Add( message );
        }

        public void Add( ChatThread thread )
        {
            db.ChatThreads.Add( thread );
        }
    }
}