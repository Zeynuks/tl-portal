using Application.CQRSInterfaces;
using Application.UseCases.Candidates;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Repositories
{
    internal sealed class CandidateRepository( TlPortalDbContext db ) : ICandidateRepository
    {
        public Task<Candidate?> GetByIdAsync( Guid id )
        {
            return db.Candidates.SingleOrDefaultAsync( candidate => candidate.Id == id );
        }

        public Task<Candidate?> GetByAccountIdAsync( Guid accountId )
        {
            return db.Candidates.SingleOrDefaultAsync( candidate => candidate.AccountId == accountId );
        }

        public void Add( Candidate candidate )
        {
            db.Candidates.Add( candidate );
        }

        public async Task DeleteAsync( Candidate candidate )
        {
            try
            {
                await db.CandidateInvitations
                    .Where( item => item.AccountId == candidate.AccountId )
                    .ExecuteDeleteAsync();
                await db.RefreshSessions
                    .Where( item => item.AccountId == candidate.AccountId )
                    .ExecuteDeleteAsync();
                int profiles = await db.Candidates
                    .Where( item => item.Id == candidate.Id && item.AccountId == candidate.AccountId )
                    .ExecuteDeleteAsync();
                int accounts = await db.Accounts
                    .Where( item => item.Id == candidate.AccountId )
                    .ExecuteDeleteAsync();
                if ( profiles != 1 || accounts != 1 )
                {
                    throw new WriteConflictException();
                }
            }
            catch ( PostgresException error ) when ( error.SqlState == PostgresErrorCodes.ForeignKeyViolation )
            {
                throw new WriteConflictException();
            }
        }
    }
}