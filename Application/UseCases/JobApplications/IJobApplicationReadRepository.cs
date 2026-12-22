using Application.UseCases.Employees;

namespace Application.UseCases.JobApplications
{
    public interface IJobApplicationReadRepository
    {
        Task<IReadOnlyList<StaffJobApplicationSummary>> ListStaffAsync(
            Guid actorId,
            bool isAdmin,
            Guid? vacancyId,
            Guid? candidateId,
            Guid? stageId,
            bool activeOnly,
            int offset,
            int limit
        );

        Task<IReadOnlyList<KanbanColumnResult>?> GetKanbanAsync( Guid vacancyId, Guid actorId, bool isAdmin );
        Task<StaffJobApplicationDetail?> GetStaffAsync( Guid id, Guid actorId, bool isAdmin );
        Task<IReadOnlyList<JobApplicationSummary>> ListCandidateAsync( Guid actorId, int offset, int limit );
        Task<CandidateJobApplicationDetail?> GetCandidateAsync( Guid id, Guid actorId );
        Task<IReadOnlyList<RejectionReasonResult>> ListRejectionReasonsAsync();

        Task<IReadOnlyList<ApplicationNoteResult>?> ListNotesAsync(
            Guid applicationId,
            Guid actorId,
            bool isAdmin,
            int offset,
            int limit
        );

        Task<EmployeeOptionResult[]?> ListAssignedRecruitersAsync(
            Guid vacancyId,
            Guid actorId,
            bool isAdmin
        );
    }
}