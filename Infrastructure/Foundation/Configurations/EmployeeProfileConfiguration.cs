using Domain.Common;
using Domain.Files;
using Domain.Identity;
using Domain.Organization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class EmployeeProfileConfiguration : IEntityTypeConfiguration<EmployeeProfile>
    {
        public void Configure( EntityTypeBuilder<EmployeeProfile> builder )
        {
            builder.ToTable( nameof( EmployeeProfile ) );

            builder.Ignore( x => x.Name );

            builder.Property<string>( "FirstName" )
                .HasMaxLength( PersonName.MaxLength );

            builder.Property<string>( "LastName" )
                .HasMaxLength( PersonName.MaxLength );

            builder.HasKey( x => x.Id );

            builder.Property( x => x.Id )
                .ValueGeneratedNever();

            builder.HasIndex( x => x.AccountId )
                .IsUnique();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.AccountId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<Department>()
                .WithMany()
                .HasForeignKey( x => x.DepartmentId )
                .OnDelete( DeleteBehavior.Restrict );

            builder.HasOne<StoredFile>()
                .WithMany()
                .HasForeignKey( x => x.AvatarFileId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}