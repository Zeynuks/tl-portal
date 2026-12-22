using Application.UseCases.Candidates;
using Domain.Identity;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    internal sealed class CandidateReadRepository( TlPortalDbContext db ) : ICandidateReadRepository
    {
        public async Task<IReadOnlyList<CandidateResult>> ListAsync( EmailAddress? email, int offset, int limit )
        {
            IQueryable<CandidateRow> candidates = Candidates();
            if ( email is not null )
            {
                candidates = candidates.Where( row => row.Account.Email == email );
            }

            CandidateRow[] page = await candidates.OrderByDescending( row => row.Profile.CreatedAt )
                .ThenBy( row => row.Profile.Id )
                .Skip( offset )
                .Take( limit )
                .ToArrayAsync();

            return page.Select( row => row.ToResult() ).ToArray();
        }

        public async Task<CandidateResult?> GetByIdAsync( Guid id )
        {
            CandidateRow? row = await Candidates().SingleOrDefaultAsync( item => item.Profile.Id == id );

            return row?.ToResult();
        }

        public async Task<CandidateResult?> GetByAccountIdAsync( Guid accountId )
        {
            CandidateRow? row = await Candidates().SingleOrDefaultAsync( item => item.Account.Id == accountId );

            return row?.ToResult();
        }

        public Task<CandidateDependencies?> GetDependenciesAsync( Guid id )
        {
            return (
                from candidate in db.Candidates
                join account in db.Accounts on candidate.AccountId equals account.Id
                where candidate.Id == id
                select new CandidateDependencies(
                    db.EmployeeProfiles.Any( employee => employee.AccountId == account.Id ) ||
                    account.Roles.Count != 1 ||
                    !account.Roles.Any( role => db.Roles.Any( item =>
                        item.Id == role.RoleId && item.Code == RoleName.Candidate ) ),
                    db.JobApplications.Any( item => item.CandidateId == id && item.Decision == null ),
                    candidate.AvatarFileId != null ||
                    db.JobApplications.Any( item => item.CandidateId == id ) ||
                    db.CandidateDocuments.Any( item => item.CandidateId == id ) ||
                    db.StoredFiles.IgnoreQueryFilters().Any( file => file.UploadedByAccountId == account.Id ) ||
                    db.CandidateInvitations.Any( item => item.IssuedByAccountId == account.Id ) ||
                    db.ChatParticipants.Any( item => item.AccountId == account.Id ) ||
                    db.ApplicationNotes.Any( item => item.AuthorAccountId == account.Id ) ||
                    db.ApplicationDecisions.Any( item => item.DecidedByAccountId == account.Id ) ||
                    db.ApplicationStageEvents.Any( item => item.ChangedByAccountId == account.Id )
                )
            ).SingleOrDefaultAsync();
        }

        private IQueryable<CandidateRow> Candidates()
        {
            return
                from candidate in db.Candidates.AsNoTracking()
                join account in db.Accounts.AsNoTracking() on candidate.AccountId equals account.Id
                select new CandidateRow
                {
                    Profile = candidate,
                    CanInvite = account.Status == UserStatus.Invited &&
                                !db.CandidateInvitations.Any( item => item.AccountId == account.Id ),
                    Account = account
                };
        }

        private sealed class CandidateRow
        {
            public required Candidate Profile { get; init; }
            public required bool CanInvite { get; init; }
            public required User Account { get; init; }

            public CandidateResult ToResult()
            {
                return CandidateResult.From( Profile, Account ) with { CanInvite = CanInvite };
            }
        }
    }
}