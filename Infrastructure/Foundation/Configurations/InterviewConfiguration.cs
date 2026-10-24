using Domain.Organization;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class InterviewConfiguration : IEntityTypeConfiguration<Interview>
    {
        public void Configure( EntityTypeBuilder<Interview> builder )
        {
            builder.ToTable( nameof( Interview ) );

            builder.Ignore( x => x.TimeSlot );

            builder.Property<DateTime>( "StartsAt" );

            builder.Property<DateTime>( "EndsAt" );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.Type )
                .HasConversion<string>();

            builder.Property( x => x.Status )
                .HasConversion<string>();

            builder.Ignore( x => x.DomainEvents );

            builder.HasIndex( nameof( Interview.ApplicationId ), "StartsAt" );

            builder.HasOne<JobApplication>()
                .WithMany()
                .HasForeignKey( x => x.ApplicationId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<EmployeeProfile>()
                .WithMany()
                .HasForeignKey( x => x.InterviewerEmployeeId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne( x => x.Feedback )
                .WithOne()
                .HasForeignKey<InterviewFeedback>( x => x.InterviewId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}