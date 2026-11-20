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
    [Tags( "Аутентификация" )]
    [Route( "api/auth" )]
    [ResponseCache( NoStore = true, Location = ResponseCacheLocation.None )]
    public sealed class AuthController( IWebHostEnvironment environment ) : ControllerBase
    {
        internal const string RefreshCookieName = "tlportal.refresh";

        [HttpPost( "login" )]
        [EndpointSummary( "Войти в TL Portal" )]
        [EndpointDescription(
            "Возвращает access token и устанавливает HttpOnly-cookie с refresh token."
        )]
        [ProducesResponseType<SessionDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status401Unauthorized, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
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
        [EndpointSummary( "Обновить сессию" )]
        [EndpointDescription(
            "Читает cookie tlportal.refresh, заменяет refresh token и возвращает новый access token. Если заголовок Origin передан, он должен совпадать с адресом API."
        )]
        [ProducesResponseType<SessionDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status401Unauthorized, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status403Forbidden, "application/problem+json" )]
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

            if ( !Request.Cookies.TryGetValue( RefreshCookieName, out string? token ) )
            {
                return this.ToProblem( OperationError.Unauthorized );
            }

            OperationResult<SessionResult> result = await handler.HandleAsync( new RefreshCommand( token ) );

            return SessionResponse( result, mapper );
        }

        [HttpPost( "logout" )]
        [EndpointSummary( "Завершить сессию" )]
        [EndpointDescription(
            "Отзывает refresh-сессию и удаляет cookie. Запрос без cookie также завершается успешно. Если Origin передан, он должен совпадать с адресом API."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status403Forbidden, "application/problem+json" )]
        public async Task<IActionResult> Logout( [FromServices] ICommandHandler<LogoutCommand> handler )
        {
            if ( !AllowsCookieRequest() )
            {
                return this.ToProblem( OperationError.Forbidden );
            }

            if ( Request.Cookies.TryGetValue( RefreshCookieName, out string? token ) )
            {
                await handler.HandleAsync( new LogoutCommand( token ) );
            }

            Response.Cookies.Delete( RefreshCookieName, CookieOptions() );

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
            Response.Cookies.Append( RefreshCookieName, session.RefreshToken, options );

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