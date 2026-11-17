using System.ComponentModel.DataAnnotations;

namespace Contracts.JobApplicationDtos
{
    public sealed class CreateJobApplicationRequest
    {
        [Required]
        [EmailAddress]
        [StringLength( 254 )]
        public string CandidateEmail { get; init; } = null!;

        public Guid VacancyId { get; init; }
        public Guid SourceId { get; init; }
        public Guid RecruiterEmployeeId { get; init; }
        public Guid MentorEmployeeId { get; init; }
    }

    public sealed class CreatedJobApplicationDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public Guid CandidateId { get; init; }

        [Required]
        public Guid VacancyId { get; init; }

        [Required]
        public Guid SourceId { get; init; }

        [Required]
        public Guid RecruiterEmployeeId { get; init; }

        [Required]
        public Guid MentorEmployeeId { get; init; }

        [Required]
        public Guid CurrentStageId { get; init; }
    }

    public sealed class ApplicationSourceDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Code { get; init; } = null!;

        [Required]
        public string Name { get; init; } = null!;
    }

    public sealed class CandidateMentorDto
    {
        [Required]
        public Guid EmployeeId { get; init; }

        [Required]
        public string FirstName { get; init; } = null!;

        [Required]
        public string LastName { get; init; } = null!;
    }
}