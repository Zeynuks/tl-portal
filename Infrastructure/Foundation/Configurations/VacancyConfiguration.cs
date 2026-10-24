using Domain.Organization;
using Domain.Recruitment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class VacancyConfiguration : IEntityTypeConfiguration<Vacancy>
    {
        public void Configure( EntityTypeBuilder<Vacancy> builder )
        {
            builder.ToTable( nameof( Vacancy ) );

            builder.Ignore( x => x.Salary );

            builder.Property<decimal?>( "SalaryMin" );

            builder.Property<decimal?>( "SalaryMax" );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Property( x => x.WorkMode )
                .HasConversion<string>();

            builder.Property( x => x.Status )
                .HasConversion<string>();

            builder.Ignore( x => x.DomainEvents );

            builder.HasMany( x => x.Recruiters )
                .WithOne()
                .HasForeignKey( x => x.VacancyId )
                .OnDelete( DeleteBehavior.Cascade );

            builder.HasMany( x => x.Stages )
                .WithOne()
                .HasForeignKey( x => x.VacancyId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<Department>()
                .WithMany()
                .HasForeignKey( x => x.DepartmentId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<EmployeeProfile>()
                .WithMany()
                .HasForeignKey( x => x.HiringManagerEmployeeId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}