using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.CandidateInvitations.Commands.ActivateCandidate;
using Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite;
using Application.UseCases.CandidateInvitations;
using PortalApi.Mappings;
using Application.UseCases.CandidateInvitations.Commands.InviteExistingCandidate;
using Contracts.CandidateInvitationDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route( "api/invitations" )]
    [Authorize( Policy = nameof( PermissionName.CandidateInvitationManage ) )]
    public sealed class CandidateInvitationsController : ControllerBase
    {
        [HttpPost( "~/api/candidates/invitations" )]
        [EnableRateLimiting( "identity" )]
        public async Task<ActionResult<CandidateInvitationDto>> Create(
            CreateCandidateInvitationRequest request,
            [FromServices] ICommandHandlerWithResult<CreateCandidateInviteCommand, InvitationResult> handler,
            [FromServices] CandidateInvitationMapper mapper
        )
        {
            CreateCandidateInviteCommand command = mapper.ToCommand( request, ActorId );
            OperationResult<InvitationResult> result = await handler.HandleAsync( command );

            return InvitationResponse( result, mapper );
        }

        [HttpPost( "~/api/candidates/{candidateId:guid}/invitations" )]
        [EnableRateLimiting( "identity" )]
        public async Task<ActionResult<CandidateInvitationDto>> InviteExisting(
            Guid candidateId,
            [FromServices] ICommandHandlerWithResult<InviteExistingCandidateCommand, InvitationResult> handler,
            [FromServices] CandidateInvitationMapper mapper
        )
        {
            InviteExistingCandidateCommand command = new( ActorId, candidateId );
            OperationResult<InvitationResult> result = await handler.HandleAsync( command );

            return InvitationResponse( result, mapper );
        }

        [HttpPost( "{id:guid}/resend" )]
        [EnableRateLimiting( "identity" )]
        public async Task<ActionResult<CandidateInvitationDto>> Resend(
            Guid id,
            [FromServices] ICommandHandlerWithResult<ResendCandidateInviteCommand, InvitationResult> handler,
            [FromServices] CandidateInvitationMapper mapper
        )
        {
            OperationResult<InvitationResult> result =
                await handler.HandleAsync( new ResendCandidateInviteCommand( ActorId, id ) );

            return InvitationResponse( result, mapper );
        }

        [HttpPost( "{id:guid}/revoke" )]
        public async Task<IActionResult> Revoke(
            Guid id,
            [FromServices] ICommandHandler<RevokeCandidateInviteCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new RevokeCandidateInviteCommand( ActorId, id ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpPost( "activate" )]
        [AllowAnonymous]
        [EnableRateLimiting( "identity" )]
        public async Task<IActionResult> Activate(
            ActivateCandidateRequest request,
            [FromServices] ICommandHandler<ActivateCandidateCommand> handler,
            [FromServices] CandidateInvitationMapper mapper
        )
        {
            OperationResult result = await handler.HandleAsync( mapper.ToCommand( request ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );

        private ActionResult<CandidateInvitationDto> InvitationResponse(
            OperationResult<InvitationResult> result,
            CandidateInvitationMapper mapper
        )
        {
            if ( result is { Error: OperationError.Unavailable, Value: not null } )
            {
                return StatusCode( 503, mapper.ToDto( result.Value! ) );
            }

            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            return StatusCode( 201, mapper.ToDto( result.Value! ) );
        }
    }
}