using Infrastructure.Outbox;
using System.Linq.Expressions;
using Domain.Common;
using Domain.Communication;
using Domain.Files;
using Domain.Identity;
using Domain.Organization;
using Domain.Recruitment;
using Infrastructure.Foundation.Database.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Infrastructure.Foundation.Database
{
    public sealed class TlPortalDbContext( DbContextOptions<TlPortalDbContext> options ) : DbContext( options )
    {
        public DbSet<User> Accounts => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<AccountRole> AccountRoles => Set<AccountRole>();
        public DbSet<Permission> Permissions => Set<Permission>();
        public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
        public DbSet<CandidateInvitation> CandidateInvitations => Set<CandidateInvitation>();
        public DbSet<RefreshSession> RefreshSessions => Set<RefreshSession>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<EmployeeProfile> EmployeeProfiles => Set<EmployeeProfile>();
        public DbSet<Candidate> Candidates => Set<Candidate>();
        public DbSet<Vacancy> Vacancies => Set<Vacancy>();
        public DbSet<VacancyRecruiter> VacancyRecruiters => Set<VacancyRecruiter>();
        public DbSet<ApplicationSource> ApplicationSources => Set<ApplicationSource>();
        public DbSet<JobApplication> JobApplications => Set<JobApplication>();
        public DbSet<PipelineStage> PipelineStages => Set<PipelineStage>();
        public DbSet<ApplicationStageEvent> ApplicationStageEvents => Set<ApplicationStageEvent>();
        public DbSet<ApplicationDecision> ApplicationDecisions => Set<ApplicationDecision>();
        public DbSet<RejectionReason> RejectionReasons => Set<RejectionReason>();
        public DbSet<ApplicationNote> ApplicationNotes => Set<ApplicationNote>();
        public DbSet<ChatThread> ChatThreads => Set<ChatThread>();
        public DbSet<ChatParticipant> ChatParticipants => Set<ChatParticipant>();
        public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
        public DbSet<MessageAttachment> MessageAttachments => Set<MessageAttachment>();
        public DbSet<StoredFile> StoredFiles => Set<StoredFile>();
        public DbSet<CandidateDocument> CandidateDocuments => Set<CandidateDocument>();

        internal DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

        internal DbSet<InboxReceipt> InboxReceipts => Set<InboxReceipt>();

        protected override void OnConfiguring( DbContextOptionsBuilder optionsBuilder )
        {
            optionsBuilder.UseSeeding( ( context, _ ) =>
                {
                    TlPortalDbContext db = ( TlPortalDbContext )context;
                    IdentitySeeder.Seed( db );
                    RecruitmentSeeder.Seed( db );
                } )
                .UseAsyncSeeding( async ( context, _, cancellationToken ) =>
                {
                    TlPortalDbContext db = ( TlPortalDbContext )context;
                    await IdentitySeeder.SeedAsync( db, cancellationToken );
                    await RecruitmentSeeder.SeedAsync( db, cancellationToken );
                } );
        }

        protected override void OnModelCreating( ModelBuilder modelBuilder )
        {
            modelBuilder.Entity<OutboxMessage>().HasIndex( message => message.AvailableAt )
                .HasFilter( "\"FailedAt\" IS NULL AND \"PublishedAt\" IS NULL" );
            modelBuilder.Entity<OutboxMessage>().HasIndex( message => message.MessageId ).IsUnique();
            modelBuilder.Entity<OutboxMessage>().HasIndex( message => message.PublishedAt );
            modelBuilder.Entity<InboxReceipt>().HasKey( receipt => new
            {
                receipt.Consumer,
                receipt.MessageId
            } );
            modelBuilder.Entity<InboxReceipt>().HasIndex( receipt => receipt.CompletedAt );
            modelBuilder.ApplyConfigurationsFromAssembly( typeof( TlPortalDbContext ).Assembly );

            foreach ( IMutableEntityType entity in modelBuilder.Model.GetEntityTypes() )
            {
                if ( !typeof( ISoftDeletable ).IsAssignableFrom( entity.ClrType ) )
                {
                    continue;
                }

                ParameterExpression parameter = Expression.Parameter( entity.ClrType, "entity" );

                BinaryExpression notDeleted = Expression.Equal(
                    Expression.Property( parameter, nameof( ISoftDeletable.DeletedAt ) ),
                    Expression.Constant( null, typeof( DateTime? ) )
                );

                entity.SetQueryFilter( Expression.Lambda( notDeleted, parameter ) );
            }
        }
    }
}