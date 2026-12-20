namespace Application.UseCases.JobApplications.Commands.AddStageFeedback
{
    public sealed record AddStageFeedbackCommand(
        Guid Id,
        Guid ActorId,
        int Sequence,
        string Feedback
    );
}