using System;
using Infrastructure.Foundation.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Foundation.Migrations
{
    [DbContext( typeof( TlPortalDbContext ) )]
    [Migration( "20261120102351_InitialSchema" )]
    partial class InitialSchema
    {
        protected override void BuildTargetModel( ModelBuilder modelBuilder )
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation( "ProductVersion", "9.0.23" )
                .HasAnnotation( "Relational:MaxIdentifierLength", 63 );

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns( modelBuilder );

            modelBuilder.Entity( "Domain.Communication.ChatMessage", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "ApplicationId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "AuthorAccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Body" )
                        .HasColumnType( "text" );

                    b.Property<DateTime>( "SentAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "Id" );

                    b.HasIndex( "ApplicationId", "AuthorAccountId" );

                    b.HasIndex( "ApplicationId", "SentAt", "Id" );

                    b.ToTable( "ChatMessage", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Communication.ChatParticipant", b =>
                {
                    b.Property<Guid>( "ApplicationId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "AccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "JoinedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime?>( "LastReadAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime?>( "LeftAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "ApplicationId", "AccountId" );

                    b.HasIndex( "AccountId" );

                    b.ToTable( "ChatParticipant", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Communication.ChatThread", b =>
                {
                    b.Property<Guid>( "ApplicationId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "ApplicationId" );

                    b.ToTable( "ChatThread", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Communication.MessageAttachment", b =>
                {
                    b.Property<Guid>( "MessageId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "FileId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "MessageId", "FileId" );

                    b.HasIndex( "FileId" );

                    b.ToTable( "MessageAttachment", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Files.CandidateDocument", b =>
                {
                    b.Property<Guid>( "CandidateId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "FileId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "DocumentLabel" )
                        .HasColumnType( "text" );

                    b.HasKey( "CandidateId", "FileId" );

                    b.HasIndex( "FileId" );

                    b.ToTable( "CandidateDocument", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Files.StoredFile", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "MimeType" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "OriginalName" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<long>( "SizeBytes" )
                        .HasColumnType( "bigint" );

                    b.Property<string>( "StorageKey" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime>( "UploadedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "UploadedByAccountId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "Id" );

                    b.HasIndex( "StorageKey" )
                        .IsUnique();

                    b.HasIndex( "UploadedByAccountId" );

                    b.ToTable( "StoredFile", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Identity.AccountRole", b =>
                {
                    b.Property<Guid>( "AccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "RoleId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "AccountId", "RoleId" );

                    b.HasIndex( "RoleId" );

                    b.ToTable( "AccountRole", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Identity.CandidateInvitation", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime?>( "AcceptedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "AccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "CodeHash" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime>( "ExpiresAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<int>( "FailedAttempts" )
                        .HasColumnType( "integer" );

                    b.Property<Guid>( "IssuedByAccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime?>( "RevokedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "TokenHash" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<uint>( "xmin" )
                        .IsConcurrencyToken()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType( "xid" )
                        .HasColumnName( "xmin" );

                    b.HasKey( "Id" );

                    b.HasIndex( "AccountId" );

                    b.HasIndex( "IssuedByAccountId" );

                    b.HasIndex( "TokenHash" )
                        .IsUnique();

                    b.ToTable( "CandidateInvitation", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Identity.Permission", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Code" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Description" )
                        .HasColumnType( "text" );

                    b.HasKey( "Id" );

                    b.HasIndex( "Code" )
                        .IsUnique();

                    b.ToTable( "Permission", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Identity.RefreshSession", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "AccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime>( "ExpiresAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid?>( "ReplacedById" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime?>( "RevokedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "TokenHash" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<uint>( "xmin" )
                        .IsConcurrencyToken()
                        .ValueGeneratedOnAddOrUpdate()
                        .HasColumnType( "xid" )
                        .HasColumnName( "xmin" );

                    b.HasKey( "Id" );

                    b.HasIndex( "AccountId" );

                    b.HasIndex( "ReplacedById" );

                    b.HasIndex( "TokenHash" )
                        .IsUnique();

                    b.ToTable( "RefreshSession", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Identity.Role", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Code" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Name" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.HasKey( "Id" );

                    b.HasIndex( "Code" )
                        .IsUnique();

                    b.ToTable( "Role", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Identity.RolePermission", b =>
                {
                    b.Property<Guid>( "RoleId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "PermissionId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "RoleId", "PermissionId" );

                    b.HasIndex( "PermissionId" );

                    b.ToTable( "RolePermission", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Identity.User", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime?>( "ActivatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime?>( "DeletedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "Email" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "PasswordHash" )
                        .HasColumnType( "text" );

                    b.Property<string>( "Status" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime?>( "UpdatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "Id" );

                    b.HasIndex( "Email" )
                        .IsUnique();

                    b.ToTable( "User", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Organization.Department", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime?>( "DeletedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid?>( "ManagerEmployeeId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Name" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime?>( "UpdatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "Id" );

                    b.HasIndex( "ManagerEmployeeId" );

                    b.HasIndex( "Name" )
                        .IsUnique();

                    b.ToTable( "Department", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Organization.EmployeeProfile", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "AccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid?>( "AvatarFileId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "DepartmentId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "FirstName" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "LastName" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Phone" )
                        .HasColumnType( "text" );

                    b.HasKey( "Id" );

                    b.HasIndex( "AccountId" )
                        .IsUnique();

                    b.HasIndex( "AvatarFileId" );

                    b.HasIndex( "DepartmentId" );

                    b.ToTable( "EmployeeProfile", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.ApplicationDecision", b =>
                {
                    b.Property<Guid>( "ApplicationId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "DecidedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "DecidedByAccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Outcome" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<Guid?>( "RejectionReasonId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "ApplicationId" );

                    b.HasIndex( "DecidedByAccountId" );

                    b.HasIndex( "RejectionReasonId" );

                    b.ToTable( "ApplicationDecision", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.ApplicationNote", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "ApplicationId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "AuthorAccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Body" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "Id" );

                    b.HasIndex( "ApplicationId" );

                    b.HasIndex( "AuthorAccountId" );

                    b.ToTable( "ApplicationNote", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.ApplicationSource", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Code" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Name" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.HasKey( "Id" );

                    b.HasIndex( "Code" )
                        .IsUnique();

                    b.ToTable( "ApplicationSource", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.ApplicationStageEvent", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "ApplicationId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "ChangedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "ChangedByAccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid?>( "FromStageId" )
                        .HasColumnType( "uuid" );

                    b.Property<int>( "SequenceNumber" )
                        .HasColumnType( "integer" );

                    b.Property<Guid>( "ToStageId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "Id" );

                    b.HasIndex( "ChangedByAccountId" );

                    b.HasIndex( "FromStageId" );

                    b.HasIndex( "ToStageId" );

                    b.HasIndex( "ApplicationId", "SequenceNumber" )
                        .IsUnique();

                    b.ToTable( "ApplicationStageEvent", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.Candidate", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "AccountId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid?>( "AvatarFileId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "FirstName" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "HhProfileUrl" )
                        .HasColumnType( "text" );

                    b.Property<string>( "LastName" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Phone" )
                        .HasColumnType( "text" );

                    b.Property<DateTime?>( "UpdatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "Id" );

                    b.HasIndex( "AccountId" )
                        .IsUnique();

                    b.HasIndex( "AvatarFileId" );

                    b.ToTable( "Candidate", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.Interview", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "ApplicationId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime>( "EndsAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "InterviewerEmployeeId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "StartsAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "Status" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Type" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime?>( "UpdatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.HasKey( "Id" );

                    b.HasIndex( "InterviewerEmployeeId" );

                    b.HasIndex( "ApplicationId", "StartsAt" );

                    b.ToTable( "Interview", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.InterviewFeedback", b =>
                {
                    b.Property<Guid>( "InterviewId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Comment" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "Recommendation" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<int>( "Score" )
                        .HasColumnType( "integer" );

                    b.HasKey( "InterviewId" );

                    b.ToTable( "InterviewFeedback", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.JobApplication", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "CandidateId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "MentorEmployeeId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "RecruiterEmployeeId" )
                        .HasColumnType( "uuid" );

                    b.Property<long>( "Revision" )
                        .IsConcurrencyToken()
                        .HasColumnType( "bigint" );

                    b.Property<Guid>( "SourceId" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime?>( "UpdatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "VacancyId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "Id" );

                    b.HasIndex( "MentorEmployeeId" );

                    b.HasIndex( "RecruiterEmployeeId" );

                    b.HasIndex( "SourceId" );

                    b.HasIndex( "VacancyId" );

                    b.HasIndex( "CandidateId", "VacancyId" )
                        .IsUnique();

                    b.ToTable( "JobApplication", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.PipelineStage", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime?>( "ArchivedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "Name" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<int>( "Position" )
                        .HasColumnType( "integer" );

                    b.Property<Guid>( "VacancyId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "Id" );

                    b.HasIndex( "VacancyId", "Position" )
                        .IsUnique();

                    b.ToTable( "PipelineStage", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.RejectionReason", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Code" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Name" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.HasKey( "Id" );

                    b.HasIndex( "Code" )
                        .IsUnique();

                    b.ToTable( "RejectionReason", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.Vacancy", b =>
                {
                    b.Property<Guid>( "Id" )
                        .HasColumnType( "uuid" );

                    b.Property<DateTime>( "CreatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<DateTime?>( "DeletedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<Guid>( "DepartmentId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Description" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<Guid>( "HiringManagerEmployeeId" )
                        .HasColumnType( "uuid" );

                    b.Property<string>( "Requirements" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<decimal?>( "SalaryMax" )
                        .HasColumnType( "numeric" );

                    b.Property<decimal?>( "SalaryMin" )
                        .HasColumnType( "numeric" );

                    b.Property<string>( "Status" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<string>( "Title" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.Property<DateTime?>( "UpdatedAt" )
                        .HasColumnType( "timestamp with time zone" );

                    b.Property<string>( "WorkMode" )
                        .IsRequired()
                        .HasColumnType( "text" );

                    b.HasKey( "Id" );

                    b.HasIndex( "DepartmentId" );

                    b.HasIndex( "HiringManagerEmployeeId" );

                    b.ToTable( "Vacancy", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Recruitment.VacancyRecruiter", b =>
                {
                    b.Property<Guid>( "VacancyId" )
                        .HasColumnType( "uuid" );

                    b.Property<Guid>( "EmployeeId" )
                        .HasColumnType( "uuid" );

                    b.HasKey( "VacancyId", "EmployeeId" );

                    b.HasIndex( "EmployeeId" );

                    b.ToTable( "VacancyRecruiter", ( string )null );
                } );

            modelBuilder.Entity( "Domain.Communication.ChatMessage", b =>
                {
                    b.HasOne( "Domain.Communication.ChatThread", null )
                        .WithMany()
                        .HasForeignKey( "ApplicationId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Communication.ChatParticipant", null )
                        .WithMany()
                        .HasForeignKey( "ApplicationId", "AuthorAccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Communication.ChatParticipant", b =>
                {
                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "AccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Communication.ChatThread", null )
                        .WithMany( "Participants" )
                        .HasForeignKey( "ApplicationId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Communication.ChatThread", b =>
                {
                    b.HasOne( "Domain.Recruitment.JobApplication", null )
                        .WithMany()
                        .HasForeignKey( "ApplicationId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Communication.MessageAttachment", b =>
                {
                    b.HasOne( "Domain.Files.StoredFile", null )
                        .WithMany()
                        .HasForeignKey( "FileId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Communication.ChatMessage", null )
                        .WithMany( "Attachments" )
                        .HasForeignKey( "MessageId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Files.CandidateDocument", b =>
                {
                    b.HasOne( "Domain.Recruitment.Candidate", null )
                        .WithMany()
                        .HasForeignKey( "CandidateId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Files.StoredFile", null )
                        .WithMany()
                        .HasForeignKey( "FileId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Files.StoredFile", b =>
                {
                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "UploadedByAccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Identity.AccountRole", b =>
                {
                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany( "Roles" )
                        .HasForeignKey( "AccountId" )
                        .OnDelete( DeleteBehavior.Cascade )
                        .IsRequired();

                    b.HasOne( "Domain.Identity.Role", null )
                        .WithMany()
                        .HasForeignKey( "RoleId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Identity.CandidateInvitation", b =>
                {
                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "AccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "IssuedByAccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Identity.RefreshSession", b =>
                {
                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "AccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Identity.RefreshSession", null )
                        .WithMany()
                        .HasForeignKey( "ReplacedById" )
                        .OnDelete( DeleteBehavior.Restrict );
                } );

            modelBuilder.Entity( "Domain.Identity.RolePermission", b =>
                {
                    b.HasOne( "Domain.Identity.Permission", null )
                        .WithMany()
                        .HasForeignKey( "PermissionId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Identity.Role", null )
                        .WithMany( "Permissions" )
                        .HasForeignKey( "RoleId" )
                        .OnDelete( DeleteBehavior.Cascade )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Organization.Department", b =>
                {
                    b.HasOne( "Domain.Organization.EmployeeProfile", null )
                        .WithMany()
                        .HasForeignKey( "ManagerEmployeeId" )
                        .OnDelete( DeleteBehavior.Restrict );
                } );

            modelBuilder.Entity( "Domain.Organization.EmployeeProfile", b =>
                {
                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "AccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Files.StoredFile", null )
                        .WithMany()
                        .HasForeignKey( "AvatarFileId" )
                        .OnDelete( DeleteBehavior.Restrict );

                    b.HasOne( "Domain.Organization.Department", null )
                        .WithMany()
                        .HasForeignKey( "DepartmentId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.ApplicationDecision", b =>
                {
                    b.HasOne( "Domain.Recruitment.JobApplication", null )
                        .WithOne( "Decision" )
                        .HasForeignKey( "Domain.Recruitment.ApplicationDecision", "ApplicationId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "DecidedByAccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Recruitment.RejectionReason", null )
                        .WithMany()
                        .HasForeignKey( "RejectionReasonId" )
                        .OnDelete( DeleteBehavior.Restrict );
                } );

            modelBuilder.Entity( "Domain.Recruitment.ApplicationNote", b =>
                {
                    b.HasOne( "Domain.Recruitment.JobApplication", null )
                        .WithMany()
                        .HasForeignKey( "ApplicationId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "AuthorAccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.ApplicationStageEvent", b =>
                {
                    b.HasOne( "Domain.Recruitment.JobApplication", null )
                        .WithMany( "StageHistory" )
                        .HasForeignKey( "ApplicationId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "ChangedByAccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Recruitment.PipelineStage", null )
                        .WithMany()
                        .HasForeignKey( "FromStageId" )
                        .OnDelete( DeleteBehavior.Restrict );

                    b.HasOne( "Domain.Recruitment.PipelineStage", null )
                        .WithMany()
                        .HasForeignKey( "ToStageId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.Candidate", b =>
                {
                    b.HasOne( "Domain.Identity.User", null )
                        .WithMany()
                        .HasForeignKey( "AccountId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Files.StoredFile", null )
                        .WithMany()
                        .HasForeignKey( "AvatarFileId" )
                        .OnDelete( DeleteBehavior.Restrict );
                } );

            modelBuilder.Entity( "Domain.Recruitment.Interview", b =>
                {
                    b.HasOne( "Domain.Recruitment.JobApplication", null )
                        .WithMany()
                        .HasForeignKey( "ApplicationId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Organization.EmployeeProfile", null )
                        .WithMany()
                        .HasForeignKey( "InterviewerEmployeeId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.InterviewFeedback", b =>
                {
                    b.HasOne( "Domain.Recruitment.Interview", null )
                        .WithOne( "Feedback" )
                        .HasForeignKey( "Domain.Recruitment.InterviewFeedback", "InterviewId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.JobApplication", b =>
                {
                    b.HasOne( "Domain.Recruitment.Candidate", null )
                        .WithMany()
                        .HasForeignKey( "CandidateId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Organization.EmployeeProfile", null )
                        .WithMany()
                        .HasForeignKey( "MentorEmployeeId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Organization.EmployeeProfile", null )
                        .WithMany()
                        .HasForeignKey( "RecruiterEmployeeId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Recruitment.ApplicationSource", null )
                        .WithMany()
                        .HasForeignKey( "SourceId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Recruitment.Vacancy", null )
                        .WithMany()
                        .HasForeignKey( "VacancyId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.PipelineStage", b =>
                {
                    b.HasOne( "Domain.Recruitment.Vacancy", null )
                        .WithMany( "Stages" )
                        .HasForeignKey( "VacancyId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.Vacancy", b =>
                {
                    b.HasOne( "Domain.Organization.Department", null )
                        .WithMany()
                        .HasForeignKey( "DepartmentId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Organization.EmployeeProfile", null )
                        .WithMany()
                        .HasForeignKey( "HiringManagerEmployeeId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Recruitment.VacancyRecruiter", b =>
                {
                    b.HasOne( "Domain.Organization.EmployeeProfile", null )
                        .WithMany()
                        .HasForeignKey( "EmployeeId" )
                        .OnDelete( DeleteBehavior.Restrict )
                        .IsRequired();

                    b.HasOne( "Domain.Recruitment.Vacancy", null )
                        .WithMany( "Recruiters" )
                        .HasForeignKey( "VacancyId" )
                        .OnDelete( DeleteBehavior.Cascade )
                        .IsRequired();
                } );

            modelBuilder.Entity( "Domain.Communication.ChatMessage", b =>
                {
                    b.Navigation( "Attachments" );
                } );

            modelBuilder.Entity( "Domain.Communication.ChatThread", b =>
                {
                    b.Navigation( "Participants" );
                } );

            modelBuilder.Entity( "Domain.Identity.Role", b =>
                {
                    b.Navigation( "Permissions" );
                } );

            modelBuilder.Entity( "Domain.Identity.User", b =>
                {
                    b.Navigation( "Roles" );
                } );

            modelBuilder.Entity( "Domain.Recruitment.Interview", b =>
                {
                    b.Navigation( "Feedback" );
                } );

            modelBuilder.Entity( "Domain.Recruitment.JobApplication", b =>
                {
                    b.Navigation( "Decision" );

                    b.Navigation( "StageHistory" );
                } );

            modelBuilder.Entity( "Domain.Recruitment.Vacancy", b =>
                {
                    b.Navigation( "Recruiters" );

                    b.Navigation( "Stages" );
                } );
#pragma warning restore 612, 618
        }
    }
}