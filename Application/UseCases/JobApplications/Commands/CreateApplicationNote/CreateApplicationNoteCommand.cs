namespace Application.UseCases.JobApplications.Commands.CreateApplicationNote
{
    public sealed record CreateApplicationNoteCommand( Guid ApplicationId, Guid ActorId, string Body );
}