using System.ComponentModel.DataAnnotations;

namespace Contracts.CandidateDtos
{
    public sealed record CreateCandidateRequest(
        [Required][EmailAddress][StringLength( 254 )]
        string Email,
        [Required][StringLength( 120 )] string FirstName,
        [Required][StringLength( 120 )] string LastName,
        string? Phone,
        string? HhProfileUrl
    );

    public sealed record UpdateCandidateProfileRequest(
        [Required][StringLength( 120 )] string FirstName,
        [Required][StringLength( 120 )] string LastName,
        string? Phone,
        string? HhProfileUrl
    );

    public sealed record CandidateDto(
        Guid Id,
        string Email,
        string FirstName,
        string LastName,
        string? Phone,
        string? HhProfileUrl,
        Guid? AvatarFileId,
        string Status
    );
}