using Domain.Organization;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class VacancyRecruiterConfiguration : IEntityTypeConfiguration<VacancyRecruiter>
    {
        public void Configure( EntityTypeBuilder<VacancyRecruiter> builder )
        {
            builder.ToTable( nameof( VacancyRecruiter ) );

            builder.HasKey( x => new
            {
                x.VacancyId,
                x.EmployeeId
            } );

            builder.Property( x => x.VacancyId )
                .ValueGeneratedNever();

            builder.Property( x => x.EmployeeId )
                .ValueGeneratedNever();

            builder.HasOne<EmployeeProfile>()
                .WithMany()
                .HasForeignKey( x => x.EmployeeId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}