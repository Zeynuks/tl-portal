using Domain.Organization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure( EntityTypeBuilder<Department> builder )
        {
            builder.ToTable( nameof( Department ) );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.Ignore( x => x.DomainEvents );

            builder.Property( x => x.DeletedAt )
                .IsConcurrencyToken();

            builder.HasIndex( x => x.Name )
                .IsUnique();

            builder.HasOne<EmployeeProfile>()
                .WithMany()
                .HasForeignKey( x => x.ManagerEmployeeId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}