using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.Employees;
using Application.UseCases.JobApplications.Commands.AddStageFeedback;
using Application.UseCases.JobApplications.Commands.CreateApplicationNote;
using Application.UseCases.JobApplications.Commands.CreateJobApplication;
using Application.UseCases.JobApplications.Commands.DecideJobApplication;
using Application.UseCases.JobApplications.Commands.MoveJobApplication;
using Application.UseCases.JobApplications.Queries.GetStaffJobApplication;
using Application.UseCases.JobApplications.Queries.GetVacancyKanban;
using Application.UseCases.JobApplications.Queries.ListApplicationNotes;
using Application.UseCases.JobApplications.Queries.ListApplicationSources;
using Application.UseCases.JobApplications.Queries.ListAssignedRecruiters;
using Application.UseCases.JobApplications.Queries.ListCandidateMentors;
using Application.UseCases.JobApplications.Queries.ListRejectionReasons;
using Application.UseCases.JobApplications.Queries.ListStaffJobApplications;
using Application.UseCases.JobApplications;
using Contracts.EmployeeDtos;
using Contracts.JobApplicationDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Отклики" )]
    [Route( "api/applications" )]
    [Authorize]
    public sealed class JobApplicationsController( JobApplicationMapper mapper ) : ControllerBase
    {
        [HttpPost]
        [EndpointSummary( "Создать отклик" )]
        [EndpointDescription(
            "Привязывает найденного по email кандидата к вакансии, назначает рекрутера и ментора, создаёт первый переход и чат."
        )]
        [ProducesResponseType<CreatedJobApplicationDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<ActionResult<CreatedJobApplicationDto>> Create(
            CreateJobApplicationRequest request,
            [FromServices] ICommandHandlerWithResult<CreateJobApplicationCommand, CreatedJobApplicationResult> handler
        )
        {
            OperationResult<CreatedJobApplicationResult> result = await handler.HandleAsync(
                mapper.ToCommand( request, ActorId )
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : StatusCode( StatusCodes.Status201Created, mapper.ToDto( result.Value! ) );
        }

        [HttpGet( "sources" )]
        [EndpointSummary( "Получить источники откликов" )]
        [EndpointDescription(
            "Возвращает справочник для выбора источника при создании отклика."
        )]
        [ProducesResponseType<IReadOnlyList<ApplicationSourceDto>>( StatusCodes.Status200OK, "application/json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<ActionResult<IReadOnlyList<ApplicationSourceDto>>> ListSources(
            [FromServices]
            IQueryHandlerWithResult<ListApplicationSourcesQuery, IReadOnlyList<ApplicationSourceResult>> handler
        )
        {
            OperationResult<IReadOnlyList<ApplicationSourceResult>> result = await handler.HandleAsync(
                new ListApplicationSourcesQuery()
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "mentors" )]
        [EndpointSummary( "Получить менторов для назначения" )]
        [EndpointDescription(
            "Возвращает страницу активных сотрудников с ролью Mentor."
        )]
        [ProducesResponseType<IReadOnlyList<CandidateMentorDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<ActionResult<IReadOnlyList<CandidateMentorDto>>> ListMentors(
            [FromServices]
            IQueryHandlerWithResult<ListCandidateMentorsQuery, IReadOnlyList<CandidateMentorResult>> handler,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListCandidateMentorsQuery query = new( offset, limit );
            OperationResult<IReadOnlyList<CandidateMentorResult>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet]
        [EndpointSummary( "Получить служебный список откликов" )]
        [EndpointDescription(
            "Возвращает доступные отклики с фильтрами по вакансии, кандидату, этапу и признаку активного отбора."
        )]
        [ProducesResponseType<IReadOnlyList<StaffJobApplicationSummaryDto>>( StatusCodes.Status200OK,
            "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationView ) )]
        public async Task<ActionResult<IReadOnlyList<StaffJobApplicationSummaryDto>>> List(
            [FromServices]
            IQueryHandlerWithResult<ListStaffJobApplicationsQuery, IReadOnlyList<StaffJobApplicationSummary>> handler,
            [FromQuery] Guid? vacancyId,
            [FromQuery] Guid? candidateId,
            [FromQuery] Guid? stageId,
            [FromQuery] bool activeOnly = false,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListStaffJobApplicationsQuery query = new(
                ActorId,
                vacancyId,
                candidateId,
                stageId,
                activeOnly,
                offset,
                limit
            );
            OperationResult<IReadOnlyList<StaffJobApplicationSummary>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "~/api/vacancies/{vacancyId:guid}/kanban" )]
        [EndpointSummary( "Получить колонки Kanban" )]
        [EndpointDescription(
            "Возвращает действующие этапы вакансии и число доступных активных откликов на каждом этапе."
        )]
        [ProducesResponseType<IReadOnlyList<KanbanColumnDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationView ) )]
        public async Task<ActionResult<IReadOnlyList<KanbanColumnDto>>> GetKanban(
            Guid vacancyId,
            [FromServices] IQueryHandlerWithResult<GetVacancyKanbanQuery, IReadOnlyList<KanbanColumnResult>> handler
        )
        {
            OperationResult<IReadOnlyList<KanbanColumnResult>> result = await handler.HandleAsync(
                new GetVacancyKanbanQuery( vacancyId, ActorId )
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "{id:guid}" )]
        [EndpointSummary( "Получить служебную карточку отклика" )]
        [EndpointDescription(
            "Возвращает историю переходов с внутренними комментариями и сведения о финальном решении."
        )]
        [ProducesResponseType<StaffJobApplicationDetailDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationView ) )]
        public async Task<ActionResult<StaffJobApplicationDetailDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetStaffJobApplicationQuery, StaffJobApplicationDetail> handler
        )
        {
            OperationResult<StaffJobApplicationDetail> result = await handler.HandleAsync(
                new GetStaffJobApplicationQuery( id, ActorId )
            );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        [HttpGet( "{id:guid}/notes" )]
        [EndpointSummary( "Получить внутренние заметки" )]
        [EndpointDescription(
            "Возвращает страницу заметок от старых к новым. Доступ сверяется с назначением на отклик."
        )]
        [ProducesResponseType<IReadOnlyList<ApplicationNoteDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationView ) )]
        public async Task<ActionResult<IReadOnlyList<ApplicationNoteDto>>> ListNotes(
            Guid id,
            [FromServices]
            IQueryHandlerWithResult<ListApplicationNotesQuery, IReadOnlyList<ApplicationNoteResult>> handler,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListApplicationNotesQuery query = new( id, ActorId, offset, limit );
            OperationResult<IReadOnlyList<ApplicationNoteResult>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpPost( "{id:guid}/notes" )]
        [EndpointSummary( "Добавить внутреннюю заметку" )]
        [EndpointDescription(
            "Принимает текст заметки. Автор и время определяются сервером. Заметки можно добавлять и после завершения отбора."
        )]
        [ProducesResponseType<ApplicationNoteDto>( StatusCodes.Status201Created, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<ActionResult<ApplicationNoteDto>> CreateNote(
            Guid id,
            CreateApplicationNoteRequest request,
            [FromServices] ICommandHandlerWithResult<CreateApplicationNoteCommand, ApplicationNoteResult> handler
        )
        {
            CreateApplicationNoteCommand command = new( id, ActorId, request.Body );
            OperationResult<ApplicationNoteResult> result = await handler.HandleAsync( command );

            return result.Error is { } error
                ? this.ToProblem( error )
                : StatusCode( StatusCodes.Status201Created, mapper.ToDto( result.Value! ) );
        }

        [HttpPost( "{id:guid}/stage-transitions" )]
        [EndpointSummary( "Перевести отклик на новый этап" )]
        [EndpointDescription(
            "Принимает ID этапа, номер текущего перехода expectedSequence и необязательный внутренний комментарий feedback. Устаревший номер или завершённый отбор дают 409."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<IActionResult> Move(
            Guid id,
            MoveJobApplicationRequest request,
            [FromServices] ICommandHandler<MoveJobApplicationCommand> handler
        )
        {
            MoveJobApplicationCommand command = new(
                id,
                ActorId,
                request.StageId,
                request.ExpectedSequence,
                request.Feedback
            );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpPost( "{id:guid}/stage-transitions/{sequence:int}/feedback" )]
        [EndpointSummary( "Добавить внутренний комментарий к выполненному переходу" )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<IActionResult> AddStageFeedback(
            Guid id,
            int sequence,
            AddStageFeedbackRequest request,
            [FromServices] ICommandHandler<AddStageFeedbackCommand> handler
        )
        {
            AddStageFeedbackCommand command = new(
                id,
                ActorId,
                sequence,
                request.Feedback
            );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        [HttpGet( "rejection-reasons" )]
        [EndpointSummary( "Получить причины отказа" )]
        [EndpointDescription(
            "Возвращает справочник для оформления решения об отказе."
        )]
        [ProducesResponseType<IReadOnlyList<RejectionReasonDto>>( StatusCodes.Status200OK, "application/json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<ActionResult<IReadOnlyList<RejectionReasonDto>>> ListRejectionReasons(
            [FromServices]
            IQueryHandlerWithResult<ListRejectionReasonsQuery, IReadOnlyList<RejectionReasonResult>> handler
        )
        {
            OperationResult<IReadOnlyList<RejectionReasonResult>> result = await handler.HandleAsync(
                new ListRejectionReasonsQuery()
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpPost( "{id:guid}/decision" )]
        [EndpointSummary( "Завершить отбор по отклику" )]
        [EndpointDescription(
            "Принимает Hired или Rejected. При отказе требуется rejectionReasonId. После завершения новые переходы по этапам запрещены."
        )]
        [ProducesResponseType( StatusCodes.Status204NoContent )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status409Conflict, "application/problem+json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status415UnsupportedMediaType, "application/problem+json" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        public async Task<IActionResult> Decide(
            Guid id,
            DecideJobApplicationRequest request,
            [FromServices] ICommandHandler<DecideJobApplicationCommand> handler
        )
        {
            DecideJobApplicationCommand command = new( id, ActorId, request.Outcome, request.RejectionReasonId );
            OperationResult result = await handler.HandleAsync( command );

            return result.Error is { } error ? this.ToProblem( error ) : NoContent();
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );

        [HttpGet( "vacancies/{vacancyId:guid}/recruiters" )]
        [EndpointSummary( "Получить назначенных рекрутеров" )]
        [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
        [ProducesResponseType<IReadOnlyList<EmployeeOptionDto>>( StatusCodes.Status200OK, "application/json" )]
        public async Task<ActionResult<IReadOnlyList<EmployeeOptionDto>>> ListAssignedRecruiters(
            Guid vacancyId,
            [FromServices] IQueryHandlerWithResult<ListAssignedRecruitersQuery, EmployeeOptionResult[]> handler
        )
        {
            OperationResult<EmployeeOptionResult[]> result = await handler.HandleAsync(
                new ListAssignedRecruitersQuery( vacancyId, ActorId )
            );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }
    }
}