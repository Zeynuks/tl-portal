using System.ComponentModel.DataAnnotations;

namespace Contracts.JobApplicationDtos
{
    public sealed record MoveJobApplicationRequest( Guid StageId, int ExpectedSequence, string? Feedback );

    public sealed record DecideJobApplicationRequest( [Required] string Outcome, Guid? RejectionReasonId );

    public sealed record JobApplicationSummaryDto(
        Guid Id,
        Guid VacancyId,
        string VacancyTitle,
        Guid CurrentStageId,
        string CurrentStageName,
        int SequenceNumber,
        string? Outcome
    );

    public sealed record JobApplicationStageDto(
        Guid? FromStageId,
        string? FromStageName,
        Guid ToStageId,
        string ToStageName,
        int SequenceNumber,
        DateTime ChangedAt
    );

    public sealed record StaffJobApplicationStageDto(
        JobApplicationStageDto Transition,
        Guid ChangedByAccountId,
        string? Feedback
    );

    public sealed record StaffJobApplicationSummaryDto(
        JobApplicationSummaryDto Application,
        Guid CandidateId,
        string CandidateFirstName,
        string CandidateLastName,
        Guid SourceId,
        Guid RecruiterEmployeeId,
        Guid MentorEmployeeId
    );

    public sealed record StaffJobApplicationDetailDto(
        StaffJobApplicationSummaryDto Summary,
        Guid? RejectionReasonId,
        IReadOnlyList<StaffJobApplicationStageDto> History
    );

    public sealed record CandidateJobApplicationDetailDto(
        JobApplicationSummaryDto Summary,
        IReadOnlyList<JobApplicationStageDto> History
    );

    public sealed record KanbanColumnDto( Guid StageId, string Name, int Position, int ActiveCount );

    public sealed record RejectionReasonDto( Guid Id, string Code, string Name );
}