using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class AccountRoleConfiguration : IEntityTypeConfiguration<AccountRole>
    {
        public void Configure( EntityTypeBuilder<AccountRole> builder )
        {
            builder.ToTable( nameof( AccountRole ) );

            builder.HasKey( x => new
            {
                x.AccountId,
                x.RoleId
            } );

            builder.Property( x => x.AccountId )
                .ValueGeneratedNever();

            builder.Property( x => x.RoleId )
                .ValueGeneratedNever();

            builder.HasOne<Role>()
                .WithMany()
                .HasForeignKey( x => x.RoleId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}