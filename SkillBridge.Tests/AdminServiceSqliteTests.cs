using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SkillBridge.Data;
using SkillBridge.Models;
using SkillBridge.Services;

namespace SkillBridge.Tests;

public sealed class AdminServiceSqliteTests
{
    [Fact]
    public async Task GetStats_counts_active_lockouts_with_sqlite()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var provider = BuildProvider(connection);
        using var scope = provider.CreateScope();
        var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        await using (var db = await dbFactory.CreateDbContextAsync())
            await db.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await EnsureRoleAsync(roles, "Admin");
        await EnsureRoleAsync(roles, "Student");
        await EnsureRoleAsync(roles, "Employer");

        var admin = await CreateUserAsync(users, "admin@test.local", "Admin");
        await CreateUserAsync(users, "student@test.local", "Student");
        var expiredLockout = await CreateUserAsync(users, "expired@test.local", "Student");
        var activeLockout = await CreateUserAsync(users, "locked@test.local", "Student");
        await CreateUserAsync(users, "employer@test.local", "Employer");
        Assert.True((await users.SetLockoutEndDateAsync(
            expiredLockout, DateTimeOffset.UtcNow.AddMinutes(-1))).Succeeded);
        Assert.True((await users.SetLockoutEndDateAsync(
            activeLockout, DateTimeOffset.UtcNow.AddHours(1))).Succeeded);

        var stats = await new AdminService(dbFactory, users, roles).GetStatsAsync(admin.Id);

        Assert.Equal(5, stats.Users);
        Assert.Equal(3, stats.Students);
        Assert.Equal(1, stats.Employers);
        Assert.Equal(4, stats.ActiveUsers);
    }

    [Fact]
    public async Task Lock_and_unlock_update_active_user_stats_in_sqlite()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var provider = BuildProvider(connection);
        using var scope = provider.CreateScope();
        var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        await using (var db = await dbFactory.CreateDbContextAsync())
            await db.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await EnsureRoleAsync(roles, "Admin");
        await EnsureRoleAsync(roles, "Student");
        var admin = await CreateUserAsync(users, "admin@test.local", "Admin");
        var student = await CreateUserAsync(users, "student@test.local", "Student");
        var service = new AdminService(dbFactory, users, roles);

        Assert.Equal(2, (await service.GetStatsAsync(admin.Id)).ActiveUsers);
        await service.LockUserAsync(admin.Id, student.Id, "test lock");
        Assert.True((await users.FindByIdAsync(student.Id))!.LockoutEnd > DateTimeOffset.UtcNow);
        Assert.Equal(1, (await service.GetStatsAsync(admin.Id)).ActiveUsers);

        await service.UnlockUserAsync(admin.Id, student.Id);

        Assert.Null((await users.FindByIdAsync(student.Id))!.LockoutEnd);
        Assert.Equal(2, (await service.GetStatsAsync(admin.Id)).ActiveUsers);
        await using var dbAfter = await dbFactory.CreateDbContextAsync();
        Assert.Equal(2, await dbAfter.AdminAuditLogs.CountAsync());
    }

    [Fact]
    public async Task Admin_lists_load_projects_jobs_exchanges_and_audit_logs_from_sqlite()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var provider = BuildProvider(connection);
        using var scope = provider.CreateScope();
        var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
        await using (var db = await dbFactory.CreateDbContextAsync())
            await db.Database.EnsureCreatedAsync();

        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        await EnsureRoleAsync(roles, "Admin");
        await EnsureRoleAsync(roles, "Student");
        await EnsureRoleAsync(roles, "Employer");
        var admin = await CreateUserAsync(users, "admin@test.local", "Admin");
        var student = await CreateUserAsync(users, "student@test.local", "Student");
        var employer = await CreateUserAsync(users, "employer@test.local", "Employer");

        await using (var db = await dbFactory.CreateDbContextAsync())
        {
            var skill = new Skill { Name = "SQLite test skill", Category = "Test" };
            db.Skills.Add(skill);
            db.Projects.Add(new Project
            {
                OwnerId = student.Id,
                Title = "Test project",
                Description = "Project description",
                Category = "Test",
                Status = ProjectStatus.Recruiting
            });
            db.Jobs.Add(new Job
            {
                EmployerId = employer.Id,
                Title = "Test job",
                CompanyName = "Test company",
                City = "Almaty",
                Description = "Job description",
                Status = JobStatus.Published
            });
            await db.SaveChangesAsync();
            db.SkillExchangeRequests.Add(new SkillExchangeRequest
            {
                SenderId = student.Id,
                ReceiverId = employer.Id,
                OfferedSkillId = skill.Id,
                RequestedSkillId = skill.Id,
                Status = RequestStatus.Pending
            });
            db.AdminAuditLogs.Add(new AdminAuditLog
            {
                AdminId = admin.Id,
                ActionType = "TestAction",
                ObjectType = "TestObject",
                ObjectId = "1"
            });
            await db.SaveChangesAsync();
        }

        var service = new AdminService(dbFactory, users, roles);

        var projects = await service.GetProjectsAsync(admin.Id);
        var jobs = await service.GetJobsAsync(admin.Id);
        var exchanges = await service.GetExchangesAsync(admin.Id);
        var auditLogs = await service.GetAuditLogsAsync(admin.Id);

        Assert.Equal("Test project", Assert.Single(projects).Title);
        Assert.Equal("Test job", Assert.Single(jobs).Title);
        Assert.Equal("SQLite test skill → SQLite test skill", Assert.Single(exchanges).Title);
        Assert.Equal("TestAction", Assert.Single(auditLogs).Action);
    }

    private static ServiceProvider BuildProvider(SqliteConnection connection)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContextFactory<ApplicationDbContext>(
            options => options.UseSqlite(connection));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        return services.BuildServiceProvider();
    }

    private static async Task EnsureRoleAsync(
        RoleManager<IdentityRole> roles, string roleName)
    {
        if (!await roles.RoleExistsAsync(roleName))
            Assert.True((await roles.CreateAsync(new IdentityRole(roleName))).Succeeded);
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> users, string email, string role)
    {
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };
        Assert.True((await users.CreateAsync(user, "TestPassword123!")).Succeeded);
        Assert.True((await users.AddToRoleAsync(user, role)).Succeeded);
        return user;
    }
}
