using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure( EntityTypeBuilder<User> builder )
        {
            builder.ToTable( nameof( User ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.Status )
                .HasConversion<string>();

            builder.Ignore( x => x.DomainEvents );

            builder.Property( x => x.Email )
                .HasConversion( email => email.Value, value => EmailAddress.Create( value ) )
                .HasMaxLength( EmailAddress.MaxLength );

            builder.HasIndex( x => x.Email )
                .IsUnique();

            builder.HasMany( x => x.Roles )
                .WithOne()
                .HasForeignKey( x => x.AccountId )
                .OnDelete( DeleteBehavior.Cascade );
        }
    }
}