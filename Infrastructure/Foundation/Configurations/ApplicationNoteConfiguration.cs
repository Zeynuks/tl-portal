using Domain.Identity;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class ApplicationNoteConfiguration : IEntityTypeConfiguration<ApplicationNote>
    {
        public void Configure( EntityTypeBuilder<ApplicationNote> builder )
        {
            builder.ToTable( nameof( ApplicationNote ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasOne<JobApplication>()
                .WithMany()
                .HasForeignKey( x => x.ApplicationId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.AuthorAccountId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}