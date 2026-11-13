namespace Application.UseCases.CandidateDocuments.Queries.ListCandidateDocuments
{
    public sealed record ListCandidateDocumentsQuery( Guid? CandidateId, Guid ActorId, int Offset, int Limit );
}