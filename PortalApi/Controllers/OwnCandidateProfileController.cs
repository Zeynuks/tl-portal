using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Candidates;
using Application.UseCases.Candidates.Commands.UpdateOwnCandidateProfile;
using Application.UseCases.Candidates.Queries.GetOwnCandidateProfile;
using Contracts.CandidateDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route( "api/me/profile" )]
    [Authorize( Policy = nameof( PermissionName.OwnCandidateProfile ) )]
    public sealed class OwnCandidateProfileController( CandidateMapper mapper ) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<CandidateDto>> Get(
            [FromServices] IQueryHandlerWithResult<GetOwnCandidateProfileQuery, CandidateResult> handler
        )
        {
            OperationResult<CandidateResult> result =
                await handler.HandleAsync( new GetOwnCandidateProfileQuery( ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPut]
        public async Task<ActionResult<CandidateDto>> Update(
            UpdateCandidateProfileRequest request,
            [FromServices] ICommandHandlerWithResult<UpdateOwnCandidateProfileCommand, CandidateResult> handler
        )
        {
            UpdateOwnCandidateProfileCommand command = new( ActorId, mapper.ToDetails( request ) );
            OperationResult<CandidateResult> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}