namespace Application.UseCases.Vacancies.Commands.MovePipelineStage
{
    public sealed record MovePipelineStageCommand( Guid VacancyId, Guid ActorId, Guid StageId, int Position );
}