namespace Application.UseCases.JobApplications.Commands.MoveJobApplication
{
    public sealed record MoveJobApplicationCommand(
        Guid Id,
        Guid ActorId,
        Guid StageId,
        int ExpectedSequence,
        string? Feedback
    );
}