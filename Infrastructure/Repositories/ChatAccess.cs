using Domain.Communication;
using Infrastructure.Foundation.Database;

namespace Infrastructure.Repositories
{
    internal static class ChatAccess
    {
        public static IQueryable<ChatParticipant> ActiveMembership( TlPortalDbContext db, Guid applicationId,
            Guid accountId )
        {
            return db.ChatParticipants.Where( participant =>
                participant.ApplicationId == applicationId &&
                participant.AccountId == accountId &&
                participant.LeftAt == null );
        }
    }
}