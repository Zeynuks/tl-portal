using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Vacancies;
using Application.UseCases.Vacancies.Commands.AddPipelineStage;
using Application.UseCases.Vacancies.Commands.ArchivePipelineStage;
using Application.UseCases.Vacancies.Commands.MovePipelineStage;
using Application.UseCases.Vacancies.Commands.RenamePipelineStage;
using Application.UseCases.Vacancies.Queries.ListPipelineStages;
using Contracts.VacancyDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Этапы отбора" )]
    [Route( "api/vacancies/{vacancyId:guid}/stages" )]
    [Authorize( Policy = nameof( PermissionName.VacancyManage ) )]
    public sealed class PipelineStagesController( VacancyMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить этапы вакансии" )]
        [EndpointDescription(
            "Возвращает этапы доступной вакансии в порядке воронки."
        )]
        [ProducesResponseType<IReadOnlyList<PipelineStageDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<PipelineStageDto>>> List(
            Guid vacancyId,
            [FromServices] IQueryHandlerWithResult<ListPipelineStagesQuery, IReadOnlyList<PipelineStageResult>> handler
        )
        {
            OperationResult<IReadOnlyList<PipelineStageResult>> result =
                await handler.HandleAsync( new ListPipelineStagesQuery( vacancyId, ActorId ) );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpPost]
        [EndpointSummary( "Добавить этап вакансии" )]
        [EndpointDescription(
            "Вставляет этап в указанную позицию воронки."
        )]
        [ProducesResponseType<PipelineStageDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<PipelineStageDto>> Add(
            Guid vacancyId,
            AddPipelineStageRequest request,
            [FromServices] ICommandHandlerWithResult<AddPipelineStageCommand, PipelineStageResult> handler
        )
        {
            AddPipelineStageCommand command = new( vacancyId, ActorId, request.Name, request.Position );
            OperationResult<PipelineStageResult> result = await handler.HandleAsync( command );

            return result.Error is { } error
                ? this.ToProblem( error )
                : StatusCode( StatusCodes.Status201Created, mapper.ToDto( result.Value! ) );
        }

        [HttpPut( "{stageId:guid}/name" )]
        [EndpointSummary( "Переименовать этап" )]
        [EndpointDescription(
            "Меняет название этапа с сохранением его идентификатора и истории переходов."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<IActionResult> Rename(
            Guid vacancyId,
            Guid stageId,
            RenamePipelineStageRequest request,
            [FromServices] ICommandHandler<RenamePipelineStageCommand> handler
        )
        {
            RenamePipelineStageCommand command = new( vacancyId, ActorId, stageId, request.Name );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpPut( "{stageId:guid}/position" )]
        [EndpointSummary( "Переместить этап в воронке" )]
        [EndpointDescription(
            "Меняет позицию этапа и порядок соседних этапов."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<IActionResult> Move(
            Guid vacancyId,
            Guid stageId,
            MovePipelineStageRequest request,
            [FromServices] ICommandHandler<MovePipelineStageCommand> handler
        )
        {
            MovePipelineStageCommand command = new( vacancyId, ActorId, stageId, request.Position );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{stageId:guid}" )]
        [EndpointSummary( "Архивировать этап" )]
        [EndpointDescription(
            "Этап с активными откликами нельзя архивировать до перевода этих откликов. История этапа сохраняется."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Archive(
            Guid vacancyId,
            Guid stageId,
            [FromServices] ICommandHandler<ArchivePipelineStageCommand> handler
        )
        {
            ArchivePipelineStageCommand command = new( vacancyId, ActorId, stageId );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}