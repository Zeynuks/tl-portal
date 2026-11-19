using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.JobApplications.Queries.ListApplicationNotes
{
    internal sealed class ListApplicationNotesQueryHandler(
        IJobApplicationReadRepository jobApplicationReadRepository,
        IUserRepository userRepository
    ) : IQueryHandlerWithResult<ListApplicationNotesQuery, IReadOnlyList<ApplicationNoteResult>>
    {
        public async Task<OperationResult<IReadOnlyList<ApplicationNoteResult>>> HandleAsync(
            ListApplicationNotesQuery query
        )
        {
            if ( query.Offset < 0 || query.Limit is < 1 or > 100 )
            {
                return OperationResult<IReadOnlyList<ApplicationNoteResult>>.Failure( OperationError.Invalid );
            }

            bool isAdmin = await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<ApplicationNoteResult>? notes = await jobApplicationReadRepository.ListNotesAsync(
                query.ApplicationId,
                query.ActorId,
                isAdmin,
                query.Offset,
                query.Limit
            );

            return notes is null
                ? OperationResult<IReadOnlyList<ApplicationNoteResult>>.Failure( OperationError.NotFound )
                : OperationResult<IReadOnlyList<ApplicationNoteResult>>.Success( notes );
        }
    }
}