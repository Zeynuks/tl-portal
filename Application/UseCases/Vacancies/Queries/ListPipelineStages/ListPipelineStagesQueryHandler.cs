using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Vacancies.Queries.ListPipelineStages
{
    internal sealed class ListPipelineStagesQueryHandler(
        IVacancyReadRepository vacancyReadRepository,
        IUserRepository userRepository
    )
        : IQueryHandlerWithResult<ListPipelineStagesQuery, IReadOnlyList<PipelineStageResult>>
    {
        public async Task<OperationResult<IReadOnlyList<PipelineStageResult>>> HandleAsync(
            ListPipelineStagesQuery query )
        {
            bool isAdmin = await userRepository.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<PipelineStageResult>? stages = await vacancyReadRepository.ListStagesAsync(
                query.VacancyId,
                query.ActorId,
                isAdmin
            );

            return stages is null
                ? OperationResult<IReadOnlyList<PipelineStageResult>>.Failure( OperationError.NotFound )
                : OperationResult<IReadOnlyList<PipelineStageResult>>.Success( stages );
        }
    }
}