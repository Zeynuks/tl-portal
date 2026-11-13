using Domain.Files;
using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class StoredFileConfiguration : IEntityTypeConfiguration<StoredFile>
    {
        public void Configure( EntityTypeBuilder<StoredFile> builder )
        {
            builder.ToTable( nameof( StoredFile ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.OriginalName )
                .HasMaxLength( StoredFile.MaxOriginalNameLength );

            builder.HasIndex( x => x.StorageKey )
                .IsUnique();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.UploadedByAccountId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}