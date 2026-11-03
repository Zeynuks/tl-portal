namespace Application.UseCases.Vacancies.Commands.AddPipelineStage
{
    public sealed record AddPipelineStageCommand( Guid VacancyId, Guid ActorId, string Name, int Position );
}