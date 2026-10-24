using Domain.Identity;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class ApplicationDecisionConfiguration : IEntityTypeConfiguration<ApplicationDecision>
    {
        public void Configure( EntityTypeBuilder<ApplicationDecision> builder )
        {
            builder.ToTable( nameof( ApplicationDecision ) );

            builder.HasKey( x => x.ApplicationId );

            builder.Property( x => x.ApplicationId )
                .ValueGeneratedNever();

            builder.Property( x => x.Outcome )
                .HasConversion<string>();

            builder.HasOne<RejectionReason>()
                .WithMany()
                .HasForeignKey( x => x.RejectionReasonId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.DecidedByAccountId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}