using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Data.Migrations;

/// <inheritdoc />
public partial class _20261130174254_Stage4SkillSwap : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "AcceptedAtUtc",
            table: "SkillExchangeRequests",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<DateTime>(
            name: "CompletedAtUtc",
            table: "SkillExchangeRequests",
            type: "TEXT",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Format",
            table: "SkillExchangeRequests",
            type: "INTEGER",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<string>(
            name: "PreferredTime",
            table: "SkillExchangeRequests",
            type: "TEXT",
            maxLength: 200,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "AcceptedAtUtc",
            table: "SkillExchangeRequests");

        migrationBuilder.DropColumn(
            name: "CompletedAtUtc",
            table: "SkillExchangeRequests");

        migrationBuilder.DropColumn(
            name: "Format",
            table: "SkillExchangeRequests");

        migrationBuilder.DropColumn(
            name: "PreferredTime",
            table: "SkillExchangeRequests");
    }
}
