using System.ComponentModel.DataAnnotations;

namespace Contracts.AuthDtos
{
    public sealed record LoginRequest(
        [Required][EmailAddress][StringLength( 254 )]
        string Email,
        [Required][StringLength( 128 )] string Password
    );

    public sealed record SessionDto( string AccessToken, DateTime AccessExpiresAt );
}