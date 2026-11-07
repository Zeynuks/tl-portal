using Application.UseCases.JobApplications;
using Application.UseCases.JobApplications.Commands.CreateJobApplication;
using Contracts.JobApplicationDtos;
using Riok.Mapperly.Abstractions;

namespace PortalApi.Mappings
{
    [Mapper]
    public sealed partial class JobApplicationMapper
    {
        public partial CreateJobApplicationCommand ToCommand( CreateJobApplicationRequest request, Guid actorId );
        public partial CreatedJobApplicationDto ToDto( CreatedJobApplicationResult application );
        public partial ApplicationSourceDto ToDto( ApplicationSourceResult source );
        public partial CandidateMentorDto ToDto( CandidateMentorResult mentor );
    }
}