using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Data.Migrations;

/// <inheritdoc />
public partial class _20261130182808_Stage5TeamFinder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_ProjectRoles_ProjectId",
            table: "ProjectRoles");

        migrationBuilder.AddColumn<string>(
            name: "City",
            table: "Projects",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ExternalUrl",
            table: "Projects",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "FullDescription",
            table: "Projects",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "GithubUrl",
            table: "Projects",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Goal",
            table: "Projects",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "MaxMembers",
            table: "Projects",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<DateTime>(
            name: "TargetEndUtc",
            table: "Projects",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "WorkFormat",
            table: "Projects",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "Description",
            table: "ProjectRoles",
            type: "TEXT",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "RequiredLevel",
            table: "ProjectRoles",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "Experience",
            table: "ProjectApplications",
            type: "TEXT",
            maxLength: 3000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Motivation",
            table: "ProjectApplications",
            type: "TEXT",
            maxLength: 2000,
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "PortfolioUrl",
            table: "ProjectApplications",
            type: "TEXT",
            maxLength: 500,
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "ProjectRoleId",
            table: "ProjectApplications",
            type: "INTEGER",
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProjectRoles_ProjectId_Name",
            table: "ProjectRoles",
            columns: new[] { "ProjectId", "Name" });

        migrationBuilder.CreateIndex(
            name: "IX_ProjectApplications_ProjectRoleId",
            table: "ProjectApplications",
            column: "ProjectRoleId");

        migrationBuilder.AddForeignKey(
            name: "FK_ProjectApplications_ProjectRoles_ProjectRoleId",
            table: "ProjectApplications",
            column: "ProjectRoleId",
            principalTable: "ProjectRoles",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ProjectApplications_ProjectRoles_ProjectRoleId",
            table: "ProjectApplications");

        migrationBuilder.DropIndex(
            name: "IX_ProjectRoles_ProjectId_Name",
            table: "ProjectRoles");

        migrationBuilder.DropIndex(
            name: "IX_ProjectApplications_ProjectRoleId",
            table: "ProjectApplications");

        migrationBuilder.DropColumn(
            name: "City",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "ExternalUrl",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "FullDescription",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "GithubUrl",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "Goal",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "MaxMembers",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "TargetEndUtc",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "WorkFormat",
            table: "Projects");

        migrationBuilder.DropColumn(
            name: "Description",
            table: "ProjectRoles");

        migrationBuilder.DropColumn(
            name: "RequiredLevel",
            table: "ProjectRoles");

        migrationBuilder.DropColumn(
            name: "Experience",
            table: "ProjectApplications");

        migrationBuilder.DropColumn(
            name: "Motivation",
            table: "ProjectApplications");

        migrationBuilder.DropColumn(
            name: "PortfolioUrl",
            table: "ProjectApplications");

        migrationBuilder.DropColumn(
            name: "ProjectRoleId",
            table: "ProjectApplications");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectRoles_ProjectId",
            table: "ProjectRoles",
            column: "ProjectId");
    }
}
