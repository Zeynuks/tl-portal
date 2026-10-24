using Domain.Files;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class CandidateDocumentConfiguration : IEntityTypeConfiguration<CandidateDocument>
    {
        public void Configure( EntityTypeBuilder<CandidateDocument> builder )
        {
            builder.ToTable( nameof( CandidateDocument ) );

            builder.HasKey( x => new
            {
                x.CandidateId,
                x.FileId
            } );

            builder.Property( x => x.CandidateId )
                .ValueGeneratedNever();

            builder.Property( x => x.FileId )
                .ValueGeneratedNever();

            builder.HasOne<Candidate>()
                .WithMany()
                .HasForeignKey( x => x.CandidateId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<StoredFile>()
                .WithMany()
                .HasForeignKey( x => x.FileId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}