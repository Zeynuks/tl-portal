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
    [Tags( "Кабинет кандидата" )]
    [Route( "api/me/profile" )]
    [Authorize( Policy = nameof( PermissionName.OwnCandidateProfile ) )]
    public sealed class OwnCandidateProfileController( CandidateMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить свой профиль кандидата" )]
        [EndpointDescription(
            "Профиль определяется по аккаунту из access token."
        )]
        [ProducesResponseType<CandidateDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<CandidateDto>> Get(
            [FromServices] IQueryHandlerWithResult<GetOwnCandidateProfileQuery, CandidateResult> handler
        )
        {
            OperationResult<CandidateResult> result =
                await handler.HandleAsync( new GetOwnCandidateProfileQuery( ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPut]
        [EndpointSummary( "Обновить свой профиль кандидата" )]
        [EndpointDescription(
            "Обновляет имя, фамилию, телефон и ссылку на HH. Аватар меняется отдельным запросом."
        )]
        [ProducesResponseType<CandidateDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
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