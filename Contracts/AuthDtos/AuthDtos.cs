using System.ComponentModel.DataAnnotations;

namespace Contracts.AuthDtos
{
    public sealed class LoginRequest
    {
        [Required]
        [EmailAddress]
        [StringLength( 254 )]
        public string Email { get; init; } = null!;

        [Required]
        [StringLength( 128 )]
        public string Password { get; init; } = null!;
    }

    public sealed class SessionDto
    {
        [Required]
        public string AccessToken { get; init; } = null!;

        [Required]
        public DateTime AccessExpiresAt { get; init; }
    }
}