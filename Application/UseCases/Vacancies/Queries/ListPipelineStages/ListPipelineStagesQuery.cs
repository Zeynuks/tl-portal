namespace Application.UseCases.Vacancies.Queries.ListPipelineStages
{
    public sealed record ListPipelineStagesQuery( Guid VacancyId, Guid ActorId );
}