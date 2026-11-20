using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.JobApplications;
using Application.UseCases.JobApplications.Queries.GetOwnJobApplication;
using Application.UseCases.JobApplications.Queries.ListOwnJobApplications;
using Contracts.JobApplicationDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Tags( "Кабинет кандидата" )]
    [Route( "api/me/applications" )]
    [Authorize( Policy = nameof( PermissionName.OwnApplicationView ) )]
    public sealed class OwnJobApplicationsController( JobApplicationMapper mapper ) : ControllerBase
    {
        [HttpGet]
        [EndpointSummary( "Получить свои отклики" )]
        [EndpointDescription(
            "Возвращает страницы сводок по откликам текущего кандидата с актуальным этапом и итогом отбора."
        )]
        [ProducesResponseType<IReadOnlyList<JobApplicationSummaryDto>>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status400BadRequest, "application/problem+json" )]
        public async Task<ActionResult<IReadOnlyList<JobApplicationSummaryDto>>> List(
            [FromServices]
            IQueryHandlerWithResult<ListOwnJobApplicationsQuery, IReadOnlyList<JobApplicationSummary>> handler,
            [FromQuery] int offset = 0,
            [FromQuery] int limit = 50
        )
        {
            ListOwnJobApplicationsQuery query = new( ActorId, offset, limit );
            OperationResult<IReadOnlyList<JobApplicationSummary>> result = await handler.HandleAsync( query );

            return result.Error is { } error
                ? this.ToProblem( error )
                : Ok( result.Value!.Select( mapper.ToDto ).ToArray() );
        }

        [HttpGet( "{id:guid}" )]
        [EndpointSummary( "Получить подробности своего отклика" )]
        [EndpointDescription(
            "Содержит публичную историю этапов и контакты назначенных сотрудников, если их аккаунты и роли действуют."
        )]
        [ProducesResponseType<CandidateJobApplicationDetailDto>( StatusCodes.Status200OK, "application/json" )]
        [ProducesResponseType<ProblemDetails>( StatusCodes.Status404NotFound, "application/problem+json" )]
        public async Task<ActionResult<CandidateJobApplicationDetailDto>> Get(
            Guid id,
            [FromServices] IQueryHandlerWithResult<GetOwnJobApplicationQuery, CandidateJobApplicationDetail> handler
        )
        {
            OperationResult<CandidateJobApplicationDetail> result = await handler.HandleAsync(
                new GetOwnJobApplicationQuery( id, ActorId )
            );

            return result.Error is { } error ? this.ToProblem( error ) : Ok( mapper.ToDto( result.Value! ) );
        }

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}