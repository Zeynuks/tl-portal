namespace Application.UseCases.CandidateInvitations.Queries.GetLatestInvitation
{
    public sealed record GetLatestInvitationQuery( Guid CandidateId, Guid ActorId );
}