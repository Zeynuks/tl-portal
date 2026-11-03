using Domain.Recruitment;

namespace Application.UseCases.Vacancies
{
    public sealed record PipelineStageResult( Guid Id, string Name, int Position, DateTime? ArchivedAt )
    {
        public static PipelineStageResult From( PipelineStage stage )
        {
            return new PipelineStageResult( stage.Id, stage.Name, stage.Position, stage.ArchivedAt );
        }
    }
}