namespace Application.UseCases.CandidateDocuments.Commands.DeleteCandidateDocument
{
    public sealed record DeleteCandidateDocumentCommand(
        Guid? CandidateId,
        Guid ActorId,
        Guid FileId,
        CancellationToken CancellationToken
    );
}