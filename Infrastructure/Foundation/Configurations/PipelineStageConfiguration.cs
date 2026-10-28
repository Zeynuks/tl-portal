using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class PipelineStageConfiguration : IEntityTypeConfiguration<PipelineStage>
    {
        public void Configure( EntityTypeBuilder<PipelineStage> builder )
        {
            builder.ToTable( nameof( PipelineStage ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasIndex( x => new
                {
                    x.VacancyId,
                    x.Position
                } )
                .IsUnique();
        }
    }
}