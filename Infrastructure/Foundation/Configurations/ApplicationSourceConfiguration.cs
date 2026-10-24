using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class ApplicationSourceConfiguration : IEntityTypeConfiguration<ApplicationSource>
    {
        public void Configure( EntityTypeBuilder<ApplicationSource> builder )
        {
            builder.ToTable( nameof( ApplicationSource ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasIndex( x => x.Code )
                .IsUnique();
        }
    }
}