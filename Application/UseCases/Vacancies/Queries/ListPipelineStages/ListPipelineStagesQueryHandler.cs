using Application.CQRSInterfaces;
using Application.UseCases.Identity;
using Domain.Identity;

namespace Application.UseCases.Vacancies.Queries.ListPipelineStages
{
    internal sealed class ListPipelineStagesQueryHandler( IVacancyReadRepository vacancies, IUserRepository users )
        : IQueryHandlerWithResult<ListPipelineStagesQuery, IReadOnlyList<PipelineStageResult>>
    {
        public async Task<OperationResult<IReadOnlyList<PipelineStageResult>>> HandleAsync(
            ListPipelineStagesQuery query )
        {
            bool isAdmin = await users.HasRoleAsync( query.ActorId, RoleName.Admin );
            IReadOnlyList<PipelineStageResult>? stages = await vacancies.ListStagesAsync(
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