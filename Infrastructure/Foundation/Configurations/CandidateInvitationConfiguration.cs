using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class CandidateInvitationConfiguration : IEntityTypeConfiguration<CandidateInvitation>
    {
        public void Configure( EntityTypeBuilder<CandidateInvitation> builder )
        {
            builder.ToTable( nameof( CandidateInvitation ) );

            builder.HasKey( x => x.Id );

            builder.Property<uint>( "xmin" )
                .IsRowVersion();

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasIndex( x => x.TokenHash )
                .IsUnique();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.AccountId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.IssuedByAccountId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}