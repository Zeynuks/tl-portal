using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class RejectionReasonConfiguration : IEntityTypeConfiguration<RejectionReason>
    {
        public void Configure( EntityTypeBuilder<RejectionReason> builder )
        {
            builder.ToTable( nameof( RejectionReason ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasIndex( x => x.Code )
                .IsUnique();
        }
    }
}