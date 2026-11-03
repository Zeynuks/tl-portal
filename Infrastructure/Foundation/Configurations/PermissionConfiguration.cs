using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure( EntityTypeBuilder<Permission> builder )
        {
            builder.ToTable( nameof( Permission ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.Code )
                .HasConversion<string>();

            builder.HasIndex( x => x.Code )
                .IsUnique();
        }
    }
}