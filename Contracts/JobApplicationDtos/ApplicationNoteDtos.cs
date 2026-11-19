using System.ComponentModel.DataAnnotations;

namespace Contracts.JobApplicationDtos
{
    public sealed class CreateApplicationNoteRequest
    {
        [Required]
        public string Body { get; init; } = null!;
    }

    public sealed class ApplicationNoteDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public Guid AuthorAccountId { get; init; }

        [Required]
        public string Body { get; init; } = null!;

        [Required]
        public DateTime CreatedAt { get; init; }
    }
}