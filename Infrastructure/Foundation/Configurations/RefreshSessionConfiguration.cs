using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class RefreshSessionConfiguration : IEntityTypeConfiguration<RefreshSession>
    {
        public void Configure( EntityTypeBuilder<RefreshSession> builder )
        {
            builder.ToTable( nameof( RefreshSession ) );

            builder.HasKey( x => x.Id );

            builder.Property<uint>( "xmin" )
                .IsRowVersion();

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.TokenHash )
                .HasMaxLength( 64 );

            builder.HasIndex( x => x.TokenHash )
                .IsUnique();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.AccountId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<RefreshSession>()
                .WithMany()
                .HasForeignKey( x => x.ReplacedById )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}