namespace Application.UseCases.JobApplications
{
    public sealed record ApplicationNoteResult( Guid Id, Guid AuthorAccountId, string Body, DateTime CreatedAt );
}