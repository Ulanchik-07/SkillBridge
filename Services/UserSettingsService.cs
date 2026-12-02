using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class UserSettingsService(IDbContextFactory<ApplicationDbContext> factory) : IUserSettingsService
{
    public async Task<UserSettingsDto> GetAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var settings = await db.UserSettings.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (settings is null) return new UserSettingsDto();
        return new UserSettingsDto
        {
            Theme = settings.Theme,
            ProfileVisible = settings.ProfileVisible,
            PortfolioVisible = settings.PortfolioVisible,
            ProfessionalLinksVisible = settings.ProfessionalLinksVisible,
            AllowMessages = settings.AllowMessages,
            SkillSwapNotifications = settings.SkillSwapNotifications,
            ProjectNotifications = settings.ProjectNotifications,
            CareerNotifications = settings.CareerNotifications,
            MessageNotifications = settings.MessageNotifications
        };
    }

    public async Task SaveAsync(
        string userId, UserSettingsDto dto, CancellationToken ct = default)
    {
        if (dto.Theme is not ("light" or "dark" or "system"))
            throw new ArgumentException("Недопустимая тема.");
        await using var db = await factory.CreateDbContextAsync(ct);
        var settings = await db.UserSettings.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (settings is null)
        {
            settings = new UserSettings { UserId = userId };
            db.UserSettings.Add(settings);
        }
        settings.Theme = dto.Theme;
        settings.ProfileVisible = dto.ProfileVisible;
        settings.PortfolioVisible = dto.PortfolioVisible;
        settings.ProfessionalLinksVisible = dto.ProfessionalLinksVisible;
        settings.AllowMessages = dto.AllowMessages;
        settings.SkillSwapNotifications = dto.SkillSwapNotifications;
        settings.ProjectNotifications = dto.ProjectNotifications;
        settings.CareerNotifications = dto.CareerNotifications;
        settings.MessageNotifications = dto.MessageNotifications;
        settings.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<(string Id, string Name)>> GetBlockedUsersAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var blocks = await db.UserBlocks.AsNoTracking()
            .Include(x => x.Blocked).ThenInclude(x => x.Profile)
            .Where(x => x.BlockerId == userId).ToListAsync(ct);
        return blocks.Select(x =>
        {
            var p = x.Blocked.Profile;
            var name = string.Join(" ", new[] { p?.FirstName, p?.LastName }
                .Where(v => !string.IsNullOrWhiteSpace(v)));
            return (x.BlockedId, name.Length > 0 ? name : "Пользователь");
        }).ToList();
    }
}
