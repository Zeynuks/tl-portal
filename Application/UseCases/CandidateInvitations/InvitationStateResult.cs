namespace Application.UseCases.CandidateInvitations
{
    public sealed record InvitationStateResult(
        Guid Id,
        string Status,
        DateTime ExpiresAt,
        DateTime? ResendAvailableAt
    );
}