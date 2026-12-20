namespace Application.UseCases.JobApplications.Queries.ListAssignedRecruiters
{
    public sealed record ListAssignedRecruitersQuery( Guid VacancyId, Guid ActorId );
}