namespace Domain.Files
{
    public sealed class CandidateDocument
    {
        public Guid CandidateId { get; private set; }
        public Guid FileId { get; private set; }
        public string? DocumentLabel { get; private set; }

        public CandidateDocument(
            Guid candidateId,
            Guid fileId,
            string? documentLabel
        )
        {
            CandidateId = candidateId;
            FileId = fileId;
            DocumentLabel = documentLabel;
        }
    }
}