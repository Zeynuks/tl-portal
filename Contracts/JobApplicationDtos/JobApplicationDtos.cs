using System.ComponentModel.DataAnnotations;

namespace Contracts.JobApplicationDtos
{
    public sealed record CreateJobApplicationRequest(
        [Required][EmailAddress][StringLength( 254 )]
        string CandidateEmail,
        Guid VacancyId,
        Guid SourceId,
        Guid RecruiterEmployeeId,
        Guid MentorEmployeeId
    );

    public sealed record CreatedJobApplicationDto(
        Guid Id,
        Guid CandidateId,
        Guid VacancyId,
        Guid SourceId,
        Guid RecruiterEmployeeId,
        Guid MentorEmployeeId,
        Guid CurrentStageId
    );

    public sealed record ApplicationSourceDto( Guid Id, string Code, string Name );

    public sealed record CandidateMentorDto( Guid EmployeeId, string FirstName, string LastName );
}