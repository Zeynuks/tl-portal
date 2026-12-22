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