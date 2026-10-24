using Application.CQRSInterfaces;
using Application.Interfaces;
using Domain.Common;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Services
{
    public sealed record InvitationResult( Guid Id, DateTime ExpiresAt );

    public sealed class CandidateInvitationService(
        IIdentityStore store,
        IIdentitySecrets secrets,
        IInvitationSender sender,
        IUnitOfWork unitOfWork,
        TimeProvider clock
    )
    {
        public async Task<OperationResult<InvitationResult>> IssueAsync(
            Guid actorId,
            string email,
            string firstName,
            string lastName
        )
        {
            if ( !EmailAddress.TryCreate( email, out EmailAddress? address ) ||
                 !PersonName.TryCreate( firstName, lastName, out PersonName? name ) )
            {
                return OperationResult<InvitationResult>.Failure( OperationError.Invalid );
            }

            return await DeliverAsync( async () =>
            {
                if ( await store.EmailExistsAsync( address ) )
                {
                    return OperationResult<Delivery>.Failure( OperationError.Conflict );
                }

                User account = User.Create( address );
                account.AssignRole( await store.GetRoleIdAsync( RoleName.Candidate ) );
                store.Add( account );
                store.Add( Candidate.Create( account.Id, name, null, null, null ) );
                Delivery delivery = Issue( account, actorId, clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult<Delivery>.Success( delivery );
            } );
        }

        public async Task<OperationResult<InvitationResult>> ResendAsync( Guid actorId, Guid invitationId )
        {
            return await DeliverAsync( async () =>
            {
                CandidateInvitation? invitation = await store.FindInvitationAsync( invitationId );
                OperationError? error = await CheckAccessAsync( invitation, actorId );
                if ( error.HasValue )
                {
                    return OperationResult<Delivery>.Failure( error.Value );
                }

                User? account = await store.FindAccountAsync( invitation!.AccountId );
                if ( account?.Status != UserStatus.Invited )
                {
                    return OperationResult<Delivery>.Failure( OperationError.Conflict );
                }

                DateTime now = clock.GetUtcNow().UtcDateTime;
                IReadOnlyList<CandidateInvitation> open = await store.GetUnacceptedInvitationsAsync( account.Id );
                if ( !invitation.AllowsResend( now ) ||
                     open.Any( item => !item.AllowsResend( now ) ) )
                {
                    return OperationResult<Delivery>.Failure( OperationError.RateLimited );
                }

                foreach ( CandidateInvitation previous in open )
                {
                    previous.Revoke( now );
                }

                Delivery delivery = Issue( account, invitation.IssuedByAccountId, now );
                await unitOfWork.CommitAsync();

                return OperationResult<Delivery>.Success( delivery );
            } );
        }

        public Task<OperationResult<bool>> RevokeAsync( Guid actorId, Guid invitationId )
        {
            return store.InTransactionAsync( async () =>
            {
                CandidateInvitation? invitation = await store.FindInvitationAsync( invitationId );
                OperationError? error = await CheckAccessAsync( invitation, actorId );
                if ( error.HasValue )
                {
                    return OperationResult<bool>.Failure( error.Value );
                }

                if ( invitation!.AcceptedAt.HasValue )
                {
                    return OperationResult<bool>.Failure( OperationError.Conflict );
                }

                invitation.Revoke( clock.GetUtcNow().UtcDateTime );
                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }

        public Task<OperationResult<bool>> ActivateAsync( string token, string code, string password )
        {
            if ( !AccountPassword.TryCreate( password, out AccountPassword? validPassword ) )
            {
                return Task.FromResult( OperationResult<bool>.Failure( OperationError.Invalid ) );
            }

            return store.InTransactionAsync( async () =>
            {
                DateTime now = clock.GetUtcNow().UtcDateTime;
                CandidateInvitation? invitation = await store.FindInvitationAsync( secrets.HashToken( token ) );
                if ( invitation is null || !invitation.IsUsable( now ) )
                {
                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                if ( !secrets.VerifyCode( token, code, invitation.CodeHash ) )
                {
                    invitation.RecordFailedAttempt( now );
                    await unitOfWork.CommitAsync();

                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                User? account = await store.FindAccountAsync( invitation.AccountId );
                if ( account is null || !account.Activate( secrets.HashPassword( account, validPassword ), now ).IsSuccess )
                {
                    return OperationResult<bool>.Failure( OperationError.Invalid );
                }

                invitation.Accept( now );
                await unitOfWork.CommitAsync();

                return OperationResult<bool>.Success( true );
            } );
        }

        private async Task<OperationError?> CheckAccessAsync( CandidateInvitation? invitation, Guid actorId )
        {
            if ( invitation is null )
            {
                return OperationError.NotFound;
            }

            if ( invitation.IssuedByAccountId == actorId || await store.HasRoleAsync( actorId, RoleName.Admin ) )
            {
                return null;
            }

            return OperationError.NotFound;
        }

        private Delivery Issue( User account, Guid actorId, DateTime now )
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
            store.Add( invitation );

            return new Delivery( account.Email.Value, token, code, new InvitationResult( invitation.Id, invitation.ExpiresAt ) );
        }

        private async Task<OperationResult<InvitationResult>> DeliverAsync( Func<Task<OperationResult<Delivery>>> action )
        {
            OperationResult<Delivery> result = await store.InTransactionAsync( action );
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

        private sealed record Delivery( string Email, string Token, string Code, InvitationResult Invitation );
    }
}