using System.ComponentModel.DataAnnotations;

namespace Contracts.VacancyDtos
{
    public sealed class VacancyRequest
    {
        public Guid DepartmentId { get; init; }
        public Guid HiringManagerEmployeeId { get; init; }

        [Required]
        public string Title { get; init; } = null!;

        [Required]
        public string Description { get; init; } = null!;

        [Required]
        public string Requirements { get; init; } = null!;

        public decimal? SalaryMin { get; init; }
        public decimal? SalaryMax { get; init; }

        [Required]
        public string WorkMode { get; init; } = null!;
    }

    public sealed class VacancyRecruiterDto
    {
        [Required]
        public Guid EmployeeId { get; init; }

        [Required]
        public string FirstName { get; init; } = null!;

        [Required]
        public string LastName { get; init; } = null!;
    }

    public sealed class VacancyDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public Guid DepartmentId { get; init; }

        [Required]
        public Guid HiringManagerEmployeeId { get; init; }

        [Required]
        public string Title { get; init; } = null!;

        [Required]
        public string Description { get; init; } = null!;

        [Required]
        public string Requirements { get; init; } = null!;

        public decimal? SalaryMin { get; init; }
        public decimal? SalaryMax { get; init; }

        [Required]
        public string WorkMode { get; init; } = null!;

        [Required]
        public string Status { get; init; } = null!;

        public IReadOnlyList<Guid> RecruiterEmployeeIds { get; init; } = [ ];
    }
}