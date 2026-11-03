namespace Application.UseCases.Vacancies.Commands.RenamePipelineStage
{
    public sealed record RenamePipelineStageCommand( Guid VacancyId, Guid ActorId, Guid StageId, string Name );
}