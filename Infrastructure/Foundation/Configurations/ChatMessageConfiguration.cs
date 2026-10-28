using Domain.Communication;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
    {
        public void Configure( EntityTypeBuilder<ChatMessage> builder )
        {
            builder.ToTable( nameof( ChatMessage ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasIndex( x => new
            {
                x.ApplicationId,
                x.SentAt,
                x.Id
            } );

            builder.HasOne<ChatThread>()
                .WithMany()
                .HasForeignKey( x => x.ApplicationId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<ChatParticipant>()
                .WithMany()
                .HasForeignKey( x => new
                {
                    x.ApplicationId,
                    x.AuthorAccountId
                } )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasMany( x => x.Attachments )
                .WithOne()
                .HasForeignKey( x => x.MessageId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}