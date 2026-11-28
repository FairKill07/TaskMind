using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskMind.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AssistantThreads : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AssistantTurns_UserId_ClientMessageId",
                table: "AssistantTurns");

            migrationBuilder.AddColumn<Guid>(
                name: "ThreadId",
                table: "AssistantTurns",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "AssistantThreads",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssistantThreads", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AssistantThreads_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql("""
                INSERT INTO "AssistantThreads" ("Id","UserId","Title","UpdatedAt")
                SELECT DISTINCT ON ("UserId") "UserId","UserId",left("Text",60),now()
                FROM "AssistantTurns" ORDER BY "UserId","Id";
                UPDATE "AssistantTurns" SET "ThreadId"="UserId";
                ALTER TABLE "AssistantTurns" ALTER COLUMN "ThreadId" DROP DEFAULT;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_AssistantTurns_ThreadId_ClientMessageId",
                table: "AssistantTurns",
                columns: new[] { "ThreadId", "ClientMessageId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AssistantTurns_ThreadId_Id",
                table: "AssistantTurns",
                columns: new[] { "ThreadId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_AssistantThreads_UserId",
                table: "AssistantThreads",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_AssistantTurns_AssistantThreads_ThreadId",
                table: "AssistantTurns",
                column: "ThreadId",
                principalTable: "AssistantThreads",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AssistantTurns_AssistantThreads_ThreadId",
                table: "AssistantTurns");

            migrationBuilder.DropTable(
                name: "AssistantThreads");

            migrationBuilder.DropIndex(
                name: "IX_AssistantTurns_ThreadId_ClientMessageId",
                table: "AssistantTurns");

            migrationBuilder.DropIndex(
                name: "IX_AssistantTurns_ThreadId_Id",
                table: "AssistantTurns");

            migrationBuilder.DropColumn(
                name: "ThreadId",
                table: "AssistantTurns");

            migrationBuilder.CreateIndex(
                name: "IX_AssistantTurns_UserId_ClientMessageId",
                table: "AssistantTurns",
                columns: new[] { "UserId", "ClientMessageId" },
                unique: true);
        }
    }
}
