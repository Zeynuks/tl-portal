using System.ComponentModel.DataAnnotations;

namespace Contracts.EmployeeDtos
{
    public sealed class CreateEmployeeRequest
    {
        public Guid DepartmentId { get; init; }

        [Required]
        [EmailAddress]
        [StringLength( 254 )]
        public string Email { get; init; } = null!;

        [Required]
        [StringLength( 128, MinimumLength = 12 )]
        public string Password { get; init; } = null!;

        [Required]
        [StringLength( 120 )]
        public string FirstName { get; init; } = null!;

        [Required]
        [StringLength( 120 )]
        public string LastName { get; init; } = null!;

        public string? Phone { get; init; }

        [Required]
        public IReadOnlyList<string> Roles { get; init; } = null!;
    }

    public sealed class UpdateEmployeeRequest
    {
        [EmailAddress]
        [StringLength( 254 )]
        public string? Email { get; init; }

        [StringLength( 128, MinimumLength = 12 )]
        public string? Password { get; init; }

        public Guid DepartmentId { get; init; }

        [Required]
        [StringLength( 120 )]
        public string FirstName { get; init; } = null!;

        [Required]
        [StringLength( 120 )]
        public string LastName { get; init; } = null!;

        public string? Phone { get; init; }

        [Required]
        public IReadOnlyList<string> Roles { get; init; } = null!;
    }

    public sealed class EmployeeDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public Guid AccountId { get; init; }

        [Required]
        public Guid DepartmentId { get; init; }

        [Required]
        public string FirstName { get; init; } = null!;

        [Required]
        public string LastName { get; init; } = null!;

        [Required]
        public string Email { get; init; } = null!;

        public string? Phone { get; init; }
        public Guid? AvatarFileId { get; init; }

        [Required]
        public string Status { get; init; } = null!;

        public IReadOnlyList<string> Roles { get; init; } = [ ];
    }
}