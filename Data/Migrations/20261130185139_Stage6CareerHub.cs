using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Data.Migrations;

/// <inheritdoc />
public partial class _20261130185139_Stage6CareerHub : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            "UPDATE \"JobApplications\" SET \"Status\" = CASE \"Status\" WHEN 1 THEN 3 WHEN 2 THEN 4 WHEN 3 THEN 5 ELSE \"Status\" END;");

        migrationBuilder.DropIndex(
            name: "IX_JobApplications_JobId_ApplicantId",
            table: "JobApplications");

        migrationBuilder.AddColumn<DateTime>(
            name: "ApplicationDeadlineUtc",
            table: "Jobs",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "CareerExperienceLevel",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "Category",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "Conditions",
            table: "Jobs",
            type: "TEXT",
            maxLength: 5000,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "EmploymentType",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<bool>(
            name: "FlexibleSchedule",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "FullDescription",
            table: "Jobs",
            type: "TEXT",
            maxLength: 10000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Requirements",
            table: "Jobs",
            type: "TEXT",
            maxLength: 5000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Responsibilities",
            table: "Jobs",
            type: "TEXT",
            maxLength: 5000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Schedule",
            table: "Jobs",
            type: "TEXT",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "WorkFormat",
            table: "Jobs",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "About",
            table: "JobApplications",
            type: "TEXT",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Experience",
            table: "JobApplications",
            type: "TEXT",
            maxLength: 3000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "GitHubUrl",
            table: "JobApplications",
            type: "TEXT",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "PortfolioUrl",
            table: "JobApplications",
            type: "TEXT",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "PreferredContact",
            table: "JobApplications",
            type: "TEXT",
            maxLength: 200,
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "UpdatedAtUtc",
            table: "JobApplications",
            type: "TEXT",
            nullable: false,
            defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

        migrationBuilder.CreateTable(
            name: "EmployerProfiles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                CompanyName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                LogoInitials = table.Column<string>(type: "TEXT", nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 3000, nullable: true),
                Industry = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                WebsiteUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EmployerProfiles", x => x.UserId);
                table.ForeignKey(
                    name: "FK_EmployerProfiles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_ApplicationDeadlineUtc",
            table: "Jobs",
            column: "ApplicationDeadlineUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_Category",
            table: "Jobs",
            column: "Category");

        migrationBuilder.CreateIndex(
            name: "IX_JobApplications_JobId_ApplicantId",
            table: "JobApplications",
            columns: new[] { "JobId", "ApplicantId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "EmployerProfiles");

        migrationBuilder.DropIndex(
            name: "IX_Jobs_ApplicationDeadlineUtc",
            table: "Jobs");

        migrationBuilder.DropIndex(
            name: "IX_Jobs_Category",
            table: "Jobs");

        migrationBuilder.DropIndex(
            name: "IX_JobApplications_JobId_ApplicantId",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "ApplicationDeadlineUtc",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "CareerExperienceLevel",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Category",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Conditions",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "EmploymentType",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "FlexibleSchedule",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "FullDescription",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Requirements",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Responsibilities",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "Schedule",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "WorkFormat",
            table: "Jobs");

        migrationBuilder.DropColumn(
            name: "About",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "Experience",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "GitHubUrl",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "PortfolioUrl",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "PreferredContact",
            table: "JobApplications");

        migrationBuilder.DropColumn(
            name: "UpdatedAtUtc",
            table: "JobApplications");

        migrationBuilder.CreateIndex(
            name: "IX_JobApplications_JobId_ApplicantId",
            table: "JobApplications",
            columns: new[] { "JobId", "ApplicantId" },
            unique: true);
    }
}
