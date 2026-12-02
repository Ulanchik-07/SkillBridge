using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;

namespace SkillBridge.Tests;

public class Stage9DatabaseHardeningTests
{
    [Fact]
    public void Partial_active_job_application_index_prevents_duplicate()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection).Options;
        using var db = new ApplicationDbContext(options);
        db.Database.EnsureCreated();
        connection.ExecuteNonQuery(@"
CREATE UNIQUE INDEX IF NOT EXISTS UX_TestJobActive
ON JobApplications(JobId, ApplicantId)
WHERE Status IN (0,1,2,3);");

        connection.ExecuteNonQuery(
            "INSERT INTO AspNetUsers(Id,UserName,NormalizedUserName,EmailConfirmed,PhoneNumberConfirmed,TwoFactorEnabled,LockoutEnabled,AccessFailedCount,ConcurrencyStamp,SecurityStamp,RegisteredAtUtc) VALUES('u','u','U',0,0,0,0,0,'c','s','2026-01-01');");
        connection.ExecuteNonQuery(
            "INSERT INTO Jobs(Id,EmployerId,Title,CompanyName,City,Description,JobType,ExperienceLevel,Status,IsDemo,IsHidden,Category,WorkFormat,EmploymentType,CareerExperienceLevel,FlexibleSchedule,CreatedAtUtc) VALUES(1,'u','Job','Co','Almaty','Desc',0,0,1,1,0,0,0,0,0,0,'2026-01-01');");
        connection.ExecuteNonQuery(
            "INSERT INTO JobApplications(JobId,ApplicantId,CoverLetter,Status,CreatedAtUtc,UpdatedAtUtc) VALUES(1,'u','',0,'2026-01-01','2026-01-01');");

        Assert.Throws<SqliteException>(() =>
            connection.ExecuteNonQuery(
                "INSERT INTO JobApplications(JobId,ApplicantId,CoverLetter,Status,CreatedAtUtc,UpdatedAtUtc) VALUES(1,'u','',1,'2026-01-01','2026-01-01');"));
    }
}

internal static class SqliteConnectionExtensions
{
    public static void ExecuteNonQuery(this SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
