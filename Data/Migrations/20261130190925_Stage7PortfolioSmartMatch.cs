using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Data.Migrations;

/// <inheritdoc />
public partial class _20261130190925_Stage7PortfolioSmartMatch : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_PortfolioItems_UserId",
            table: "PortfolioItems");

        migrationBuilder.AddColumn<string>(
            name: "AcquiredSkills",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 1000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Category",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "DemoUrl",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "EndAtUtc",
            table: "PortfolioItems",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FullDescription",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 5000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "GitHubUrl",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ImageUrl",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsImportedFromTeamFinder",
            table: "PortfolioItems",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Results",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 3000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "RoleName",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 100,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ShortDescription",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 1000,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "SourceProjectId",
            table: "PortfolioItems",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "StartAtUtc",
            table: "PortfolioItems",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Status",
            table: "PortfolioItems",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("UPDATE \"PortfolioItems\" SET \"Status\" = 2;");

        migrationBuilder.AddColumn<string>(
            name: "Technologies",
            table: "PortfolioItems",
            type: "TEXT",
            maxLength: 1000,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Visibility",
            table: "PortfolioItems",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.CreateTable(
            name: "CareerGoals",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                SourceJobId = table.Column<int>(type: "INTEGER", nullable: true),
                UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CareerGoals", x => x.Id);
                table.ForeignKey(
                    name: "FK_CareerGoals_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CareerGoals_Jobs_SourceJobId",
                    column: x => x.SourceJobId,
                    principalTable: "Jobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "PortfolioItemSkills",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PortfolioItemId = table.Column<int>(type: "INTEGER", nullable: false),
                SkillId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PortfolioItemSkills", x => x.Id);
                table.ForeignKey(
                    name: "FK_PortfolioItemSkills_PortfolioItems_PortfolioItemId",
                    column: x => x.PortfolioItemId,
                    principalTable: "PortfolioItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PortfolioItemSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CareerGoalSkills",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CareerGoalId = table.Column<int>(type: "INTEGER", nullable: false),
                SkillId = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CareerGoalSkills", x => x.Id);
                table.ForeignKey(
                    name: "FK_CareerGoalSkills_CareerGoals_CareerGoalId",
                    column: x => x.CareerGoalId,
                    principalTable: "CareerGoals",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CareerGoalSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RoadmapSteps",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CareerGoalId = table.Column<int>(type: "INTEGER", nullable: false),
                Order = table.Column<int>(type: "INTEGER", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                IsVerifiedByPlatform = table.Column<bool>(type: "INTEGER", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RoadmapSteps", x => x.Id);
                table.ForeignKey(
                    name: "FK_RoadmapSteps_CareerGoals_CareerGoalId",
                    column: x => x.CareerGoalId,
                    principalTable: "CareerGoals",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_PortfolioItems_SourceProjectId",
            table: "PortfolioItems",
            column: "SourceProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_PortfolioItems_UserId_SourceProjectId",
            table: "PortfolioItems",
            columns: new[] { "UserId", "SourceProjectId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CareerGoals_SourceJobId",
            table: "CareerGoals",
            column: "SourceJobId");

        migrationBuilder.CreateIndex(
            name: "IX_CareerGoals_UserId_Name",
            table: "CareerGoals",
            columns: new[] { "UserId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CareerGoalSkills_CareerGoalId_SkillId",
            table: "CareerGoalSkills",
            columns: new[] { "CareerGoalId", "SkillId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CareerGoalSkills_SkillId",
            table: "CareerGoalSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_PortfolioItemSkills_PortfolioItemId_SkillId",
            table: "PortfolioItemSkills",
            columns: new[] { "PortfolioItemId", "SkillId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PortfolioItemSkills_SkillId",
            table: "PortfolioItemSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_RoadmapSteps_CareerGoalId_Order",
            table: "RoadmapSteps",
            columns: new[] { "CareerGoalId", "Order" },
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "FK_PortfolioItems_Projects_SourceProjectId",
            table: "PortfolioItems",
            column: "SourceProjectId",
            principalTable: "Projects",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_PortfolioItems_Projects_SourceProjectId",
            table: "PortfolioItems");

        migrationBuilder.DropTable(
            name: "CareerGoalSkills");

        migrationBuilder.DropTable(
            name: "PortfolioItemSkills");

        migrationBuilder.DropTable(
            name: "RoadmapSteps");

        migrationBuilder.DropTable(
            name: "CareerGoals");

        migrationBuilder.DropIndex(
            name: "IX_PortfolioItems_SourceProjectId",
            table: "PortfolioItems");

        migrationBuilder.DropIndex(
            name: "IX_PortfolioItems_UserId_SourceProjectId",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "AcquiredSkills",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "Category",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "DemoUrl",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "EndAtUtc",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "FullDescription",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "GitHubUrl",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "ImageUrl",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "IsImportedFromTeamFinder",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "Results",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "RoleName",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "ShortDescription",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "SourceProjectId",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "StartAtUtc",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "Status",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "Technologies",
            table: "PortfolioItems");

        migrationBuilder.DropColumn(
            name: "Visibility",
            table: "PortfolioItems");

        migrationBuilder.CreateIndex(
            name: "IX_PortfolioItems_UserId",
            table: "PortfolioItems",
            column: "UserId");
    }
}
