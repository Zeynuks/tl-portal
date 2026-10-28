using Application.CQRSInterfaces;
using Application.UseCases.Auth.Commands.Login;
using Application.UseCases.Auth.Commands.Logout;
using Application.UseCases.Auth.Commands.Refresh;
using Application.UseCases.Auth;
using PortalApi.Mappings;
using Contracts.AuthDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route( "api/auth" )]
    [ResponseCache( NoStore = true, Location = ResponseCacheLocation.None )]
    public sealed class AuthController( IWebHostEnvironment environment ) : ControllerBase
    {
        private const string RefreshCookie = "tlportal.refresh";

        [HttpPost( "login" )]
        [EnableRateLimiting( "identity" )]
        public async Task<ActionResult<SessionDto>> Login(
            LoginRequest request,
            [FromServices] ICommandHandlerWithResult<LoginCommand, SessionResult> handler,
            [FromServices] AuthMapper mapper
        )
        {
            OperationResult<SessionResult> result = await handler.HandleAsync( mapper.ToCommand( request ) );

            return SessionResponse( result, mapper );
        }

        [HttpPost( "refresh" )]
        [EnableRateLimiting( "identity" )]
        public async Task<ActionResult<SessionDto>> Refresh(
            [FromServices] ICommandHandlerWithResult<RefreshCommand, SessionResult> handler,
            [FromServices] AuthMapper mapper
        )
        {
            if ( !AllowsCookieRequest() )
            {
                return this.ToProblem( OperationError.Forbidden );
            }

            if ( !Request.Cookies.TryGetValue( RefreshCookie, out string? token ) )
            {
                return this.ToProblem( OperationError.Unauthorized );
            }

            OperationResult<SessionResult> result = await handler.HandleAsync( new RefreshCommand( token ) );

            return SessionResponse( result, mapper );
        }

        [HttpPost( "logout" )]
        public async Task<IActionResult> Logout( [FromServices] ICommandHandlerWithResult<LogoutCommand, bool> handler )
        {
            if ( !AllowsCookieRequest() )
            {
                return this.ToProblem( OperationError.Forbidden );
            }

            if ( Request.Cookies.TryGetValue( RefreshCookie, out string? token ) )
            {
                await handler.HandleAsync( new LogoutCommand( token ) );
            }

            Response.Cookies.Delete( RefreshCookie, CookieOptions() );

            return NoContent();
        }

        private ActionResult<SessionDto> SessionResponse( OperationResult<SessionResult> result, AuthMapper mapper )
        {
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            SessionResult session = result.Value!;
            CookieOptions options = CookieOptions();
            options.Expires = new DateTimeOffset( session.RefreshExpiresAt );
            Response.Cookies.Append( RefreshCookie, session.RefreshToken, options );

            return Ok( mapper.ToDto( session ) );
        }

        private bool AllowsCookieRequest()
        {
            if ( !Request.Headers.TryGetValue( "Origin", out Microsoft.Extensions.Primitives.StringValues origin ) )
            {
                return true;
            }

            return string.Equals( origin.ToString(), $"{Request.Scheme}://{Request.Host}",
                StringComparison.OrdinalIgnoreCase );
        }

        private CookieOptions CookieOptions()
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps || !environment.IsDevelopment(),
                SameSite = SameSiteMode.Strict,
                Path = "/api/auth"
            };
        }
    }
}