using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class InterviewFeedbackConfiguration : IEntityTypeConfiguration<InterviewFeedback>
    {
        public void Configure( EntityTypeBuilder<InterviewFeedback> builder )
        {
            builder.ToTable( nameof( InterviewFeedback ) );

            builder.HasKey( x => x.InterviewId );

            builder.Property( x => x.InterviewId )
                .ValueGeneratedNever();

            builder.Property( x => x.Recommendation )
                .HasConversion<string>();
        }
    }
}