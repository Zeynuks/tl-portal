namespace Application.UseCases.Candidates.Queries.ListCandidates
{
    public sealed record ListCandidatesQuery( string? Email, int Offset, int Limit );
}