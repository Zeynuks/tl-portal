using System.ComponentModel.DataAnnotations;

namespace Contracts.CandidateInvitationDtos
{
    public sealed class InvitationStateDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Status { get; init; } = null!;

        [Required]
        public DateTime ExpiresAt { get; init; }

        public DateTime? ResendAvailableAt { get; init; }
    }
}