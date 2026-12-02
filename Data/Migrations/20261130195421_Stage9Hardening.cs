using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Data.Migrations;

/// <inheritdoc />
public partial class _20261130195421_Stage9Hardening : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
CREATE UNIQUE INDEX IF NOT EXISTS UX_SkillExchangeRequests_Active
ON SkillExchangeRequests(SenderId, ReceiverId, OfferedSkillId, RequestedSkillId)
WHERE Status IN (0, 1);

CREATE UNIQUE INDEX IF NOT EXISTS UX_ProjectApplications_Active
ON ProjectApplications(ProjectId, ApplicantId)
WHERE Status = 0;

CREATE UNIQUE INDEX IF NOT EXISTS UX_JobApplications_Active
ON JobApplications(JobId, ApplicantId)
WHERE Status IN (0, 1, 2, 3);
");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(@"
DROP INDEX IF EXISTS UX_SkillExchangeRequests_Active;
DROP INDEX IF EXISTS UX_ProjectApplications_Active;
DROP INDEX IF EXISTS UX_JobApplications_Active;
");
    }
}
