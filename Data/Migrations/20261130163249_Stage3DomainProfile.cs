using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SkillBridge.Data.Migrations;

/// <inheritdoc />
public partial class _20261130163249_Stage3DomainProfile : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Conversations",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Conversations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Jobs",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                EmployerId = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                CompanyName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 8000, nullable: false),
                RequiredSkills = table.Column<string>(type: "TEXT", nullable: true),
                JobType = table.Column<int>(type: "INTEGER", nullable: false),
                ExperienceLevel = table.Column<int>(type: "INTEGER", nullable: false),
                SalaryFrom = table.Column<decimal>(type: "TEXT", nullable: true),
                SalaryTo = table.Column<decimal>(type: "TEXT", nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                IsDemo = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Jobs", x => x.Id);
                table.ForeignKey(
                    name: "FK_Jobs_AspNetUsers_EmployerId",
                    column: x => x.EmployerId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Notifications",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Body = table.Column<string>(type: "TEXT", nullable: true),
                IsRead = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Notifications", x => x.Id);
                table.ForeignKey(
                    name: "FK_Notifications_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PortfolioItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Url = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PortfolioItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_PortfolioItems_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                OwnerId = table.Column<string>(type: "TEXT", nullable: false),
                Title = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                Category = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                IsDemo = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
                table.ForeignKey(
                    name: "FK_Projects_AspNetUsers_OwnerId",
                    column: x => x.OwnerId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Skills",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Skills", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserInterests",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserInterests", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserInterests_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "UserProfiles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                FirstName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                University = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                Specialty = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                StudyCourse = table.Column<int>(type: "INTEGER", nullable: true),
                Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                WorkExperience = table.Column<string>(type: "TEXT", nullable: true),
                GitHubUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                LinkedInUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                WebsiteUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserProfiles", x => x.UserId);
                table.ForeignKey(
                    name: "FK_UserProfiles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Messages",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ConversationId = table.Column<int>(type: "INTEGER", nullable: false),
                SenderId = table.Column<string>(type: "TEXT", nullable: false),
                Text = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                SentAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Messages", x => x.Id);
                table.ForeignKey(
                    name: "FK_Messages_AspNetUsers_SenderId",
                    column: x => x.SenderId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Messages_Conversations_ConversationId",
                    column: x => x.ConversationId,
                    principalTable: "Conversations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "JobApplications",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                JobId = table.Column<int>(type: "INTEGER", nullable: false),
                ApplicantId = table.Column<string>(type: "TEXT", nullable: false),
                CoverLetter = table.Column<string>(type: "TEXT", nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_JobApplications", x => x.Id);
                table.ForeignKey(
                    name: "FK_JobApplications_AspNetUsers_ApplicantId",
                    column: x => x.ApplicantId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_JobApplications_Jobs_JobId",
                    column: x => x.JobId,
                    principalTable: "Jobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SavedJobs",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                JobId = table.Column<int>(type: "INTEGER", nullable: false),
                SavedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SavedJobs", x => x.Id);
                table.ForeignKey(
                    name: "FK_SavedJobs_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SavedJobs_Jobs_JobId",
                    column: x => x.JobId,
                    principalTable: "Jobs",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProjectApplications",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProjectId = table.Column<int>(type: "INTEGER", nullable: false),
                ApplicantId = table.Column<string>(type: "TEXT", nullable: false),
                Message = table.Column<string>(type: "TEXT", nullable: true),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectApplications", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProjectApplications_AspNetUsers_ApplicantId",
                    column: x => x.ApplicantId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProjectApplications_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProjectMembers",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProjectId = table.Column<int>(type: "INTEGER", nullable: false),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                RoleName = table.Column<string>(type: "TEXT", nullable: false),
                JoinedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectMembers", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProjectMembers_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProjectMembers_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProjectRoles",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProjectId = table.Column<int>(type: "INTEGER", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                RequiredSkills = table.Column<string>(type: "TEXT", nullable: true),
                Slots = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectRoles", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProjectRoles_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "SkillExchangeRequests",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                SenderId = table.Column<string>(type: "TEXT", nullable: false),
                ReceiverId = table.Column<string>(type: "TEXT", nullable: false),
                OfferedSkillId = table.Column<int>(type: "INTEGER", nullable: false),
                RequestedSkillId = table.Column<int>(type: "INTEGER", nullable: false),
                Status = table.Column<int>(type: "INTEGER", nullable: false),
                Message = table.Column<string>(type: "TEXT", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SkillExchangeRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_SkillExchangeRequests_AspNetUsers_ReceiverId",
                    column: x => x.ReceiverId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SkillExchangeRequests_AspNetUsers_SenderId",
                    column: x => x.SenderId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SkillExchangeRequests_Skills_OfferedSkillId",
                    column: x => x.OfferedSkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SkillExchangeRequests_Skills_RequestedSkillId",
                    column: x => x.RequestedSkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserSkills",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                UserId = table.Column<string>(type: "TEXT", nullable: false),
                SkillId = table.Column<int>(type: "INTEGER", nullable: false),
                Level = table.Column<int>(type: "INTEGER", nullable: false),
                IsWanted = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserSkills", x => x.Id);
                table.ForeignKey(
                    name: "FK_UserSkills_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_JobApplications_ApplicantId",
            table: "JobApplications",
            column: "ApplicantId");

        migrationBuilder.CreateIndex(
            name: "IX_JobApplications_JobId_ApplicantId",
            table: "JobApplications",
            columns: new[] { "JobId", "ApplicantId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_City",
            table: "Jobs",
            column: "City");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_EmployerId",
            table: "Jobs",
            column: "EmployerId");

        migrationBuilder.CreateIndex(
            name: "IX_Jobs_Status",
            table: "Jobs",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_Messages_ConversationId",
            table: "Messages",
            column: "ConversationId");

        migrationBuilder.CreateIndex(
            name: "IX_Messages_SenderId",
            table: "Messages",
            column: "SenderId");

        migrationBuilder.CreateIndex(
            name: "IX_Notifications_UserId",
            table: "Notifications",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_PortfolioItems_UserId",
            table: "PortfolioItems",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectApplications_ApplicantId",
            table: "ProjectApplications",
            column: "ApplicantId");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectApplications_ProjectId_ApplicantId",
            table: "ProjectApplications",
            columns: new[] { "ProjectId", "ApplicantId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProjectMembers_ProjectId_UserId",
            table: "ProjectMembers",
            columns: new[] { "ProjectId", "UserId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProjectMembers_UserId",
            table: "ProjectMembers",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectRoles_ProjectId",
            table: "ProjectRoles",
            column: "ProjectId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_OwnerId",
            table: "Projects",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_Projects_Status",
            table: "Projects",
            column: "Status");

        migrationBuilder.CreateIndex(
            name: "IX_SavedJobs_JobId",
            table: "SavedJobs",
            column: "JobId");

        migrationBuilder.CreateIndex(
            name: "IX_SavedJobs_UserId_JobId",
            table: "SavedJobs",
            columns: new[] { "UserId", "JobId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SkillExchangeRequests_OfferedSkillId",
            table: "SkillExchangeRequests",
            column: "OfferedSkillId");

        migrationBuilder.CreateIndex(
            name: "IX_SkillExchangeRequests_ReceiverId",
            table: "SkillExchangeRequests",
            column: "ReceiverId");

        migrationBuilder.CreateIndex(
            name: "IX_SkillExchangeRequests_RequestedSkillId",
            table: "SkillExchangeRequests",
            column: "RequestedSkillId");

        migrationBuilder.CreateIndex(
            name: "IX_SkillExchangeRequests_SenderId_ReceiverId_OfferedSkillId_RequestedSkillId_Status",
            table: "SkillExchangeRequests",
            columns: new[] { "SenderId", "ReceiverId", "OfferedSkillId", "RequestedSkillId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_Skills_Name",
            table: "Skills",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserInterests_UserId_Name",
            table: "UserInterests",
            columns: new[] { "UserId", "Name" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UserSkills_SkillId",
            table: "UserSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_UserSkills_UserId_SkillId_IsWanted",
            table: "UserSkills",
            columns: new[] { "UserId", "SkillId", "IsWanted" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "JobApplications");

        migrationBuilder.DropTable(
            name: "Messages");

        migrationBuilder.DropTable(
            name: "Notifications");

        migrationBuilder.DropTable(
            name: "PortfolioItems");

        migrationBuilder.DropTable(
            name: "ProjectApplications");

        migrationBuilder.DropTable(
            name: "ProjectMembers");

        migrationBuilder.DropTable(
            name: "ProjectRoles");

        migrationBuilder.DropTable(
            name: "SavedJobs");

        migrationBuilder.DropTable(
            name: "SkillExchangeRequests");

        migrationBuilder.DropTable(
            name: "UserInterests");

        migrationBuilder.DropTable(
            name: "UserProfiles");

        migrationBuilder.DropTable(
            name: "UserSkills");

        migrationBuilder.DropTable(
            name: "Conversations");

        migrationBuilder.DropTable(
            name: "Projects");

        migrationBuilder.DropTable(
            name: "Jobs");

        migrationBuilder.DropTable(
            name: "Skills");

    }
}
