using System.ComponentModel.DataAnnotations;

namespace Contracts.VacancyDtos
{
    public sealed record AddPipelineStageRequest( [Required] string Name, int Position );

    public sealed record RenamePipelineStageRequest( [Required] string Name );

    public sealed record MovePipelineStageRequest( int Position );

    public sealed record ChangeVacancyStatusRequest( [Required] string Status );

    public sealed record PipelineStageDto( Guid Id, string Name, int Position, DateTime? ArchivedAt );
}