using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Foundation.Migrations
{
    internal partial class BoundStringLengths : Migration
    {
        protected override void Up( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "character varying(254)",
                maxLength: 254,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "RefreshSession",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "EmployeeProfile",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "EmployeeProfile",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "CandidateInvitation",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "CodeHash",
                table: "CandidateInvitation",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Candidate",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Candidate",
                type: "character varying(120)",
                maxLength: 120,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );
        }

        protected override void Down( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "User",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(254)",
                oldMaxLength: 254
            );

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "RefreshSession",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(64)",
                oldMaxLength: 64
            );

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "EmployeeProfile",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(120)",
                oldMaxLength: 120
            );

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "EmployeeProfile",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(120)",
                oldMaxLength: 120
            );

            migrationBuilder.AlterColumn<string>(
                name: "TokenHash",
                table: "CandidateInvitation",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(64)",
                oldMaxLength: 64
            );

            migrationBuilder.AlterColumn<string>(
                name: "CodeHash",
                table: "CandidateInvitation",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(64)",
                oldMaxLength: 64
            );

            migrationBuilder.AlterColumn<string>(
                name: "LastName",
                table: "Candidate",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(120)",
                oldMaxLength: 120
            );

            migrationBuilder.AlterColumn<string>(
                name: "FirstName",
                table: "Candidate",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(120)",
                oldMaxLength: 120
            );
        }
    }
}