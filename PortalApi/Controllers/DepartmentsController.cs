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
    [Route( "api/departments" )]
    [Authorize( Policy = nameof( PermissionName.DepartmentManage ) )]
    public sealed class DepartmentsController( DepartmentMapper mapper ) : ControllerBase
    {
        [HttpGet]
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
        public async Task<ActionResult<DepartmentDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetDepartmentQuery, DepartmentResult> handler
        )
        {
            OperationResult<DepartmentResult> result = await handler.HandleAsync( new GetDepartmentQuery( id ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost]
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
        public async Task<IActionResult> Archive(
            Guid id,
            [FromServices] ICommandHandlerWithResult<ArchiveDepartmentCommand, bool> handler
        )
        {
            OperationResult<bool> result = await handler.HandleAsync( new ArchiveDepartmentCommand( id ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }
    }
}