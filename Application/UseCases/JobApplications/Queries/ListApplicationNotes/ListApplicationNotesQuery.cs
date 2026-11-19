namespace Application.UseCases.JobApplications.Queries.ListApplicationNotes
{
    public sealed record ListApplicationNotesQuery( Guid ApplicationId, Guid ActorId, int Offset, int Limit );
}