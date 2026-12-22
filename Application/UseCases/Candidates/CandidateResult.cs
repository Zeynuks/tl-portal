using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates
{
    public sealed record CandidateResult(
        Guid Id,
        string Email,
        string FirstName,
        string LastName,
        string? Phone,
        string? HhProfileUrl,
        Guid? AvatarFileId,
        UserStatus Status,
        bool CanInvite = false,
        string? Removal = null
    )
    {
        public static CandidateResult From( Candidate candidate, User account )
        {
            return new CandidateResult(
                candidate.Id,
                account.Email.Value,
                candidate.Name.FirstName,
                candidate.Name.LastName,
                candidate.Phone,
                candidate.HhProfileUrl,
                candidate.AvatarFileId,
                account.Status
            );
        }
    }
}