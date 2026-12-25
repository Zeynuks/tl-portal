using Application.UseCases.Chats;
using Domain.Communication;
using Domain.Identity;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class ChatReadRepository( TlPortalDbContext db ) : IChatReadRepository
    {
        public Task<bool> CanReadAsync( Guid applicationId, Guid accountId )
        {
            return ChatAccess.Readable( db, applicationId, accountId ).AnyAsync();
        }

        public Task<bool> IsParticipantAsync( Guid applicationId, Guid accountId )
        {
            return ChatAccess.ActiveMembership( db, applicationId, accountId ).AnyAsync();
        }

        public Task<bool> ContainsMessageAsync( Guid applicationId, Guid messageId )
        {
            return db.ChatMessages.AnyAsync( message =>
                message.ApplicationId == applicationId && message.Id == messageId );
        }

        public async Task<IReadOnlyList<Guid>> ListNotificationSessionIdsAsync(
            Guid applicationId,
            DateTime now,
            CancellationToken cancellationToken
        )
        {
            return await (
                from participant in db.ChatParticipants
                join account in db.Accounts on participant.AccountId equals account.Id
                join session in db.RefreshSessions on account.Id equals session.AccountId
                where participant.ApplicationId == applicationId && participant.LeftAt == null &&
                      account.Status == UserStatus.Active && session.RevokedAt == null && session.ExpiresAt > now
                select session.Id
            ).ToArrayAsync( cancellationToken );
        }

        public async Task<ChatSummaryResult?> GetSummaryAsync( Guid applicationId, Guid accountId )
        {
            return await ChatAccess.Readable( db, applicationId, accountId )
                .Select( thread => new
                {
                    thread.ApplicationId,
                    IsMember = thread.Participants.Any( p => p.AccountId == accountId && p.LeftAt == null ),
                    LastReadAt = thread.Participants.Where( p => p.AccountId == accountId && p.LeftAt == null )
                        .Select( p => p.LastReadAt ).FirstOrDefault()
                } )
                .Select( membership => new ChatSummaryResult(
                    membership.ApplicationId,
                    membership.LastReadAt,
                    !membership.IsMember ? 0 : db.ChatMessages.Count( message =>
                        message.ApplicationId == membership.ApplicationId &&
                        message.AuthorAccountId != accountId &&
                        ( membership.LastReadAt == null || message.SentAt > membership.LastReadAt ) ),
                    (
                        from participant in db.ChatParticipants
                        where participant.ApplicationId == membership.ApplicationId && participant.LeftAt == null
                        join account in db.Accounts on participant.AccountId equals account.Id
                        join staff in db.EmployeeProfiles on account.Id equals staff.AccountId into employees
                        from employee in employees.DefaultIfEmpty()
                        join person in db.Candidates on account.Id equals person.AccountId into candidates
                        from candidate in candidates.DefaultIfEmpty()
                        orderby participant.JoinedAt, participant.AccountId
                        select new ChatParticipantResult(
                            account.Id,
                            EF.Property<string>( employee!, "FirstName" ) ??
                            EF.Property<string>( candidate!, "FirstName" ),
                            EF.Property<string>( employee!, "LastName" ) ??
                            EF.Property<string>( candidate!, "LastName" )
                        )
                    ).ToArray()
                ) )
                .SingleOrDefaultAsync();
        }

        public async Task<IReadOnlyList<ChatMessageResult>> ListMessagesAsync(
            Guid applicationId,
            Guid accountId,
            Guid? beforeMessageId,
            int limit
        )
        {
            IQueryable<ChatThread> readable = ChatAccess.Readable( db, applicationId, accountId );
            IQueryable<ChatMessage> messages = db.ChatMessages.Where( message =>
                message.ApplicationId == applicationId && readable.Any() );
            if ( beforeMessageId is { } id )
            {
                messages = messages.Where( message => db.ChatMessages.Any( cursor =>
                    cursor.ApplicationId == applicationId && cursor.Id == id &&
                    ( message.SentAt < cursor.SentAt ||
                      ( message.SentAt == cursor.SentAt && message.Id.CompareTo( cursor.Id ) < 0 ) )
                ) );
            }

            ChatMessageResult[] page = await messages.OrderByDescending( message => message.SentAt )
                .ThenByDescending( message => message.Id )
                .Take( limit )
                .Select( message => new ChatMessageResult(
                    message.Id,
                    message.AuthorAccountId,
                    message.Body,
                    message.SentAt,
                    (
                        from attachment in message.Attachments
                        join file in db.StoredFiles on attachment.FileId equals file.Id
                        orderby file.UploadedAt, file.Id
                        select new ChatAttachmentResult( file.Id, file.OriginalName, file.MimeType, file.SizeBytes )
                    ).ToArray()
                ) )
                .ToArrayAsync();
            Array.Reverse( page );

            return page;
        }
    }
}