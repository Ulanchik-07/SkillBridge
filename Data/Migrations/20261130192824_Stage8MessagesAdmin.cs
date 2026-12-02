using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Data.Migrations;

/// <inheritdoc />
public partial class _20261130192824_Stage8MessagesAdmin : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_Notifications_UserId",
            table: "Notifications");

        migrationBuilder.DropIndex(
            name: "IX_Messages_ConversationId",
            table: "Messages");

        migrationBuilder.AddColumn<bool>(
            name: "IsHidden",
            table: "Projects",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "ModerationReason",
            table: "Projects",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsHidden",
            table: "PortfolioItems",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "ModerationReason",
            table: "PortfolioItems",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Category",
            table: "Notifications",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "LinkUrl",
            table: "Notifications",
            type: "TEXT",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsRead",
            table: "Messages",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<DateTime>(
            name: "ReadAtUtc",
            table: "Messages",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsHidden",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "ModerationReason",
            table: "Jobs",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsArchivedByParticipantOne",
            table: "Conversations",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<bool>(
            name: "IsArchivedByParticipantTwo",
            table: "Conversations",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "ParticipantKey",
            table: "Conversations",
            type: "TEXT",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "RegisteredAtUtc",
            table: "AspNetUsers",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        migrationBuilder.Sql("UPDATE \"AspNetUsers\" SET \"RegisteredAtUtc\" = strftime('%Y-%m-%dT%H:%M:%SZ','now') WHERE \"RegisteredAtUtc\" = '0001-01-01 00:00:00';");

        migrationBuilder.CreateTable(
            name: "AdminAuditLogs",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AdminId = table.Column<string>(type: "TEXT", nullable: false),
                ActionType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                ObjectType = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                ObjectId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Reason = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AdminAuditLogs", x => x.Id);
                table.ForeignKey(
                    name: "FK_AdminAuditLogs_AspNetUsers_AdminId",
                    column: x => x.AdminId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Complaints",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ReporterId = table.Column<string>(type: "TEXT", nullable: false),
                TargetType = table.Column<int>(type: "INTEGER", nullable: false),
                TargetId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Reason = table.Column<int>(type: "INTEGER", nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                Resolution = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Complaints", x => x.Id);
                table.ForeignKey(
                    name: "FK_Complaints_AspNetUsers_ReporterId",
                    column: x => x.ReporterId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ConversationParticipants",
            columns: table => new
            {
                ConversationId = table.Column<int>(type: "INTEGER", nullable: false),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                JoinedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ConversationParticipants", x => new { x.ConversationId, x.UserId });
                table.ForeignKey(
                    name: "FK_ConversationParticipants_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ConversationParticipants_Conversations_ConversationId",
                    column: x => x.ConversationId,
                    principalTable: "Conversations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserBlocks",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                BlockerId = table.Column<string>(type: "TEXT", nullable: false),
                BlockedId = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserBlocks", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserBlocks_AspNetUsers_BlockedId",
                    column: x => x.BlockedId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserBlocks_AspNetUsers_BlockerId",
                    column: x => x.BlockerId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserSettings",
            columns: table => new
            {
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                UserId1 = table.Column<string>(type: "TEXT", nullable: false),
                Theme = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                ProfileVisible = table.Column<bool>(type: "INTEGER", nullable: false),
                PortfolioVisible = table.Column<bool>(type: "INTEGER", nullable: false),
                ProfessionalLinksVisible = table.Column<bool>(type: "INTEGER", nullable: false),
                AllowMessages = table.Column<bool>(type: "INTEGER", nullable: false),
                SkillSwapNotifications = table.Column<bool>(type: "INTEGER", nullable: false),
                ProjectNotifications = table.Column<bool>(type: "INTEGER", nullable: false),
                CareerNotifications = table.Column<bool>(type: "INTEGER", nullable: false),
                MessageNotifications = table.Column<bool>(type: "INTEGER", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserSettings", x => x.UserId);
                table.ForeignKey(
                    name: "FK_UserSettings_AspNetUsers_UserId1",
                    column: x => x.UserId1,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_UserId_IsRead_CreatedAtUtc",
            table: "Notifications",
            columns: new[] { "UserId", "IsRead", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Messages_ConversationId_SentAtUtc",
            table: "Messages",
            columns: new[] { "ConversationId", "SentAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_Conversations_ParticipantKey",
            table: "Conversations",
            column: "ParticipantKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AdminAuditLogs_AdminId",
            table: "AdminAuditLogs",
            column: "AdminId");

        migrationBuilder.CreateIndex(
            name: "IX_AdminAuditLogs_CreatedAtUtc",
            table: "AdminAuditLogs",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Complaints_ReporterId_TargetType_TargetId_Status",
            table: "Complaints",
            columns: new[] { "ReporterId", "TargetType", "TargetId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_ConversationParticipants_UserId",
            table: "ConversationParticipants",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_UserBlocks_BlockedId",
            table: "UserBlocks",
            column: "BlockedId");

        migrationBuilder.CreateIndex(
            name: "IX_UserBlocks_BlockerId_BlockedId",
            table: "UserBlocks",
            columns: new[] { "BlockerId", "BlockedId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserSettings_UserId1",
            table: "UserSettings",
            column: "UserId1");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AdminAuditLogs");

        migrationBuilder.DropTable(
            name: "Complaints");

        migrationBuilder.DropTable(
            name: "ConversationParticipants");

        migrationBuilder.DropTable(
            name: "UserBlocks");

        migrationBuilder.DropTable(
            name: "UserSettings");

        migrationBuilder.DropIndex(
            name: "IX_Notifications_UserId_IsRead_CreatedAtUtc",
            table: "Notifications");

        migrationBuilder.DropIndex(
            name: "IX_Messages_ConversationId_SentAtUtc",
            table: "Messages");

        migrationBuilder.DropIndex(
            name: "IX_Conversations_ParticipantKey",
            table: "Conversations");

        migrationBuilder.DropColumn(
            name: "IsHidden",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "ModerationReason",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "IsHidden",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "ModerationReason",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "Category",
            table: "Notifications");

        migrationBuilder.DropColumn(
            name: "LinkUrl",
            table: "Notifications");

        migrationBuilder.DropColumn(
            name: "IsRead",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "ReadAtUtc",
            table: "Messages");

        migrationBuilder.DropColumn(
            name: "IsHidden",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "ModerationReason",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "IsArchivedByParticipantOne",
            table: "Conversations");

        migrationBuilder.DropColumn(
            name: "IsArchivedByParticipantTwo",
            table: "Conversations");

        migrationBuilder.DropColumn(
            name: "ParticipantKey",
            table: "Conversations");

        migrationBuilder.DropColumn(
            name: "RegisteredAtUtc",
            table: "AspNetUsers");

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_UserId",
            table: "Notifications",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Messages_ConversationId",
            table: "Messages",
            column: "ConversationId");
    }
}
