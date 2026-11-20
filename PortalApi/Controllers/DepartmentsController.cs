using Application.CQRSInterfaces;
using Application.UseCases.Departments;
using Application.UseCases.Departments.Commands.ArchiveDepartment;
using Application.UseCases.Departments.Commands.CreateDepartment;
using Application.UseCases.Departments.Commands.UpdateDepartment;
using Application.UseCases.Departments.Queries.GetDepartment;
using Application.UseCases.Departments.Queries.ListDepartments;
using Contracts.DepartmentDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Подразделения" )]
    [Route( "api/departments" )]
    [Authorize( Policy = nameof( PermissionName.DepartmentManage ) )]
    public sealed class DepartmentsController( DepartmentMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить список подразделений" )]
        [EndpointDescription(
            "Возвращает страницу действующих подразделений."
        )]
        [ProducesResponseType<IReadOnlyList<DepartmentDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<DepartmentDto>>> List(
            [FromServices] IQueryHandlerWithResult<ListDepartmentsQuery, IReadOnlyList<DepartmentResult>> handler,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            OperationResult<IReadOnlyList<DepartmentResult>> result = await handler.HandleAsync(
                new ListDepartmentsQuery( offset, limit )
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "{id:guid}" )]
        [EndpointSummary( "Получить подразделение" )]
        [EndpointDescription(
            "Возвращает карточку подразделения и идентификатор руководителя, если он назначен."
        )]
        [ProducesResponseType<DepartmentDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<DepartmentDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetDepartmentQuery, DepartmentResult> handler
        )
        {
            OperationResult<DepartmentResult> result = await handler.HandleAsync( new GetDepartmentQuery( id ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost]
        [EndpointSummary( "Создать подразделение" )]
        [EndpointDescription(
            "Создаёт подразделение с указанным названием."
        )]
        [ProducesResponseType<DepartmentDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<DepartmentDto>> Create(
            CreateDepartmentRequest request,
            [FromServices] ICommandHandlerWithResult<CreateDepartmentCommand, DepartmentResult> handler
        )
        {
            OperationResult<DepartmentResult> result = await handler.HandleAsync( mapper.ToCommand( request ) );
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            DepartmentDto department = mapper.ToDto( result.Value! );

            return CreatedAtAction( nameof( Get ), new
            {
                id = department.Id
            }, department );
        }

        [HttpPut( "{id:guid}" )]
        [EndpointSummary( "Обновить подразделение" )]
        [EndpointDescription(
            "Изменяет название и назначает или снимает руководителя подразделения."
        )]
        [ProducesResponseType<DepartmentDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<DepartmentDto>> Update(
            Guid id,
            UpdateDepartmentRequest request,
            [FromServices] ICommandHandlerWithResult<UpdateDepartmentCommand, DepartmentResult> handler
        )
        {
            OperationResult<DepartmentResult> result = await handler.HandleAsync( mapper.ToCommand( request, id ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpDelete( "{id:guid}" )]
        [EndpointSummary( "Архивировать подразделение" )]
        [EndpointDescription(
            "Архивация недоступна при наличии зависимых действующих сотрудников или вакансий."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Archive(
            Guid id,
            [FromServices] ICommandHandler<ArchiveDepartmentCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new ArchiveDepartmentCommand( id ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }
    }
}