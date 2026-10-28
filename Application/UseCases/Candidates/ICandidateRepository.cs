using Domain.Recruitment;

namespace Application.UseCases.Candidates
{
    public interface ICandidateRepository
    {
        void Add( Candidate candidate );
    }
}