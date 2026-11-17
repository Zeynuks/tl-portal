using System.ComponentModel.DataAnnotations;

namespace Contracts.VacancyDtos
{
    public sealed class AddPipelineStageRequest
    {
        [Required]
        public string Name { get; init; } = null!;

        public int Position { get; init; }
    }

    public sealed class RenamePipelineStageRequest
    {
        [Required]
        public string Name { get; init; } = null!;
    }

    public sealed class MovePipelineStageRequest
    {
        public int Position { get; init; }
    }

    public sealed class ChangeVacancyStatusRequest
    {
        [Required]
        public string Status { get; init; } = null!;
    }

    public sealed class PipelineStageDto
    {
        [Required]
        public Guid Id { get; init; }

        [Required]
        public string Name { get; init; } = null!;

        [Required]
        public int Position { get; init; }

        public DateTime? ArchivedAt { get; init; }
    }
}