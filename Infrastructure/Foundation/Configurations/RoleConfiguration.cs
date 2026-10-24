using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure( EntityTypeBuilder<Role> builder )
        {
            builder.ToTable( nameof( Role ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.Code )
                .HasConversion<string>();

            builder.HasIndex( x => x.Code )
                .IsUnique();

            builder.HasMany( x => x.Permissions )
                .WithOne()
                .HasForeignKey( x => x.RoleId )
                .OnDelete( DeleteBehavior.Cascade );
        }
    }
}