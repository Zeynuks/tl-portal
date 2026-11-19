using Domain.Recruitment;

namespace Application.UseCases.JobApplications
{
    public sealed record JobApplicationSummary(
        Guid Id,
        Guid VacancyId,
        string VacancyTitle,
        Guid CurrentStageId,
        string CurrentStageName,
        int SequenceNumber,
        ApplicationOutcome? Outcome
    );

    public sealed record JobApplicationStageView(
        Guid? FromStageId,
        string? FromStageName,
        Guid ToStageId,
        string ToStageName,
        int SequenceNumber,
        DateTime ChangedAt
    );

    public sealed record StaffJobApplicationStageView(
        JobApplicationStageView Transition,
        Guid ChangedByAccountId,
        string? Feedback
    );

    public sealed record StaffJobApplicationSummary(
        JobApplicationSummary Application,
        Guid CandidateId,
        string CandidateFirstName,
        string CandidateLastName,
        Guid SourceId,
        Guid RecruiterEmployeeId,
        Guid MentorEmployeeId
    );

    public sealed record StaffJobApplicationDetail(
        StaffJobApplicationSummary Summary,
        Guid? RejectionReasonId,
        IReadOnlyList<StaffJobApplicationStageView> History
    );

    public sealed record CandidateJobApplicationDetail(
        JobApplicationSummary Summary,
        IReadOnlyList<JobApplicationStageView> History,
        JobApplicationContact? Recruiter,
        JobApplicationContact? Mentor
    );

    public sealed record JobApplicationContact( string FirstName, string LastName, string Email, string? Phone );

    public sealed record RejectionReasonResult( Guid Id, string Code, string Name );
}