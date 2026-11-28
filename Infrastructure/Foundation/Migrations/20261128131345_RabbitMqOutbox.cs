using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Foundation.Migrations
{
    /// <inheritdoc />
    public partial class RabbitMqOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OutboxMessages_AvailableAt",
                table: "OutboxMessages");

            migrationBuilder.AddColumn<string>(
                name: "LastError",
                table: "OutboxMessages",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MessageId",
                table: "OutboxMessages",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishedAt",
                table: "OutboxMessages",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE "OutboxMessages"
                SET "MessageId" = gen_random_uuid(),
                    "Kind" = CASE "Kind"
                        WHEN 'JobApplicationAdvanced' THEN 'SendCandidateAdvancementEmailV1'
                        WHEN 'DeleteStoredObject' THEN 'DeleteStoredObjectV1'
                        ELSE "Kind" END,
                    "AvailableAt" = CASE WHEN "LeaseId" IS NOT NULL THEN now() ELSE "AvailableAt" END,
                    "LeaseId" = NULL;
                """);

            migrationBuilder.CreateTable(
                name: "InboxReceipts",
                columns: table => new
                {
                    Consumer = table.Column<string>(type: "text", nullable: false),
                    MessageId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeaseUntil = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboxReceipts", x => new { x.Consumer, x.MessageId });
                });

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_AvailableAt",
                table: "OutboxMessages",
                column: "AvailableAt",
                filter: "\"FailedAt\" IS NULL AND \"PublishedAt\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_MessageId",
                table: "OutboxMessages",
                column: "MessageId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_PublishedAt",
                table: "OutboxMessages",
                column: "PublishedAt");

            migrationBuilder.CreateIndex(
                name: "IX_InboxReceipts_CompletedAt",
                table: "InboxReceipts",
                column: "CompletedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM "OutboxMessages" WHERE "PublishedAt" IS NOT NULL)
                        OR EXISTS (SELECT 1 FROM "InboxReceipts") THEN
                        RAISE EXCEPTION 'Cannot downgrade the Outbox after RabbitMQ delivery has started';
                    END IF;
                END $$;

                UPDATE "OutboxMessages"
                SET "Kind" = CASE "Kind"
                    WHEN 'SendCandidateAdvancementEmailV1' THEN 'JobApplicationAdvanced'
                    WHEN 'DeleteStoredObjectV1' THEN 'DeleteStoredObject'
                    ELSE "Kind" END;
                """);

            migrationBuilder.DropTable(
                name: "InboxReceipts");

            migrationBuilder.DropIndex(
                name: "IX_OutboxMessages_AvailableAt",
                table: "OutboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_OutboxMessages_MessageId",
                table: "OutboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_OutboxMessages_PublishedAt",
                table: "OutboxMessages");

            migrationBuilder.DropColumn(
                name: "LastError",
                table: "OutboxMessages");

            migrationBuilder.DropColumn(
                name: "MessageId",
                table: "OutboxMessages");

            migrationBuilder.DropColumn(
                name: "PublishedAt",
                table: "OutboxMessages");

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_AvailableAt",
                table: "OutboxMessages",
                column: "AvailableAt",
                filter: "\"FailedAt\" IS NULL");
        }
    }
}
