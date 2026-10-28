using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Foundation.Migrations
{
    internal partial class ReplaceInterviewsWithStageFeedback : Migration
    {
        protected override void Up( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.DropTable( name: "InterviewFeedback" );

            migrationBuilder.DropTable( name: "Interview" );

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "ApplicationStageEvent",
                type: "text",
                nullable: true
            );
        }

        protected override void Down( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "ApplicationStageEvent"
            );

            migrationBuilder.CreateTable(
                name: "Interview",
                columns: table => new
                {
                    Id = table.Column<Guid>( type: "uuid", nullable: false ),
                    ApplicationId = table.Column<Guid>( type: "uuid", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    EndsAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    InterviewerEmployeeId = table.Column<Guid>( type: "uuid", nullable: false ),
                    StartsAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    Status = table.Column<string>( type: "text", nullable: false ),
                    Type = table.Column<string>( type: "text", nullable: false ),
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
                        onDelete: ReferentialAction.Restrict
                    );
                    table.ForeignKey(
                        name: "FK_Interview_JobApplication_ApplicationId",
                        column: x => x.ApplicationId,
                        principalTable: "JobApplication",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateTable(
                name: "InterviewFeedback",
                columns: table => new
                {
                    InterviewId = table.Column<Guid>( type: "uuid", nullable: false ),
                    Comment = table.Column<string>( type: "text", nullable: false ),
                    CreatedAt = table.Column<DateTime>( type: "timestamp with time zone", nullable: false ),
                    Recommendation = table.Column<string>( type: "text", nullable: false ),
                    Score = table.Column<int>( type: "integer", nullable: false )
                },
                constraints: table =>
                {
                    table.PrimaryKey( "PK_InterviewFeedback", x => x.InterviewId );
                    table.ForeignKey(
                        name: "FK_InterviewFeedback_Interview_InterviewId",
                        column: x => x.InterviewId,
                        principalTable: "Interview",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Interview_ApplicationId_StartsAt",
                table: "Interview",
                columns: new[] { "ApplicationId", "StartsAt" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Interview_InterviewerEmployeeId",
                table: "Interview",
                column: "InterviewerEmployeeId"
            );
        }
    }
}