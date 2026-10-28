using Domain.Organization;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
    {
        public void Configure( EntityTypeBuilder<JobApplication> builder )
        {
            builder.ToTable( nameof( JobApplication ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.Revision )
                .IsConcurrencyToken();

            builder.Ignore( x => x.DomainEvents );

            builder.HasIndex( x => new
                {
                    x.CandidateId,
                    x.VacancyId
                } )
                .IsUnique();

            builder.HasOne<Candidate>()
                .WithMany()
                .HasForeignKey( x => x.CandidateId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<Vacancy>()
                .WithMany()
                .HasForeignKey( x => x.VacancyId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<ApplicationSource>()
                .WithMany()
                .HasForeignKey( x => x.SourceId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<EmployeeProfile>()
                .WithMany()
                .HasForeignKey( x => x.RecruiterEmployeeId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<EmployeeProfile>()
                .WithMany()
                .HasForeignKey( x => x.MentorEmployeeId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasMany( x => x.StageHistory )
                .WithOne()
                .HasForeignKey( x => x.ApplicationId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne( x => x.Decision )
                .WithOne()
                .HasForeignKey<ApplicationDecision>( x => x.ApplicationId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}