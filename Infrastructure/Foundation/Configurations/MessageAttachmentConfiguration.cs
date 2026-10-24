using Domain.Communication;
using Domain.Files;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class MessageAttachmentConfiguration : IEntityTypeConfiguration<MessageAttachment>
    {
        public void Configure( EntityTypeBuilder<MessageAttachment> builder )
        {
            builder.ToTable( nameof( MessageAttachment ) );

            builder.HasKey( x => new
            {
                x.MessageId,
                x.FileId
            } );

            builder.Property( x => x.MessageId )
                .ValueGeneratedNever();

            builder.Property( x => x.FileId )
                .ValueGeneratedNever();

            builder.HasOne<StoredFile>()
                .WithMany()
                .HasForeignKey( x => x.FileId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}