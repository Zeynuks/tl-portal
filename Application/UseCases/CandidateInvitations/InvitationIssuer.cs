using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Identity;

namespace Application.UseCases.CandidateInvitations
{
    internal sealed record Delivery( string Email, string Token, string Code, InvitationResult Invitation );

    internal sealed class InvitationIssuer(
        ICandidateInvitationRepository candidateInvitationRepository,
        IIdentitySecrets secrets,
        IInvitationSender sender
    )
    {
        public Delivery Issue( User account, Guid actorId, DateTime now )
        {
            string token = secrets.GenerateToken();
            string code = secrets.GenerateCode();
            CandidateInvitation invitation = CandidateInvitation.Issue(
                account.Id,
                actorId,
                secrets.HashToken( token ),
                secrets.HashCode( token, code ),
                now
            );
            candidateInvitationRepository.Add( invitation );

            return new Delivery(
                account.Email.Value,
                token,
                code,
                new InvitationResult( invitation.Id, invitation.ExpiresAt )
            );
        }

        public async Task<OperationResult<InvitationResult>> SendAsync( OperationResult<Delivery> result )
        {
            if ( result.Error.HasValue )
            {
                return OperationResult<InvitationResult>.Failure( result.Error.Value );
            }

            Delivery delivery = result.Value!;
            try
            {
                await sender.SendAsync( delivery.Email, delivery.Token, delivery.Code );
            }
            catch ( InvitationDeliveryException )
            {
                return new OperationResult<InvitationResult>( delivery.Invitation, OperationError.Unavailable );
            }

            return OperationResult<InvitationResult>.Success( delivery.Invitation );
        }
    }
}