using Application.UseCases.Candidates;
using Domain.Recruitment;
using Infrastructure.Foundation.Database;

namespace Infrastructure.Repositories
{
    internal sealed class CandidateRepository( TlPortalDbContext db ) : ICandidateRepository
    {
        public void Add( Candidate candidate )
        {
            db.Candidates.Add( candidate );
        }
    }
}