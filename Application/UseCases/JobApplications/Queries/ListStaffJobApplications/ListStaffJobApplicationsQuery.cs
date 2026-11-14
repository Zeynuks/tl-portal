namespace Application.UseCases.JobApplications.Queries.ListStaffJobApplications
{
    public sealed record ListStaffJobApplicationsQuery(
        Guid ActorId,
        Guid? VacancyId,
        Guid? CandidateId,
        Guid? StageId,
        bool ActiveOnly,
        int Offset,
        int Limit
    );
}