using System.ComponentModel.DataAnnotations;

namespace Contracts.CandidateInvitationDtos
{
    public sealed class CreateCandidateInvitationRequest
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
    }

    public sealed class ActivateCandidateRequest
    {
        [Required]
        [RegularExpression( "[A-F0-9]{64}" )]
        public string Token { get; init; } = null!;

        [Required]
        [RegularExpression( "[0-9]{6}" )]
        public string Code { get; init; } = null!;

        [Required]
        [StringLength( 128 )]
        public string Password { get; init; } = null!;
    }

    public sealed class CandidateInvitationDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public DateTime ExpiresAt { get; init; }
    }
}