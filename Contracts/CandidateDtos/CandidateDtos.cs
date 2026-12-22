using System.ComponentModel.DataAnnotations;

namespace Contracts.CandidateDtos
{
    public sealed class CreateCandidateRequest
    {
        [Required]
        [EmailAddress]
        [StringLength( 254 )]
        public string Email { get; init; } = null!;

        [Required]
        [StringLength( 120 )]
        public string FirstName { get; init; } = null!;

        [Required]
        [StringLength( 120 )]
        public string LastName { get; init; } = null!;

        public string? Phone { get; init; }
        public string? HhProfileUrl { get; init; }
    }

    public sealed class UpdateCandidateProfileRequest
    {
        [Required]
        [StringLength( 120 )]
        public string FirstName { get; init; } = null!;

        [Required]
        [StringLength( 120 )]
        public string LastName { get; init; } = null!;

        public string? Phone { get; init; }
        public string? HhProfileUrl { get; init; }
    }

    public sealed class CandidateDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Email { get; init; } = null!;

        [Required]
        public string FirstName { get; init; } = null!;

        [Required]
        public string LastName { get; init; } = null!;

        public string? Phone { get; init; }
        public string? HhProfileUrl { get; init; }
        public Guid? AvatarFileId { get; init; }

        public string? Removal { get; init; }
        public bool CanInvite { get; init; }

        [Required]
        public string Status { get; init; } = null!;
    }
}