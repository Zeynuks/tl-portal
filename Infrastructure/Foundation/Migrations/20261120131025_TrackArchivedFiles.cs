using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Foundation.Migrations
{
    internal partial class TrackArchivedFiles : Migration
    {
        protected override void Up( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.AlterColumn<string>(
                name: "OriginalName",
                table: "StoredFile",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "text"
            );

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletedAt",
                table: "StoredFile",
                type: "timestamp with time zone",
                nullable: true
            );
        }

        protected override void Down( MigrationBuilder migrationBuilder )
        {
            migrationBuilder.DropColumn(
                name: "DeletedAt",
                table: "StoredFile"
            );

            migrationBuilder.AlterColumn<string>(
                name: "OriginalName",
                table: "StoredFile",
                type: "text",
                nullable: false,
                oldClrType: typeof( string ),
                oldType: "character varying(255)",
                oldMaxLength: 255
            );
        }
    }
}