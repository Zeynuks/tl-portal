using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Employees;
using Application.UseCases.Employees.Commands.ArchiveEmployee;
using Application.UseCases.Employees.Commands.BlockEmployee;
using Application.UseCases.Employees.Commands.CreateEmployee;
using Application.UseCases.Employees.Commands.UnblockEmployee;
using Application.UseCases.Employees.Commands.UpdateEmployee;
using Application.UseCases.Employees.Queries.GetEmployee;
using Application.UseCases.Employees.Queries.ListEmployees;
using Contracts.EmployeeDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Сотрудники" )]
    [Route( "api/employees" )]
    [Authorize( Policy = nameof( PermissionName.EmployeeManage ) )]
    public sealed class EmployeesController( EmployeeMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить список сотрудников" )]
        [EndpointDescription(
            "Возвращает страницу профилей сотрудников и назначенные им роли."
        )]
        [ProducesResponseType<IReadOnlyList<EmployeeDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<EmployeeDto>>> List(
            [FromServices] IQueryHandlerWithResult<ListEmployeesQuery, IReadOnlyList<EmployeeResult>> handler,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            OperationResult<IReadOnlyList<EmployeeResult>> result = await handler.HandleAsync(
                new ListEmployeesQuery( offset, limit )
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "{id:guid}" )]
        [EndpointSummary( "Получить карточку сотрудника" )]
        [EndpointDescription(
            "Возвращает данные сотрудника и его аккаунта."
        )]
        [ProducesResponseType<EmployeeDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<EmployeeDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetEmployeeQuery, EmployeeResult> handler
        )
        {
            OperationResult<EmployeeResult> result = await handler.HandleAsync( new GetEmployeeQuery( id ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost]
        [EndpointSummary( "Создать сотрудника" )]
        [EndpointDescription(
            "Создаёт аккаунт и профиль сотрудника, привязывает его к подразделению и назначает указанные роли."
        )]
        [ProducesResponseType<EmployeeDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<EmployeeDto>> Create(
            CreateEmployeeRequest request,
            [FromServices] ICommandHandlerWithResult<CreateEmployeeCommand, EmployeeResult> handler
        )
        {
            OperationResult<EmployeeResult> result = await handler.HandleAsync( mapper.ToCommand( request ) );
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            EmployeeDto employee = mapper.ToDto( result.Value! );

            return CreatedAtAction( nameof( Get ), new
            {
                id = employee.Id
            }, employee );
        }

        [HttpPut( "{id:guid}" )]
        [EndpointSummary( "Обновить сотрудника" )]
        [EndpointDescription(
            "Изменяет профиль, подразделение и набор ролей сотрудника."
        )]
        [ProducesResponseType<EmployeeDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<EmployeeDto>> Update(
            Guid id,
            UpdateEmployeeRequest request,
            [FromServices] ICommandHandlerWithResult<UpdateEmployeeCommand, EmployeeResult> handler
        )
        {
            OperationResult<EmployeeResult> result =
                await handler.HandleAsync( mapper.ToCommand( request, id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost( "{id:guid}/block" )]
        [EndpointSummary( "Заблокировать аккаунт сотрудника" )]
        [EndpointDescription(
            "Блокировка прекращает доступ сотрудника к API и отзывает его refresh-сессии."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Block(
            Guid id,
            [FromServices] ICommandHandler<BlockEmployeeCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new BlockEmployeeCommand( id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpPost( "{id:guid}/unblock" )]
        [EndpointSummary( "Разблокировать аккаунт сотрудника" )]
        [EndpointDescription(
            "Восстанавливает возможность входа в заблокированный аккаунт."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Unblock(
            Guid id,
            [FromServices] ICommandHandler<UnblockEmployeeCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new UnblockEmployeeCommand( id ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{id:guid}" )]
        [EndpointSummary( "Архивировать сотрудника" )]
        [EndpointDescription(
            "Мягко удаляет аккаунт сотрудника, сохраняя ссылки из истории найма."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Archive(
            Guid id,
            [FromServices] ICommandHandler<ArchiveEmployeeCommand> handler
        )
        {
            OperationResult result = await handler.HandleAsync( new ArchiveEmployeeCommand( id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}