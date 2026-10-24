using Domain.Communication;
using Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Foundation.Configurations
{
    internal sealed class ChatParticipantConfiguration : IEntityTypeConfiguration<ChatParticipant>
    {
        public void Configure( EntityTypeBuilder<ChatParticipant> builder )
        {
            builder.ToTable( nameof( ChatParticipant ) );

            builder.HasKey( x => new
            {
                x.ApplicationId,
                x.AccountId
            } );

            builder.Property( x => x.ApplicationId )
                .ValueGeneratedNever();

            builder.Property( x => x.AccountId )
                .ValueGeneratedNever();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey( x => x.AccountId )
                .OnDelete( DeleteBehavior.Restrict );
        }
    }
}