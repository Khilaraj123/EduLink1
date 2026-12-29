using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EduLink.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLiveSessionsAttendanceAndNotes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiveSession_Classrooms_ClassroomId",
                table: "LiveSession");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LiveSession",
                table: "LiveSession");

            migrationBuilder.RenameTable(
                name: "LiveSession",
                newName: "LiveSessions");

            migrationBuilder.RenameIndex(
                name: "IX_LiveSession_ClassroomId",
                table: "LiveSessions",
                newName: "IX_LiveSessions_ClassroomId");

            migrationBuilder.AlterColumn<string>(
                name: "RecordingUrl",
                table: "LiveSessions",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "LiveSessions",
                type: "character varying(2000)",
                maxLength: 2000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MeetingRoomId",
                table: "LiveSessions",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Title",
                table: "LiveSessions",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LiveSessions",
                table: "LiveSessions",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ClassroomNotes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ClassroomId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    Content = table.Column<string>(type: "character varying(10000)", maxLength: 10000, nullable: false),
                    FileUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassroomNotes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SessionAttendances",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    LiveSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    LeftAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SessionAttendances_LiveSessions_LiveSessionId",
                        column: x => x.LiveSessionId,
                        principalTable: "LiveSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LiveSessions_MeetingRoomId",
                table: "LiveSessions",
                column: "MeetingRoomId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClassroomNotes_ClassroomId",
                table: "ClassroomNotes",
                column: "ClassroomId");

            migrationBuilder.CreateIndex(
                name: "IX_SessionAttendances_LiveSessionId_StudentId",
                table: "SessionAttendances",
                columns: new[] { "LiveSessionId", "StudentId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LiveSessions_Classrooms_ClassroomId",
                table: "LiveSessions",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LiveSessions_Classrooms_ClassroomId",
                table: "LiveSessions");

            migrationBuilder.DropTable(
                name: "ClassroomNotes");

            migrationBuilder.DropTable(
                name: "SessionAttendances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LiveSessions",
                table: "LiveSessions");

            migrationBuilder.DropIndex(
                name: "IX_LiveSessions_MeetingRoomId",
                table: "LiveSessions");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "LiveSessions");

            migrationBuilder.DropColumn(
                name: "MeetingRoomId",
                table: "LiveSessions");

            migrationBuilder.DropColumn(
                name: "Title",
                table: "LiveSessions");

            migrationBuilder.RenameTable(
                name: "LiveSessions",
                newName: "LiveSession");

            migrationBuilder.RenameIndex(
                name: "IX_LiveSessions_ClassroomId",
                table: "LiveSession",
                newName: "IX_LiveSession_ClassroomId");

            migrationBuilder.AlterColumn<string>(
                name: "RecordingUrl",
                table: "LiveSession",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(1000)",
                oldMaxLength: 1000,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_LiveSession",
                table: "LiveSession",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LiveSession_Classrooms_ClassroomId",
                table: "LiveSession",
                column: "ClassroomId",
                principalTable: "Classrooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
