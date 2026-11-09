namespace Application.UseCases.JobApplications.Commands.DecideJobApplication
{
    public sealed record DecideJobApplicationCommand( Guid Id, Guid ActorId, string Outcome, Guid? RejectionReasonId );
}