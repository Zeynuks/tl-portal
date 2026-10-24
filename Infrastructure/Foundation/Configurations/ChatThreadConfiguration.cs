using Domain.Communication;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class ChatThreadConfiguration : IEntityTypeConfiguration<ChatThread>
    {
        public void Configure( EntityTypeBuilder<ChatThread> builder )
        {
            builder.ToTable( nameof( ChatThread ) );

            builder.HasKey( x => x.ApplicationId );

            builder.Property( x => x.ApplicationId )
                .ValueGeneratedNever();

            builder.HasOne<JobApplication>()
                .WithMany()
                .HasForeignKey( x => x.ApplicationId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasMany( x => x.Participants )
                .WithOne()
                .HasForeignKey( x => x.ApplicationId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}