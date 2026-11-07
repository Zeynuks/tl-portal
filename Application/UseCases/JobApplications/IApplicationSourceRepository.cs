namespace Application.UseCases.JobApplications
{
    public interface IApplicationSourceRepository
    {
        Task<bool> ExistsAsync( Guid id );
        Task<IReadOnlyList<ApplicationSourceResult>> ListAsync();
    }
}