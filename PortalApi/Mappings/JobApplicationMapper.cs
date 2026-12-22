using Application.UseCases.Employees;
using Application.UseCases.JobApplications.Commands.CreateJobApplication;
using Application.UseCases.JobApplications;
using Contracts.EmployeeDtos;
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
        public partial StaffJobApplicationSummaryDto ToDto( StaffJobApplicationSummary summary );
        public partial StaffJobApplicationDetailDto ToDto( StaffJobApplicationDetail detail );
        public partial JobApplicationSummaryDto ToDto( JobApplicationSummary summary );
        public partial CandidateJobApplicationDetailDto ToDto( CandidateJobApplicationDetail detail );
        public partial KanbanColumnDto ToDto( KanbanColumnResult column );
        public partial RejectionReasonDto ToDto( RejectionReasonResult reason );
        public partial ApplicationNoteDto ToDto( ApplicationNoteResult note );

        public partial EmployeeOptionDto ToDto( EmployeeOptionResult result );
    }
}