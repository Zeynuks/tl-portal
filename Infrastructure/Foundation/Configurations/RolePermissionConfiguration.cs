using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure( EntityTypeBuilder<RolePermission> builder )
        {
            builder.ToTable( nameof( RolePermission ) );

            builder.HasKey( x => new
            {
                x.RoleId,
                x.PermissionId
            } );

            builder.Property( x => x.RoleId )
                .ValueGeneratedNever();

            builder.Property( x => x.PermissionId )
                .ValueGeneratedNever();

            builder.HasOne<Permission>()
                .WithMany()
                .HasForeignKey( x => x.PermissionId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}