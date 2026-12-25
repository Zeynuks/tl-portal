using Domain.Communication;
using Domain.Identity;
using Infrastructure.Foundation.Database;

namespace Infrastructure.Repositories
{
    internal static class ChatAccess
    {
        public static IQueryable<ChatThread> Readable( TlPortalDbContext db, Guid applicationId, Guid accountId )
        {
            IQueryable<ChatParticipant> membership = ActiveMembership( db, applicationId, accountId );
            IQueryable<Guid> admins =
                from account in db.Accounts
                join assignment in db.AccountRoles on account.Id equals assignment.AccountId
                join role in db.Roles on assignment.RoleId equals role.Id
                where account.Id == accountId && account.Status == UserStatus.Active && role.Code == RoleName.Admin
                select account.Id;

            return db.ChatThreads.Where( thread => thread.ApplicationId == applicationId &&
                ( membership.Any() || admins.Any() ) );
        }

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