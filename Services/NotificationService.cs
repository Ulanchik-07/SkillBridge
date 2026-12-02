using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class NotificationService(IDbContextFactory<ApplicationDbContext> factory) : INotificationService
{
    public async Task<IReadOnlyList<NotificationDto>> GetAsync(
        string userId, NotificationCategory? category, bool unreadOnly,
        int page, int pageSize, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var query = db.Notifications.AsNoTracking().Where(x => x.UserId == userId);
        if (category.HasValue) query = query.Where(x => x.Category == category.Value);
        if (unreadOnly) query = query.Where(x => !x.IsRead);
        var items = await query.OrderByDescending(x => x.CreatedAtUtc)
            .Skip(Math.Max(0, page - 1) * Math.Clamp(pageSize, 1, 50))
            .Take(Math.Clamp(pageSize, 1, 50)).ToListAsync(ct);
        return items.Select(x => new NotificationDto(x.Id, x.Category,
            x.Title, x.Body, x.IsRead, x.LinkUrl, x.CreatedAtUtc)).ToList();
    }

    public async Task<int> GetUnreadCountAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Notifications.CountAsync(x => x.UserId == userId && !x.IsRead, ct);
    }

    public async Task MarkReadAsync(
        string userId, int notificationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await db.Notifications.FirstOrDefaultAsync(x =>
            x.Id == notificationId && x.UserId == userId, ct)
            ?? throw new InvalidOperationException("Уведомление не найдено.");
        item.IsRead = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task MarkAllReadAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var items = await db.Notifications.Where(x => x.UserId == userId && !x.IsRead).ToListAsync(ct);
        foreach (var item in items) item.IsRead = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        string userId, int notificationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await db.Notifications.FirstOrDefaultAsync(x =>
            x.Id == notificationId && x.UserId == userId, ct);
        if (item is not null) db.Notifications.Remove(item);
        await db.SaveChangesAsync(ct);
    }
}
