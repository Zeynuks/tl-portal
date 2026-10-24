using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Foundation.Migrations
{
    public partial class InitialSchema : Migration
    {
        protected override void Up( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.CreateTable(
                name: "ApplicationSource",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    Code = table.Column<string>( type: "text", nullable: false ),
                    Name = table.Column<string>( type: "text", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_ApplicationSource", x => x.Id );
                } );

            migrationBuilder.CreateTable(
                name: "Permission",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    Code = table.Column<string>( type: "text", nullable: false ),
                    Description = table.Column<string>( type: "text", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_Permission", x => x.Id );
                } );

            migrationBuilder.CreateTable(
                name: "RejectionReason",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    Code = table.Column<string>( type: "text", nullable: false ),
                    Name = table.Column<string>( type: "text", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_RejectionReason", x => x.Id );
                } );

            migrationBuilder.CreateTable(
                name: "Role",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    Code = table.Column<string>( type: "text", nullable: false ),
                    Name = table.Column<string>( type: "text", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_Role", x => x.Id );
                } );

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    Email = table.Column<string>( type: "text", nullable: false ),
                    PasswordHash = table.Column<string>( type: "text", nullable: true ),
                    Status = table.Column<string>( type: "text", nullable: false ),
                    ActivatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    DeletedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    UpdatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_User", x => x.Id );
                } );

            migrationBuilder.CreateTable(
                name: "RolePermission",
                columns: table => new
                {
                    RoleId = table.Column<Guid>( type: "uuid", nullable: false ),
                    PermissionId = table.Column<Guid>( type: "uuid", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_RolePermission", x => new { x.RoleId, x.PermissionId } );
                    table.ForeignKey(
                        name: "FK_RolePermission_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_RolePermission_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade );
                } );

            migrationBuilder.CreateTable(
                name: "AccountRole",
                columns: table => new
                {
                    AccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    RoleId = table.Column<Guid>( type: "uuid", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_AccountRole", x => new { x.AccountId, x.RoleId } );
                    table.ForeignKey(
                        name: "FK_AccountRole_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_AccountRole_User_AccountId",
                        column: x => x.AccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade );
                } );

            migrationBuilder.CreateTable(
                name: "CandidateInvitation",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    AccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    IssuedByAccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    TokenHash = table.Column<string>( type: "text", nullable: false ),
                    CodeHash = table.Column<string>( type: "text", nullable: false ),
                    ExpiresAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    AcceptedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    RevokedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    FailedAttempts = table.Column<int>( type: "integer", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    xmin = table.Column<uint>( type: "xid", rowVersion: true, nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_CandidateInvitation", x => x.Id );
                    table.ForeignKey(
                        name: "FK_CandidateInvitation_User_AccountId",
                        column: x => x.AccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_CandidateInvitation_User_IssuedByAccountId",
                        column: x => x.IssuedByAccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "RefreshSession",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    AccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    TokenHash = table.Column<string>( type: "text", nullable: false ),
                    ExpiresAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    RevokedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    ReplacedById = table.Column<Guid>( type: "uuid", nullable: true ),
                    xmin = table.Column<uint>( type: "xid", rowVersion: true, nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_RefreshSession", x => x.Id );
                    table.ForeignKey(
                        name: "FK_RefreshSession_RefreshSession_ReplacedById",
                        column: x => x.ReplacedById,
                        principalTable: "RefreshSession",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_RefreshSession_User_AccountId",
                        column: x => x.AccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "StoredFile",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    StorageKey = table.Column<string>( type: "text", nullable: false ),
                    OriginalName = table.Column<string>( type: "text", nullable: false ),
                    MimeType = table.Column<string>( type: "text", nullable: false ),
                    SizeBytes = table.Column<long>( type: "bigint", nullable: false ),
                    UploadedByAccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    UploadedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_StoredFile", x => x.Id );
                    table.ForeignKey(
                        name: "FK_StoredFile_User_UploadedByAccountId",
                        column: x => x.UploadedByAccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "Candidate",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    AccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    FirstName = table.Column<string>( type: "text", nullable: false ),
                    LastName = table.Column<string>( type: "text", nullable: false ),
                    Phone = table.Column<string>( type: "text", nullable: true ),
                    HhProfileUrl = table.Column<string>( type: "text", nullable: true ),
                    AvatarFileId = table.Column<Guid>( type: "uuid", nullable: true ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    UpdatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_Candidate", x => x.Id );
                    table.ForeignKey(
                        name: "FK_Candidate_StoredFile_AvatarFileId",
                        column: x => x.AvatarFileId,
                        principalTable: "StoredFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_Candidate_User_AccountId",
                        column: x => x.AccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "CandidateDocument",
                columns: table => new
                {
                    CandidateId = table.Column<Guid>( type: "uuid", nullable: false ),
                    FileId = table.Column<Guid>( type: "uuid", nullable: false ),
                    DocumentLabel = table.Column<string>( type: "text", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_CandidateDocument", x => new { x.CandidateId, x.FileId } );
                    table.ForeignKey(
                        name: "FK_CandidateDocument_Candidate_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_CandidateDocument_StoredFile_FileId",
                        column: x => x.FileId,
                        principalTable: "StoredFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "ApplicationDecision",
                columns: table => new
                {
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Outcome = table.Column<string>( type: "text", nullable: false ),
                    RejectionReasonId = table.Column<Guid>( type: "uuid", nullable: true ),
                    DecidedByAccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    DecidedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_ApplicationDecision", x => x.ApplicationId );
                    table.ForeignKey(
                        name: "FK_ApplicationDecision_RejectionReason_RejectionReasonId",
                        column: x => x.RejectionReasonId,
                        principalTable: "RejectionReason",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_ApplicationDecision_User_DecidedByAccountId",
                        column: x => x.DecidedByAccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "ApplicationNote",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    AuthorAccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Body = table.Column<string>( type: "text", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_ApplicationNote", x => x.Id );
                    table.ForeignKey(
                        name: "FK_ApplicationNote_User_AuthorAccountId",
                        column: x => x.AuthorAccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "ApplicationStageEvent",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    FromStageId = table.Column<Guid>( type: "uuid", nullable: true ),
                    ToStageId = table.Column<Guid>( type: "uuid", nullable: false ),
                    SequenceNumber = table.Column<int>( type: "integer", nullable: false ),
                    ChangedByAccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    ChangedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_ApplicationStageEvent", x => x.Id );
                    table.ForeignKey(
                        name: "FK_ApplicationStageEvent_User_ChangedByAccountId",
                        column: x => x.ChangedByAccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "ChatMessage",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    AuthorAccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Body = table.Column<string>( type: "text", nullable: true ),
                    SentAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_ChatMessage", x => x.Id );
                } );

            migrationBuilder.CreateTable(
                name: "MessageAttachment",
                columns: table => new
                {
                    MessageId = table.Column<Guid>( type: "uuid", nullable: false ),
                    FileId = table.Column<Guid>( type: "uuid", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_MessageAttachment", x => new { x.MessageId, x.FileId } );
                    table.ForeignKey(
                        name: "FK_MessageAttachment_ChatMessage_MessageId",
                        column: x => x.MessageId,
                        principalTable: "ChatMessage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_MessageAttachment_StoredFile_FileId",
                        column: x => x.FileId,
                        principalTable: "StoredFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "ChatParticipant",
                columns: table => new
                {
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    AccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    JoinedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    LeftAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    LastReadAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_ChatParticipant", x => new { x.ApplicationId, x.AccountId } );
                    table.ForeignKey(
                        name: "FK_ChatParticipant_User_AccountId",
                        column: x => x.AccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "ChatThread",
                columns: table => new
                {
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_ChatThread", x => x.ApplicationId );
                } );

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    Name = table.Column<string>( type: "text", nullable: false ),
                    ManagerEmployeeId = table.Column<Guid>( type: "uuid", nullable: true ),
                    DeletedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    UpdatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_Department", x => x.Id );
                } );

            migrationBuilder.CreateTable(
                name: "EmployeeProfile",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    AccountId = table.Column<Guid>( type: "uuid", nullable: false ),
                    DepartmentId = table.Column<Guid>( type: "uuid", nullable: false ),
                    FirstName = table.Column<string>( type: "text", nullable: false ),
                    LastName = table.Column<string>( type: "text", nullable: false ),
                    Phone = table.Column<string>( type: "text", nullable: true ),
                    AvatarFileId = table.Column<Guid>( type: "uuid", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_EmployeeProfile", x => x.Id );
                    table.ForeignKey(
                        name: "FK_EmployeeProfile_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_EmployeeProfile_StoredFile_AvatarFileId",
                        column: x => x.AvatarFileId,
                        principalTable: "StoredFile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_EmployeeProfile_User_AccountId",
                        column: x => x.AccountId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "Vacancy",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    DepartmentId = table.Column<Guid>( type: "uuid", nullable: false ),
                    HiringManagerEmployeeId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Title = table.Column<string>( type: "text", nullable: false ),
                    Description = table.Column<string>( type: "text", nullable: false ),
                    Requirements = table.Column<string>( type: "text", nullable: false ),
                    SalaryMin = table.Column<decimal>( type: "numeric", nullable: true ),
                    SalaryMax = table.Column<decimal>( type: "numeric", nullable: true ),
                    WorkMode = table.Column<string>( type: "text", nullable: false ),
                    Status = table.Column<string>( type: "text", nullable: false ),
                    DeletedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    UpdatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_Vacancy", x => x.Id );
                    table.ForeignKey(
                        name: "FK_Vacancy_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Department",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_Vacancy_EmployeeProfile_HiringManagerEmployeeId",
                        column: x => x.HiringManagerEmployeeId,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "JobApplication",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    CandidateId = table.Column<Guid>( type: "uuid", nullable: false ),
                    VacancyId = table.Column<Guid>( type: "uuid", nullable: false ),
                    SourceId = table.Column<Guid>( type: "uuid", nullable: false ),
                    RecruiterEmployeeId = table.Column<Guid>( type: "uuid", nullable: false ),
                    MentorEmployeeId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Revision = table.Column<long>( type: "bigint", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    UpdatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_JobApplication", x => x.Id );
                    table.ForeignKey(
                        name: "FK_JobApplication_ApplicationSource_SourceId",
                        column: x => x.SourceId,
                        principalTable: "ApplicationSource",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_JobApplication_Candidate_CandidateId",
                        column: x => x.CandidateId,
                        principalTable: "Candidate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_JobApplication_EmployeeProfile_MentorEmployeeId",
                        column: x => x.MentorEmployeeId,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_JobApplication_EmployeeProfile_RecruiterEmployeeId",
                        column: x => x.RecruiterEmployeeId,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_JobApplication_Vacancy_VacancyId",
                        column: x => x.VacancyId,
                        principalTable: "Vacancy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "PipelineStage",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    VacancyId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Name = table.Column<string>( type: "text", nullable: false ),
                    Position = table.Column<int>( type: "integer", nullable: false ),
                    ArchivedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_PipelineStage", x => x.Id );
                    table.ForeignKey(
                        name: "FK_PipelineStage_Vacancy_VacancyId",
                        column: x => x.VacancyId,
                        principalTable: "Vacancy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "VacancyRecruiter",
                columns: table => new
                {
                    VacancyId = table.Column<Guid>( type: "uuid", nullable: false ),
                    EmployeeId = table.Column<Guid>( type: "uuid", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_VacancyRecruiter", x => new { x.VacancyId, x.EmployeeId } );
                    table.ForeignKey(
                        name: "FK_VacancyRecruiter_EmployeeProfile_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_VacancyRecruiter_Vacancy_VacancyId",
                        column: x => x.VacancyId,
                        principalTable: "Vacancy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade );
                } );

            migrationBuilder.CreateTable(
                name: "Interview",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    InterviewerEmployeeId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Type = table.Column<string>( type: "text", nullable: false ),
                    StartsAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    EndsAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    Status = table.Column<string>( type: "text", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    UpdatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: true )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_Interview", x => x.Id );
                    table.ForeignKey(
                        name: "FK_Interview_EmployeeProfile_InterviewerEmployeeId",
                        column: x => x.InterviewerEmployeeId,
                        principalTable: "EmployeeProfile",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                    table.ForeignKey(
                        name: "FK_Interview_JobApplication_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "JobApplication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateTable(
                name: "InterviewFeedback",
                columns: table => new
                {
                    InterviewId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Score = table.Column<int>( type: "integer", nullable: false ),
                    Recommendation = table.Column<string>( type: "text", nullable: false ),
                    Comment = table.Column<string>( type: "text", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_InterviewFeedback", x => x.InterviewId );
                    table.ForeignKey(
                        name: "FK_InterviewFeedback_Interview_InterviewId",
                        column: x => x.InterviewId,
                        principalTable: "Interview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict );
                } );

            migrationBuilder.CreateIndex(
                name: "IX_AccountRole_RoleId",
                table: "AccountRole",
                column: "RoleId" );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationDecision_DecidedByAccountId",
                table: "ApplicationDecision",
                column: "DecidedByAccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationDecision_RejectionReasonId",
                table: "ApplicationDecision",
                column: "RejectionReasonId" );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationNote_ApplicationId",
                table: "ApplicationNote",
                column: "ApplicationId" );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationNote_AuthorAccountId",
                table: "ApplicationNote",
                column: "AuthorAccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationSource_Code",
                table: "ApplicationSource",
                column: "Code",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageEvent_ApplicationId_SequenceNumber",
                table: "ApplicationStageEvent",
                columns: new[] { "ApplicationId", "SequenceNumber" },
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageEvent_ChangedByAccountId",
                table: "ApplicationStageEvent",
                column: "ChangedByAccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageEvent_FromStageId",
                table: "ApplicationStageEvent",
                column: "FromStageId" );

            migrationBuilder.CreateIndex(
                name: "IX_ApplicationStageEvent_ToStageId",
                table: "ApplicationStageEvent",
                column: "ToStageId" );

            migrationBuilder.CreateIndex(
                name: "IX_Candidate_AccountId",
                table: "Candidate",
                column: "AccountId",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_Candidate_AvatarFileId",
                table: "Candidate",
                column: "AvatarFileId" );

            migrationBuilder.CreateIndex(
                name: "IX_CandidateDocument_FileId",
                table: "CandidateDocument",
                column: "FileId" );

            migrationBuilder.CreateIndex(
                name: "IX_CandidateInvitation_AccountId",
                table: "CandidateInvitation",
                column: "AccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_CandidateInvitation_IssuedByAccountId",
                table: "CandidateInvitation",
                column: "IssuedByAccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_CandidateInvitation_TokenHash",
                table: "CandidateInvitation",
                column: "TokenHash",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessage_ApplicationId_AuthorAccountId",
                table: "ChatMessage",
                columns: new[] { "ApplicationId", "AuthorAccountId" } );

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessage_ApplicationId_SentAt_Id",
                table: "ChatMessage",
                columns: new[] { "ApplicationId", "SentAt", "Id" } );

            migrationBuilder.CreateIndex(
                name: "IX_ChatParticipant_AccountId",
                table: "ChatParticipant",
                column: "AccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_Department_ManagerEmployeeId",
                table: "Department",
                column: "ManagerEmployeeId" );

            migrationBuilder.CreateIndex(
                name: "IX_Department_Name",
                table: "Department",
                column: "Name",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeProfile_AccountId",
                table: "EmployeeProfile",
                column: "AccountId",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeProfile_AvatarFileId",
                table: "EmployeeProfile",
                column: "AvatarFileId" );

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeProfile_DepartmentId",
                table: "EmployeeProfile",
                column: "DepartmentId" );

            migrationBuilder.CreateIndex(
                name: "IX_Interview_ApplicationId_StartsAt",
                table: "Interview",
                columns: new[] { "ApplicationId", "StartsAt" } );

            migrationBuilder.CreateIndex(
                name: "IX_Interview_InterviewerEmployeeId",
                table: "Interview",
                column: "InterviewerEmployeeId" );

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_CandidateId_VacancyId",
                table: "JobApplication",
                columns: new[] { "CandidateId", "VacancyId" },
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_MentorEmployeeId",
                table: "JobApplication",
                column: "MentorEmployeeId" );

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_RecruiterEmployeeId",
                table: "JobApplication",
                column: "RecruiterEmployeeId" );

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_SourceId",
                table: "JobApplication",
                column: "SourceId" );

            migrationBuilder.CreateIndex(
                name: "IX_JobApplication_VacancyId",
                table: "JobApplication",
                column: "VacancyId" );

            migrationBuilder.CreateIndex(
                name: "IX_MessageAttachment_FileId",
                table: "MessageAttachment",
                column: "FileId" );

            migrationBuilder.CreateIndex(
                name: "IX_Permission_Code",
                table: "Permission",
                column: "Code",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_PipelineStage_VacancyId_Position",
                table: "PipelineStage",
                columns: new[] { "VacancyId", "Position" },
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_RefreshSession_AccountId",
                table: "RefreshSession",
                column: "AccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_RefreshSession_ReplacedById",
                table: "RefreshSession",
                column: "ReplacedById" );

            migrationBuilder.CreateIndex(
                name: "IX_RefreshSession_TokenHash",
                table: "RefreshSession",
                column: "TokenHash",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_RejectionReason_Code",
                table: "RejectionReason",
                column: "Code",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_Role_Code",
                table: "Role",
                column: "Code",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_RolePermission_PermissionId",
                table: "RolePermission",
                column: "PermissionId" );

            migrationBuilder.CreateIndex(
                name: "IX_StoredFile_StorageKey",
                table: "StoredFile",
                column: "StorageKey",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_StoredFile_UploadedByAccountId",
                table: "StoredFile",
                column: "UploadedByAccountId" );

            migrationBuilder.CreateIndex(
                name: "IX_User_Email",
                table: "User",
                column: "Email",
                unique: true );

            migrationBuilder.CreateIndex(
                name: "IX_Vacancy_DepartmentId",
                table: "Vacancy",
                column: "DepartmentId" );

            migrationBuilder.CreateIndex(
                name: "IX_Vacancy_HiringManagerEmployeeId",
                table: "Vacancy",
                column: "HiringManagerEmployeeId" );

            migrationBuilder.CreateIndex(
                name: "IX_VacancyRecruiter_EmployeeId",
                table: "VacancyRecruiter",
                column: "EmployeeId" );

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationDecision_JobApplication_ApplicationId",
                table: "ApplicationDecision",
                column: "ApplicationId",
                principalTable: "JobApplication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationNote_JobApplication_ApplicationId",
                table: "ApplicationNote",
                column: "ApplicationId",
                principalTable: "JobApplication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationStageEvent_JobApplication_ApplicationId",
                table: "ApplicationStageEvent",
                column: "ApplicationId",
                principalTable: "JobApplication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationStageEvent_PipelineStage_FromStageId",
                table: "ApplicationStageEvent",
                column: "FromStageId",
                principalTable: "PipelineStage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ApplicationStageEvent_PipelineStage_ToStageId",
                table: "ApplicationStageEvent",
                column: "ToStageId",
                principalTable: "PipelineStage",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessage_ChatParticipant_ApplicationId_AuthorAccountId",
                table: "ChatMessage",
                columns: new[] { "ApplicationId", "AuthorAccountId" },
                principalTable: "ChatParticipant",
                principalColumns: new[] { "ApplicationId", "AccountId" },
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ChatMessage_ChatThread_ApplicationId",
                table: "ChatMessage",
                column: "ApplicationId",
                principalTable: "ChatThread",
                principalColumn: "ApplicationId",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ChatParticipant_ChatThread_ApplicationId",
                table: "ChatParticipant",
                column: "ApplicationId",
                principalTable: "ChatThread",
                principalColumn: "ApplicationId",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_ChatThread_JobApplication_ApplicationId",
                table: "ChatThread",
                column: "ApplicationId",
                principalTable: "JobApplication",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict );

            migrationBuilder.AddForeignKey(
                name: "FK_Department_EmployeeProfile_ManagerEmployeeId",
                table: "Department",
                column: "ManagerEmployeeId",
                principalTable: "EmployeeProfile",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict );
        }

        protected override void Down( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeProfile_User_AccountId",
                table: "EmployeeProfile" );

            migrationBuilder.DropForeignKey(
                name: "FK_StoredFile_User_UploadedByAccountId",
                table: "StoredFile" );

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeProfile_StoredFile_AvatarFileId",
                table: "EmployeeProfile" );

            migrationBuilder.DropForeignKey(
                name: "FK_Department_EmployeeProfile_ManagerEmployeeId",
                table: "Department" );

            migrationBuilder.DropTable(
                name: "AccountRole" );

            migrationBuilder.DropTable(
                name: "ApplicationDecision" );

            migrationBuilder.DropTable(
                name: "ApplicationNote" );

            migrationBuilder.DropTable(
                name: "ApplicationStageEvent" );

            migrationBuilder.DropTable(
                name: "CandidateDocument" );

            migrationBuilder.DropTable(
                name: "CandidateInvitation" );

            migrationBuilder.DropTable(
                name: "InterviewFeedback" );

            migrationBuilder.DropTable(
                name: "MessageAttachment" );

            migrationBuilder.DropTable(
                name: "RefreshSession" );

            migrationBuilder.DropTable(
                name: "RolePermission" );

            migrationBuilder.DropTable(
                name: "VacancyRecruiter" );

            migrationBuilder.DropTable(
                name: "RejectionReason" );

            migrationBuilder.DropTable(
                name: "PipelineStage" );

            migrationBuilder.DropTable(
                name: "Interview" );

            migrationBuilder.DropTable(
                name: "ChatMessage" );

            migrationBuilder.DropTable(
                name: "Permission" );

            migrationBuilder.DropTable(
                name: "Role" );

            migrationBuilder.DropTable(
                name: "ChatParticipant" );

            migrationBuilder.DropTable(
                name: "ChatThread" );

            migrationBuilder.DropTable(
                name: "JobApplication" );

            migrationBuilder.DropTable(
                name: "ApplicationSource" );

            migrationBuilder.DropTable(
                name: "Candidate" );

            migrationBuilder.DropTable(
                name: "Vacancy" );

            migrationBuilder.DropTable(
                name: "User" );

            migrationBuilder.DropTable(
                name: "StoredFile" );

            migrationBuilder.DropTable(
                name: "EmployeeProfile" );

            migrationBuilder.DropTable(
                name: "Department" );
        }
    }
}