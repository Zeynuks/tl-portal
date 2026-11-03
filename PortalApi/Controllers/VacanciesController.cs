using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Vacancies;
using Application.UseCases.Vacancies.Commands.AssignVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.RemoveVacancyRecruiter;
using Application.UseCases.Vacancies.Commands.ArchiveVacancy;
using Application.UseCases.Vacancies.Commands.ChangeVacancyStatus;
using Application.UseCases.Vacancies.Commands.CreateVacancy;
using Application.UseCases.Vacancies.Commands.UpdateVacancy;
using Application.UseCases.Vacancies.Queries.GetVacancy;
using Application.UseCases.Vacancies.Queries.ListVacancies;
using Application.UseCases.Vacancies.Queries.ListAvailableVacancyRecruiters;
using Contracts.VacancyDtos;
using Domain.Identity;
using Domain.Recruitment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route( "api/vacancies" )]
    [Authorize( Policy = nameof( PermissionName.VacancyManage ) )]
    public sealed class VacanciesController( VacancyMapper mapper ) : ControllerBase
    {
        [HttpGet]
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
        public async Task<ActionResult<VacancyDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetVacancyQuery, VacancyResult> handler
        )
        {
            OperationResult<VacancyResult> result = await handler.HandleAsync( new GetVacancyQuery( id, ActorId ) );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpPost]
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
        public async Task<IActionResult> ChangeStatus(
            Guid id,
            ChangeVacancyStatusRequest request,
            [FromServices] ICommandHandlerWithResult<ChangeVacancyStatusCommand, bool> handler
        )
        {
            if ( !Enum.TryParse( request.Status, ignoreCase: true, out VacancyStatus status ) ||
                 !string.Equals( request.Status, status.ToString(), StringComparison.OrdinalIgnoreCase ) )
            {
                return this.ToProblem( OperationError.Invalid );
            }

            OperationResult<bool> result = await handler.HandleAsync(
                new ChangeVacancyStatusCommand( id, ActorId, status )
            );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpGet( "{id:guid}/recruiters/available" )]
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
        public async Task<IActionResult> AssignRecruiter(
            Guid id,
            Guid employeeId,
            [FromServices] ICommandHandlerWithResult<AssignVacancyRecruiterCommand, bool> handler
        )
        {
            AssignVacancyRecruiterCommand command = new( id, ActorId, employeeId );
            OperationResult<bool> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{id:guid}/recruiters/{employeeId:guid}" )]
        public async Task<IActionResult> RemoveRecruiter(
            Guid id,
            Guid employeeId,
            [FromServices] ICommandHandlerWithResult<RemoveVacancyRecruiterCommand, bool> handler
        )
        {
            RemoveVacancyRecruiterCommand command = new( id, ActorId, employeeId );
            OperationResult<bool> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpDelete( "{id:guid}" )]
        public async Task<IActionResult> Archive(
            Guid id,
            [FromServices] ICommandHandlerWithResult<ArchiveVacancyCommand, bool> handler
        )
        {
            ArchiveVacancyCommand command = new( id, ActorId );
            OperationResult<bool> result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}