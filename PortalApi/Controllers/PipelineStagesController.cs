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
    [Route( "api/vacancies/{vacancyId:guid}/stages" )]
    [Authorize( Policy = nameof( PermissionName.VacancyManage ) )]
    public sealed class PipelineStagesController( VacancyMapper mapper ) : ControllerBase
    {
        [HttpGet]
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
        public async Task<IActionResult> Rename(
            Guid vacancyId,
            Guid stageId,
            RenamePipelineStageRequest request,
            [FromServices] ICommandHandlerWithResult<RenamePipelineStageCommand, bool> handler
        )
        {
            RenamePipelineStageCommand command = new( vacancyId, ActorId, stageId, request.Name );
            OperationResult<bool> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpPut( "{stageId:guid}/position" )]
        public async Task<IActionResult> Move(
            Guid vacancyId,
            Guid stageId,
            MovePipelineStageRequest request,
            [FromServices] ICommandHandlerWithResult<MovePipelineStageCommand, bool> handler
        )
        {
            MovePipelineStageCommand command = new( vacancyId, ActorId, stageId, request.Position );
            OperationResult<bool> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{stageId:guid}" )]
        public async Task<IActionResult> Archive(
            Guid vacancyId,
            Guid stageId,
            [FromServices] ICommandHandlerWithResult<ArchivePipelineStageCommand, bool> handler
        )
        {
            ArchivePipelineStageCommand command = new( vacancyId, ActorId, stageId );
            OperationResult<bool> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}