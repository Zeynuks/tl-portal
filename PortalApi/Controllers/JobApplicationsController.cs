using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Application.CQRSInterfaces;
using Application.UseCases.JobApplications;
using Application.UseCases.JobApplications.Commands.CreateJobApplication;
using Application.UseCases.JobApplications.Queries.ListApplicationSources;
using Application.UseCases.JobApplications.Queries.ListCandidateMentors;
using Contracts.JobApplicationDtos;
using Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalApi.Mappings;

namespace PortalApi.Controllers
{
    [ApiController]
    [Route( "api/applications" )]
    [Authorize( Policy = nameof( PermissionName.ApplicationManage ) )]
    public sealed class JobApplicationsController( JobApplicationMapper mapper ) : ControllerBase
    {
        [HttpPost]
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

        private Guid ActorId => Guid.Parse( User.FindFirstValue( JwtRegisteredClaimNames.Sub )! );
    }
}