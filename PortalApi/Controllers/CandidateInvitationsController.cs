using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.CandidateInvitations.Commands.ActivateCandidate;
using Application.UseCases.CandidateInvitations.Commands.CreateCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.InviteExistingCandidate;
using Application.UseCases.CandidateInvitations.Commands.ResendCandidateInvite;
using Application.UseCases.CandidateInvitations.Commands.RevokeCandidateInvite;
using Application.UseCases.CandidateInvitations.Queries.GetLatestInvitation;
using Application.UseCases.CandidateInvitations;
using Contracts.CandidateInvitationDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Приглашения" )]
    [Route( "api/invitations" )]
    [Authorize( Policy = nameof( PermissionName.CandidateInvitationManage ) )]
    public sealed class CandidateInvitationsController : ControllerBase
    {
        [HttpPost( "~/api/candidates/invitations" )]
        [EndpointSummary( "Создать кандидата и отправить приглашение" )]
        [EndpointDescription(
            "Создаёт профиль и отправляет одноразовую ссылку и код на указанный email. При 503 приглашение сохранено, его можно отправить повторно по возвращённому ID."
        )]
        [ProducesResponseType<CandidateInvitationDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [ProducesResponseType<CandidateInvitationDto>( StatusCodes.Status503ServiceUnavailable, "application/json" )]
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
        [EndpointSummary( "Пригласить существующего кандидата" )]
        [EndpointDescription(
            "Отправляет одноразовую ссылку и код на email из профиля. При 503 приглашение сохранено и его можно отправить повторно."
        )]
        [ProducesResponseType<CandidateInvitationDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<CandidateInvitationDto>( StatusCodes.Status503ServiceUnavailable, "application/json" )]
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
        [EndpointSummary( "Повторно отправить приглашение" )]
        [EndpointDescription(
            "Выпускает новую ссылку и код взамен прежних. На повторную отправку действует интервал ожидания. При 503 новый ID пригоден для следующей отправки."
        )]
        [ProducesResponseType<CandidateInvitationDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status429TooManyRequests, "application/problem+json" )]
        [ProducesResponseType<CandidateInvitationDto>( StatusCodes.Status503ServiceUnavailable, "application/json" )]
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
        [EndpointSummary( "Отозвать приглашение" )]
        [EndpointDescription(
            "Отозванные ссылку и код больше нельзя использовать для активации."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Revoke(
            Guid id,
            [FromServices] ICommandHandler<RevokeCandidateInviteCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new RevokeCandidateInviteCommand( ActorId, id ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpPost( "activate" )]
        [EndpointSummary( "Активировать аккаунт кандидата" )]
        [EndpointDescription(
            "Принимает токен из ссылки, шестизначный код из письма и пароль. Для входа после активации вызовите POST /api/auth/login."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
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

        [HttpGet( "~/api/candidates/{candidateId:guid}/invitations/latest" )]
        [EndpointSummary( "Получить состояние последнего приглашения" )]
        [ProducesResponseType<InvitationStateDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<InvitationStateDto>> Latest(
            Guid candidateId,
            [FromServices] IQueryHandlerWithResult<GetLatestInvitationQuery, InvitationStateResult> handler,
            [FromServices] CandidateInvitationMapper mapper
        )
        {
            OperationResult<InvitationStateResult> result = await handler.HandleAsync(
                new GetLatestInvitationQuery( candidateId, ActorId )
            );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }
    }
}