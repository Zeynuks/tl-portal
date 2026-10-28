using Domain.Common;
using Domain.Files;
using Domain.Identity;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class CandidateConfiguration : IEntityTypeConfiguration<Candidate>
    {
        public void Configure( EntityTypeBuilder<Candidate> builder )
        {
            builder.ToTable( nameof( Candidate ) );

            builder.Ignore( x => x.Name );

            builder.Property<string>( "FirstName" )
                .HasMaxLength( PersonName.MaxLength );

            builder.Property<string>( "LastName" )
                .HasMaxLength( PersonName.MaxLength );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Ignore( x => x.DomainEvents );

            builder.HasIndex( x => x.AccountId )
                .IsUnique();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.AccountId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<StoredFile>()
                .WithMany()
                .HasForeignKey( x => x.AvatarFileId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}