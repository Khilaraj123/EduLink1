using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduLink.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReputationTransactions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReputationTransactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    Reason = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    SourceType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReputationTransactions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTransactions_CreatedAt",
                table: "ReputationTransactions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTransactions_UserId",
                table: "ReputationTransactions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReputationTransactions_UserId_Reason_SourceType_SourceId",
                table: "ReputationTransactions",
                columns: new[] { "UserId", "Reason", "SourceType", "SourceId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReputationTransactions");
        }
    }
}
