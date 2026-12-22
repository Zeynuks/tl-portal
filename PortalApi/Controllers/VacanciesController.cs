using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Departments.Queries.ListHiringManagers;
using Application.UseCases.Departments.Queries.ListVacancyDepartments;
using Application.UseCases.Departments;
using Application.UseCases.Employees;
using Application.UseCases.Vacancies.Commands.ArchiveVacancy;
using Application.UseCases.Vacancies.Commands.AssignVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.ChangeVacancyStatus;
using Application.UseCases.Vacancies.Commands.CreateVacancy;
using Application.UseCases.Vacancies.Commands.RemoveVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.UpdateVacancy;
using Application.UseCases.Vacancies.Queries.GetVacancy;
using Application.UseCases.Vacancies.Queries.ListAvailableVacancyRecruiters;
using Application.UseCases.Vacancies.Queries.ListVacancies;
using Application.UseCases.Vacancies;
using Contracts.DepartmentDtos;
using Contracts.EmployeeDtos;
using Contracts.VacancyDtos;
using Domain.Identity;
using Domain.Recruitment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Вакансии" )]
    [Route( "api/vacancies" )]
    [Authorize( Policy = nameof( PermissionName.VacancyManage ) )]
    public sealed class VacanciesController( VacancyMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить список вакансий" )]
        [EndpointDescription(
            "Поддерживает поиск по названию, фильтры по статусу, подразделению и рекрутеру и пагинацию."
        )]
        [ProducesResponseType<IReadOnlyList<VacancyDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<VacancyDto>>> List(
            [FromServices] IQueryHandlerWithResult<ListVacanciesQuery, IReadOnlyList<VacancyResult>> handler,
            [FromQuery] string? search,
            [FromQuery] VacancyStatus? status,
            [FromQuery] Guid? departmentId,
            [FromQuery] Guid? recruiterEmployeeId,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListVacanciesQuery query = new(
                ActorId,
                search,
                status,
                departmentId,
                recruiterEmployeeId,
                offset,
                limit
            );
            OperationResult<IReadOnlyList<VacancyResult>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "{id:guid}" )]
        [EndpointSummary( "Получить вакансию" )]
        [EndpointDescription(
            "Возвращает карточку доступной вакансии с назначенными рекрутерами."
        )]
        [ProducesResponseType<VacancyDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<VacancyDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetVacancyQuery, VacancyResult> handler
        )
        {
            OperationResult<VacancyResult> result = await handler.HandleAsync( new GetVacancyQuery( id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost]
        [EndpointSummary( "Создать вакансию" )]
        [EndpointDescription(
            "Создаёт черновик. Если создатель — рекрутер, он автоматически назначается ответственным."
        )]
        [ProducesResponseType<VacancyDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status403Forbidden, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<VacancyDto>> Create(
            VacancyRequest request,
            [FromServices] ICommandHandlerWithResult<CreateVacancyCommand, VacancyResult> handler
        )
        {
            CreateVacancyCommand command = new( ActorId, mapper.ToDetails( request ) );
            OperationResult<VacancyResult> result = await handler.HandleAsync( command );
            if ( result.Error is { } error )
            {
                return this.ToProblem( error );
            }

            VacancyDto vacancy = mapper.ToDto( result.Value! );

            return CreatedAtAction( nameof( Get ), new
            {
                id = vacancy.Id
            }, vacancy );
        }

        [HttpPut( "{id:guid}" )]
        [EndpointSummary( "Обновить карточку вакансии" )]
        [EndpointDescription(
            "Изменяет описание, требования, формат работы, зарплатную вилку, подразделение и руководителя."
        )]
        [ProducesResponseType<VacancyDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<ActionResult<VacancyDto>> Update(
            Guid id,
            VacancyRequest request,
            [FromServices] ICommandHandlerWithResult<UpdateVacancyCommand, VacancyResult> handler
        )
        {
            UpdateVacancyCommand command = new( id, ActorId, mapper.ToDetails( request ) );
            OperationResult<VacancyResult> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPut( "{id:guid}/status" )]
        [EndpointSummary( "Изменить статус вакансии" )]
        [EndpointDescription(
            "Принимает Open, Paused или Closed. Сервер проверяет допустимость перехода и состояние воронки."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        public async Task<IActionResult> ChangeStatus(
            Guid id,
            ChangeVacancyStatusRequest request,
            [FromServices] ICommandHandler<ChangeVacancyStatusCommand> handler
        )
        {
            if ( !Enum.TryParse( request.Status, ignoreCase: true, out VacancyStatus status ) ||
                 !string.Equals( request.Status, status.ToString(), StringComparison.OrdinalIgnoreCase ) )
            {
                return this.ToProblem( OperationError.Invalid );
            }

            OperationResult result = await handler.HandleAsync(
                new ChangeVacancyStatusCommand( id, ActorId, status )
            );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpGet( "{id:guid}/recruiters/available" )]
        [EndpointSummary( "Получить рекрутеров для назначения" )]
        [EndpointDescription(
            "Возвращает страницу активных рекрутеров, которых можно назначить на вакансию."
        )]
        [ProducesResponseType<IReadOnlyList<VacancyRecruiterDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<VacancyRecruiterDto>>> ListAvailableRecruiters(
            Guid id,
            [FromServices]
            IQueryHandlerWithResult<ListAvailableVacancyRecruitersQuery, IReadOnlyList<VacancyRecruiterResult>> handler,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListAvailableVacancyRecruitersQuery query = new( id, ActorId, offset, limit );
            OperationResult<IReadOnlyList<VacancyRecruiterResult>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpPut( "{id:guid}/recruiters/{employeeId:guid}" )]
        [EndpointSummary( "Назначить рекрутера на вакансию" )]
        [EndpointDescription(
            "Добавляет активного сотрудника с ролью Recruiter в список ответственных."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> AssignRecruiter(
            Guid id,
            Guid employeeId,
            [FromServices] ICommandHandler<AssignVacancyRecruiterCommand> handler
        )
        {
            AssignVacancyRecruiterCommand command = new( id, ActorId, employeeId );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{id:guid}/recruiters/{employeeId:guid}" )]
        [EndpointSummary( "Снять рекрутера с вакансии" )]
        [EndpointDescription(
            "Сервер проверяет активные отклики, за которые отвечает этот рекрутер."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> RemoveRecruiter(
            Guid id,
            Guid employeeId,
            [FromServices] ICommandHandler<RemoveVacancyRecruiterCommand> handler
        )
        {
            RemoveVacancyRecruiterCommand command = new( id, ActorId, employeeId );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{id:guid}" )]
        [EndpointSummary( "Архивировать вакансию" )]
        [EndpointDescription(
            "Активные отклики препятствуют архивации. История отбора сохраняется."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        public async Task<IActionResult> Archive(
            Guid id,
            [FromServices] ICommandHandler<ArchiveVacancyCommand> handler
        )
        {
            ArchiveVacancyCommand command = new( id, ActorId );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );

        [HttpGet( "departments" )]
        [EndpointSummary( "Получить подразделения для вакансии" )]
        [ProducesResponseType<IReadOnlyList<DepartmentOptionDto>>( StatusCodes.Status200OK, "application/json" )]
        public async Task<ActionResult<IReadOnlyList<DepartmentOptionDto>>> ListVacancyDepartments(
            [FromServices] IQueryHandlerWithResult<ListVacancyDepartmentsQuery, DepartmentOptionResult[]> handler
        )
        {
            OperationResult<DepartmentOptionResult[]> result = await handler.HandleAsync(
                new ListVacancyDepartmentsQuery()
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "departments/{departmentId:guid}/hiring-managers" )]
        [EndpointSummary( "Получить руководителей найма" )]
        [ProducesResponseType<IReadOnlyList<EmployeeOptionDto>>( StatusCodes.Status200OK, "application/json" )]
        public async Task<ActionResult<IReadOnlyList<EmployeeOptionDto>>> ListHiringManagers(
            Guid departmentId,
            [FromServices] IQueryHandlerWithResult<ListHiringManagersQuery, EmployeeOptionResult[]> handler
        )
        {
            OperationResult<EmployeeOptionResult[]> result = await handler.HandleAsync(
                new ListHiringManagersQuery( departmentId )
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }
    }
}