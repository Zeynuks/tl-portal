using System.ComponentModel.DataAnnotations;

namespace Contracts.CandidateDocumentDtos
{
    public sealed class CandidateDocumentDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Name { get; init; } = null!;

        [Required]
        public string ContentType { get; init; } = null!;

        [Required]
        public long SizeBytes { get; init; }

        public string? Label { get; init; }

        [Required]
        public DateTime UploadedAt { get; init; }
    }
}