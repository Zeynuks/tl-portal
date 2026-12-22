using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Candidates.Commands.BlockCandidate;
using Application.UseCases.Candidates.Commands.CreateCandidate;
using Application.UseCases.Candidates.Commands.RemoveCandidate;
using Application.UseCases.Candidates.Commands.UnblockCandidate;
using Application.UseCases.Candidates.Commands.UpdateCandidate;
using Application.UseCases.Candidates.Queries.GetCandidate;
using Application.UseCases.Candidates.Queries.ListCandidates;
using Application.UseCases.Candidates;
using Contracts.CandidateDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Кандидаты" )]
    [Route( "api/candidates" )]
    [Authorize( Policy = nameof( PermissionName.CandidateCatalog ) )]
    public sealed class CandidatesController( CandidateMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить список кандидатов" )]
        [EndpointDescription(
            "Поддерживает пагинацию и поиск по полному email."
        )]
        [ProducesResponseType<IReadOnlyList<CandidateDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<CandidateDto>>> List(
            [FromServices] IQueryHandlerWithResult<ListCandidatesQuery, IReadOnlyList<CandidateResult>> handler,
            [FromQuery] string? email,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListCandidatesQuery query = new( email, offset, limit );
            OperationResult<IReadOnlyList<CandidateResult>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "{id:guid}" )]
        [EndpointSummary( "Получить карточку кандидата" )]
        [EndpointDescription(
            "Возвращает профиль кандидата из каталога."
        )]
        [ProducesResponseType<CandidateDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<CandidateDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetCandidateQuery, CandidateResult> handler
        )
        {
            OperationResult<CandidateResult> result = await handler.HandleAsync( new GetCandidateQuery( id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost]
        [EndpointSummary( "Добавить кандидата в каталог" )]
        [EndpointDescription(
            "Создаёт профиль на указанный email. Приглашение отправляется отдельным запросом."
        )]
        [ProducesResponseType<CandidateDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<CandidateDto>> Create(
            CreateCandidateRequest request,
            [FromServices] ICommandHandlerWithResult<CreateCandidateCommand, CandidateResult> handler
        )
        {
            CreateCandidateCommand command = new( request.Email, mapper.ToDetails( request ) );
            OperationResult<CandidateResult> result = await handler.HandleAsync( command );
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            CandidateDto candidate = mapper.ToDto( result.Value! );

            return CreatedAtAction( nameof( Get ), new
            {
                id = candidate.Id
            }, candidate );
        }

        [HttpPut( "{id:guid}" )]
        [EndpointSummary( "Изменить профиль кандидата" )]
        [ProducesResponseType<CandidateDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<CandidateDto>> Update(
            Guid id,
            UpdateCandidateProfileRequest request,
            [FromServices] ICommandHandlerWithResult<UpdateCandidateCommand, CandidateResult> handler
        )
        {
            UpdateCandidateCommand command = new( id, mapper.ToDetails( request ) );
            OperationResult<CandidateResult> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost( "{id:guid}/block" )]
        [Authorize( Policy = nameof( PermissionName.EmployeeManage ) )]
        [EndpointSummary( "Заблокировать аккаунт кандидата" )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status403Forbidden, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Block(
            Guid id,
            [FromServices] ICommandHandler<BlockCandidateCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new BlockCandidateCommand( id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpPost( "{id:guid}/unblock" )]
        [Authorize( Policy = nameof( PermissionName.EmployeeManage ) )]
        [EndpointSummary( "Разблокировать аккаунт кандидата" )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status403Forbidden, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Unblock(
            Guid id,
            [FromServices] ICommandHandler<UnblockCandidateCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new UnblockCandidateCommand( id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{id:guid}" )]
        [Authorize( Policy = nameof( PermissionName.EmployeeManage ) )]
        [EndpointSummary( "Удалить кандидата или архивировать профиль с историей" )]
        [EndpointDescription(
            "Для архивирования укажите archive=true. При изменении зависимостей требуется заново открыть карточку."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status403Forbidden, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Remove(
            Guid id,
            [FromServices] ICommandHandler<RemoveCandidateCommand> handler,
            [FromQuery] bool archive = false
        )
        {
            OperationResult result = await handler.HandleAsync( new RemoveCandidateCommand( id, ActorId, archive ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}