using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Application.UseCases.Identity.Queries.GetCurrentAccount;
using Contracts.IdentityDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Аккаунт" )]
    [Route( "api/me" )]
    [Authorize]
    public sealed class CurrentAccountController( AuthMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить текущий аккаунт и его разрешения" )]
        [ProducesResponseType<CurrentAccountDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType( StatusCodes.Status401Unauthorized )]
        public async Task<ActionResult<CurrentAccountDto>> Get(
            [FromServices] IQueryHandlerWithResult<GetCurrentAccountQuery, CurrentAccountResult> handler
        )
        {
            OperationResult<CurrentAccountResult> result = await handler.HandleAsync(
                new GetCurrentAccountQuery( ActorId )
            );

            return result.Error is not null ? Unauthorized() : Ok( mapper.ToDto( result.Value! ) );
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}