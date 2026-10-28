using System.ComponentModel.DataAnnotations;

namespace Contracts.CandidateInvitationDtos
{
    public sealed record CreateCandidateInvitationRequest(
        [Required][EmailAddress][StringLength( 254 )]
        string Email,
        [Required][StringLength( 120 )] string FirstName,
        [Required][StringLength( 120 )] string LastName
    );

    public sealed record ActivateCandidateRequest(
        [Required][RegularExpression( "[A-F0-9]{64}" )]
        string Token,
        [Required][RegularExpression( "[0-9]{6}" )]
        string Code,
        [Required][StringLength( 128 )] string Password
    );

    public sealed record CandidateInvitationDto( Guid Id, DateTime ExpiresAt );
}