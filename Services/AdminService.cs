using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class AdminService(
    IDbContextFactory<ApplicationDbContext> factory,
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles) : IAdminService
{
    public async Task<AdminStatsDto> GetStatsAsync(
        string adminId, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        var studentCount = await users.GetUsersInRoleAsync("Student");
        var employerCount = await users.GetUsersInRoleAsync("Employer");
        var lockoutEnds = await users.Users
            .Select(x => x.LockoutEnd)
            .ToListAsync(ct);
        var now = DateTimeOffset.UtcNow;
        var allUsers = lockoutEnds.Count;
        var activeUsers = lockoutEnds.Count(lockoutEnd =>
            lockoutEnd is null || lockoutEnd <= now);
        return new AdminStatsDto(
            allUsers, studentCount.Count, employerCount.Count, activeUsers,
            await db.Projects.CountAsync(ct),
            await db.Projects.CountAsync(x => x.Status == ProjectStatus.Recruiting || x.Status == ProjectStatus.InProgress, ct),
            await db.Projects.CountAsync(x => x.Status == ProjectStatus.Completed, ct),
            await db.Jobs.CountAsync(ct),
            await db.Jobs.CountAsync(x => x.Status == JobStatus.Published, ct),
            await db.JobApplications.CountAsync(ct),
            await db.SkillExchangeRequests.CountAsync(ct),
            await db.SkillExchangeRequests.CountAsync(x => x.Status == RequestStatus.Completed, ct),
            await db.Complaints.CountAsync(x => x.Status == ComplaintStatus.Pending, ct));
    }

    public async Task<IReadOnlyList<AdminItemDto>> GetProjectsAsync(
        string adminId, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        var projects = await db.Projects.AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new { x.Id, x.Title, x.Category, x.Status, x.IsHidden })
            .ToListAsync(ct);
        return projects.Select(x => new AdminItemDto(
            x.Id, x.Title, x.Category, x.Status.ToString(), x.IsHidden)).ToList();
    }

    public async Task<IReadOnlyList<AdminItemDto>> GetJobsAsync(
        string adminId, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        var jobs = await db.Jobs.AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new { x.Id, x.Title, x.CompanyName, x.Status, x.IsHidden })
            .ToListAsync(ct);
        return jobs.Select(x => new AdminItemDto(
            x.Id, x.Title, x.CompanyName, x.Status.ToString(), x.IsHidden)).ToList();
    }

    public async Task<IReadOnlyList<AdminItemDto>> GetExchangesAsync(
        string adminId, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        var exchanges = await db.SkillExchangeRequests.AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new
            {
                x.Id,
                x.SenderId,
                x.ReceiverId,
                OfferedSkill = x.OfferedSkill.Name,
                RequestedSkill = x.RequestedSkill.Name,
                x.Status
            })
            .ToListAsync(ct);
        return exchanges.Select(x => new AdminItemDto(
            x.Id, $"{x.OfferedSkill} → {x.RequestedSkill}",
            $"{x.SenderId} → {x.ReceiverId}", x.Status.ToString(), false)).ToList();
    }

    public async Task<IReadOnlyList<AdminAuditLogDto>> GetAuditLogsAsync(
        string adminId, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.AdminAuditLogs.AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc)
            .Take(100)
            .Select(x => new AdminAuditLogDto(
                x.CreatedAtUtc, x.Admin.Email ?? x.AdminId, x.ActionType,
                x.ObjectType, x.ObjectId, x.Reason))
            .ToListAsync(ct);
    }

    public async Task LockUserAsync(
        string adminId, string userId, string reason, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        if (adminId == userId) throw new InvalidOperationException("Нельзя заблокировать собственный аккаунт.");
        var user = await users.FindByIdAsync(userId) ?? throw new InvalidOperationException("Пользователь не найден.");
        var adminRole = await users.IsInRoleAsync(user, "Admin");
        if (adminRole) throw new InvalidOperationException("Нельзя заблокировать администратора через этот экран.");
        var lockoutEnabled = await users.SetLockoutEnabledAsync(user, true);
        if (!lockoutEnabled.Succeeded)
            throw new InvalidOperationException("Не удалось включить блокировку аккаунта.");
        var result = await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
        if (!result.Succeeded) throw new InvalidOperationException("Не удалось заблокировать аккаунт.");
        await AuditAsync(adminId, "LockUser", "User", userId, reason);
    }

    public async Task UnlockUserAsync(
        string adminId, string userId, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        var user = await users.FindByIdAsync(userId) ?? throw new InvalidOperationException("Пользователь не найден.");
        var result = await users.SetLockoutEndDateAsync(user, null);
        if (!result.Succeeded)
            throw new InvalidOperationException("Не удалось разблокировать аккаунт.");
        await AuditAsync(adminId, "UnlockUser", "User", userId, null);
    }

    public async Task SetEmployerRoleAsync(
        string adminId, string userId, bool employer, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        var user = await users.FindByIdAsync(userId) ?? throw new InvalidOperationException("Пользователь не найден.");
        if (!await roles.RoleExistsAsync("Employer"))
            throw new InvalidOperationException("Роль Employer отсутствует.");
        var hasRole = await users.IsInRoleAsync(user, "Employer");
        IdentityResult result;
        if (employer && !hasRole) result = await users.AddToRoleAsync(user, "Employer");
        else if (!employer && hasRole) result = await users.RemoveFromRoleAsync(user, "Employer");
        else result = IdentityResult.Success;
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
        await AuditAsync(adminId, employer ? "AddEmployerRole" : "RemoveEmployerRole",
            "User", userId, null);
    }

    public async Task HideContentAsync(
        string adminId, string objectType, string objectId, string reason, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        switch (objectType.ToLowerInvariant())
        {
            case "project":
                var project = await db.Projects.FindAsync([int.Parse(objectId)], ct);
                if (project is null) throw new InvalidOperationException("Проект не найден.");
                project.IsHidden = true; project.ModerationReason = reason; break;
            case "job":
                var job = await db.Jobs.FindAsync([int.Parse(objectId)], ct);
                if (job is null) throw new InvalidOperationException("Вакансия не найдена.");
                job.IsHidden = true; job.ModerationReason = reason; job.Status = JobStatus.Closed; break;
            case "portfolio":
                var item = await db.PortfolioItems.FindAsync([int.Parse(objectId)], ct);
                if (item is null) throw new InvalidOperationException("Портфолио не найдено.");
                item.IsHidden = true; item.ModerationReason = reason; break;
            default: throw new InvalidOperationException("Неизвестный тип контента.");
        }
        await db.SaveChangesAsync(ct);
        await AuditAsync(adminId, "HideContent", objectType, objectId, reason);
    }

    public async Task RestoreContentAsync(
        string adminId, string objectType, string objectId, string reason, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        switch (objectType.ToLowerInvariant())
        {
            case "project":
                var project = await db.Projects.FindAsync([int.Parse(objectId)], ct);
                if (project is null) throw new InvalidOperationException("Проект не найден.");
                project.IsHidden = false; project.ModerationReason = reason; break;
            case "job":
                var job = await db.Jobs.FindAsync([int.Parse(objectId)], ct);
                if (job is null) throw new InvalidOperationException("Вакансия не найдена.");
                job.IsHidden = false; job.ModerationReason = reason; break;
            case "portfolio":
                var item = await db.PortfolioItems.FindAsync([int.Parse(objectId)], ct);
                if (item is null) throw new InvalidOperationException("Портфолио не найдено.");
                item.IsHidden = false; item.ModerationReason = reason; break;
            default: throw new InvalidOperationException("Неизвестный тип контента.");
        }
        await db.SaveChangesAsync(ct);
        await AuditAsync(adminId, "RestoreContent", objectType, objectId, reason);
    }

    public async Task<IReadOnlyList<ComplaintDto>> GetComplaintsAsync(
        string adminId, ComplaintStatus? status = null, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        var query = db.Complaints.AsNoTracking().Where(x => true);
        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        var items = await query.OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        return items.Select(x => new ComplaintDto(x.Id, x.ReporterId, x.TargetType,
            x.TargetId, x.Reason, x.Description, x.Status, x.CreatedAtUtc)).ToList();
    }

    public async Task ResolveComplaintAsync(
        string adminId, int complaintId, ComplaintStatus status,
        string resolution, CancellationToken ct = default)
    {
        await EnsureAdminAsync(adminId);
        await using var db = await factory.CreateDbContextAsync(ct);
        var complaint = await db.Complaints.FindAsync([complaintId], ct)
            ?? throw new InvalidOperationException("Жалоба не найдена.");
        complaint.Status = status;
        complaint.Resolution = resolution.Trim();
        await db.SaveChangesAsync(ct);
        await AuditAsync(adminId, "ResolveComplaint", "Complaint",
            complaintId.ToString(), resolution);
    }

    public async Task CreateComplaintAsync(
        string reporterId, ComplaintTargetType targetType, string targetId,
        ComplaintReason reason, string? description, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var duplicate = await db.Complaints.AnyAsync(x =>
            x.ReporterId == reporterId && x.TargetType == targetType &&
            x.TargetId == targetId && x.Status != ComplaintStatus.Resolved &&
            x.Status != ComplaintStatus.Dismissed, ct);
        if (duplicate) throw new InvalidOperationException("Активная жалоба уже отправлена.");
        db.Complaints.Add(new Complaint
        {
            ReporterId = reporterId,
            TargetType = targetType,
            TargetId = targetId,
            Reason = reason,
            Description = description?.Trim(),
            Status = ComplaintStatus.Pending
        });
        await db.SaveChangesAsync(ct);
    }

    private async Task EnsureAdminAsync(string adminId)
    {
        var user = await users.FindByIdAsync(adminId);
        if (user is null || !await users.IsInRoleAsync(user, "Admin"))
            throw new UnauthorizedAccessException("Доступ разрешён только администраторам.");
    }

    private async Task AuditAsync(string adminId, string action,
        string objectType, string objectId, string? reason)
    {
        await using var db = await factory.CreateDbContextAsync();
        db.AdminAuditLogs.Add(new AdminAuditLog
        {
            AdminId = adminId,
            ActionType = action,
            ObjectType = objectType,
            ObjectId = objectId,
            Reason = reason?.Trim()
        });
        await db.SaveChangesAsync();
    }
}
