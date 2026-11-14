using Application.UseCases.Candidates;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;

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
    }
}