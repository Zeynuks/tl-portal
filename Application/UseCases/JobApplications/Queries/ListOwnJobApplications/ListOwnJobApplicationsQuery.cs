namespace Application.UseCases.JobApplications.Queries.ListOwnJobApplications
{
    public sealed record ListOwnJobApplicationsQuery( Guid ActorId, int Offset, int Limit );
}