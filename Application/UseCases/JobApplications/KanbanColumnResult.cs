namespace Application.UseCases.JobApplications
{
    public sealed record KanbanColumnResult( Guid StageId, string Name, int Position, int ActiveCount );
}