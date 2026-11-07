namespace Application.UseCases.JobApplications
{
    public interface ICandidateMentorReadRepository
    {
        Task<IReadOnlyList<CandidateMentorResult>> ListAsync( int offset, int limit );
    }
}