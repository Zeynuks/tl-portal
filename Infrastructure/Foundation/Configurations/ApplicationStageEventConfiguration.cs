using Domain.Identity;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class ApplicationStageEventConfiguration : IEntityTypeConfiguration<ApplicationStageEvent>
    {
        public void Configure( EntityTypeBuilder<ApplicationStageEvent> builder )
        {
            builder.ToTable( nameof( ApplicationStageEvent ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasIndex( x => new
                {
                    x.ApplicationId,
                    x.SequenceNumber
                } )
                .IsUnique();

            builder.HasOne<PipelineStage>()
                .WithMany()
                .HasForeignKey( x => x.FromStageId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<PipelineStage>()
                .WithMany()
                .HasForeignKey( x => x.ToStageId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.ChangedByAccountId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}