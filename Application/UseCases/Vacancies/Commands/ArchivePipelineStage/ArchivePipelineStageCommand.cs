namespace Application.UseCases.Vacancies.Commands.ArchivePipelineStage
{
    public sealed record ArchivePipelineStageCommand( Guid VacancyId, Guid ActorId, Guid StageId );
}