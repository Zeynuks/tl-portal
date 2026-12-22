using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;
using Domain.Recruitment;

namespace Application.UseCases.Candidates.Queries.GetCandidate
{
    internal sealed class GetCandidateQueryHandler(
        ICandidateReadRepository candidateReadRepository,
        IPermissionRepository permissionRepository
    )
        : IQueryHandlerWithResult<GetCandidateQuery, CandidateResult>
    {
        public async Task<OperationResult<CandidateResult>> HandleAsync( GetCandidateQuery query )
        {
            CandidateResult? candidate = await candidateReadRepository.GetByIdAsync( query.Id );

            if ( candidate is not null &&
                 await permissionRepository.HasPermissionAsync( query.ActorId, PermissionName.EmployeeManage ) )
            {
                CandidateDependencies? dependencies = await candidateReadRepository.GetDependenciesAsync( query.Id );
                candidate = candidate with { Removal = dependencies?.GetRemoval().ToString() };
            }

            return candidate is null
                ? OperationResult<CandidateResult>.Failure( OperationError.NotFound )
                : OperationResult<CandidateResult>.Success( candidate );
        }
    }
}