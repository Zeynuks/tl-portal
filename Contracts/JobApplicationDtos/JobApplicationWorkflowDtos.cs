using System.ComponentModel.DataAnnotations;

namespace Contracts.JobApplicationDtos
{
    public sealed class MoveJobApplicationRequest
    {
        public Guid StageId { get; init; }
        public int ExpectedSequence { get; init; }
        public string? Feedback { get; init; }
    }

    public sealed class AddStageFeedbackRequest
    {
        [Required]
        public string Feedback { get; init; } = null!;
    }

    public sealed class DecideJobApplicationRequest
    {
        [Required]
        public string Outcome { get; init; } = null!;

        public Guid? RejectionReasonId { get; init; }
    }

    public sealed class JobApplicationSummaryDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public Guid VacancyId { get; init; }

        [Required]
        public string VacancyTitle { get; init; } = null!;

        [Required]
        public Guid CurrentStageId { get; init; }

        [Required]
        public string CurrentStageName { get; init; } = null!;

        [Required]
        public int SequenceNumber { get; init; }

        public string? Outcome { get; init; }
    }

    public sealed class JobApplicationStageDto
    {
        public Guid? FromStageId { get; init; }
        public string? FromStageName { get; init; }

        [Required]
        public Guid ToStageId { get; init; }

        [Required]
        public string ToStageName { get; init; } = null!;

        [Required]
        public int SequenceNumber { get; init; }

        [Required]
        public DateTime ChangedAt { get; init; }
    }

    public sealed class StaffJobApplicationStageDto
    {
        [Required]
        public JobApplicationStageDto Transition { get; init; } = null!;

        [Required]
        public Guid ChangedByAccountId { get; init; }

        public string? Feedback { get; init; }
    }

    public sealed class StaffJobApplicationSummaryDto
    {
        [Required]
        public JobApplicationSummaryDto Application { get; init; } = null!;

        [Required]
        public Guid CandidateId { get; init; }

        [Required]
        public string CandidateFirstName { get; init; } = null!;

        [Required]
        public string CandidateLastName { get; init; } = null!;

        [Required]
        public Guid SourceId { get; init; }

        [Required]
        public Guid RecruiterEmployeeId { get; init; }

        [Required]
        public Guid MentorEmployeeId { get; init; }
    }

    public sealed class StaffJobApplicationDetailDto
    {
        [Required]
        public StaffJobApplicationSummaryDto Summary { get; init; } = null!;

        public Guid? RejectionReasonId { get; init; }
        public IReadOnlyList<StaffJobApplicationStageDto> History { get; init; } = [ ];
    }

    public sealed class CandidateJobApplicationDetailDto
    {
        [Required]
        public JobApplicationSummaryDto Summary { get; init; } = null!;

        public IReadOnlyList<JobApplicationStageDto> History { get; init; } = [ ];
        public JobApplicationContactDto? Recruiter { get; init; }
        public JobApplicationContactDto? Mentor { get; init; }
    }

    public sealed class JobApplicationContactDto
    {
        [Required]
        public string FirstName { get; init; } = null!;

        [Required]
        public string LastName { get; init; } = null!;

        [Required]
        public string Email { get; init; } = null!;

        public string? Phone { get; init; }
    }

    public sealed class KanbanColumnDto
    {
        [Required]
        public Guid StageId { get; init; }

        [Required]
        public string Name { get; init; } = null!;

        [Required]
        public int Position { get; init; }

        [Required]
        public int ActiveCount { get; init; }
    }

    public sealed class RejectionReasonDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Code { get; init; } = null!;

        [Required]
        public string Name { get; init; } = null!;
    }
}