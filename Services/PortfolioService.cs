using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class PortfolioService(IDbContextFactory<ApplicationDbContext> factory) : IPortfolioService
{
    public async Task<IReadOnlyList<PortfolioItemDto>> GetMyItemsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var items = await db.PortfolioItems.AsNoTracking().Include(x => x.Skills).ThenInclude(x => x.Skill)
            .Where(x => x.UserId == userId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<PortfolioItemDto>> GetPublicItemsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var privacy = await db.UserSettings.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (privacy is not null && !privacy.PortfolioVisible) return [];
        var items = await db.PortfolioItems.AsNoTracking().Include(x => x.Skills).ThenInclude(x => x.Skill)
        .Where(x => x.UserId == userId && x.Visibility != PortfolioVisibility.Private && !x.IsHidden)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<PortfolioItemDto?> GetItemAsync(
        string viewerId, int itemId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await db.PortfolioItems.AsNoTracking().Include(x => x.Skills).ThenInclude(x => x.Skill)
            .FirstOrDefaultAsync(x => x.Id == itemId, ct);
        if (item is null) return null;
        if (item.IsHidden && item.UserId != viewerId) return null;
        if (item.UserId != viewerId &&
            item.Visibility == PortfolioVisibility.Private)
            return null;
        return ToDto(item);
    }

    public async Task<PortfolioItemDto> CreateAsync(
        string userId, CreatePortfolioItemDto dto, CancellationToken ct = default)
    {
        Validate(dto);
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await BuildItemAsync(db, userId, dto, ct);
        db.PortfolioItems.Add(item);
        await db.SaveChangesAsync(ct);
        await db.Entry(item).Collection(x => x.Skills).LoadAsync(ct);
        return await ReloadDtoAsync(db, item.Id, ct);
    }

    public async Task UpdateAsync(
        string userId, int itemId, UpdatePortfolioItemDto dto, CancellationToken ct = default)
    {
        Validate(dto);
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await db.PortfolioItems.Include(x => x.Skills)
            .FirstOrDefaultAsync(x => x.Id == itemId, ct)
            ?? throw new InvalidOperationException("Элемент портфолио не найден.");
        if (item.UserId != userId)
            throw new UnauthorizedAccessException("Нельзя редактировать чужое портфолио.");
        item.Title = dto.Title.Trim();
        item.ShortDescription = dto.ShortDescription?.Trim();
        item.FullDescription = dto.FullDescription?.Trim();
        item.Category = dto.Category?.Trim();
        item.RoleName = dto.RoleName?.Trim();
        item.Technologies = dto.Technologies?.Trim();
        item.AcquiredSkills = dto.AcquiredSkills?.Trim();
        item.StartAtUtc = dto.StartAtUtc;
        item.EndAtUtc = dto.EndAtUtc;
        item.Status = dto.Status;
        item.GitHubUrl = ValidUrl(dto.GitHubUrl);
        item.DemoUrl = ValidUrl(dto.DemoUrl);
        item.ImageUrl = ValidUrl(dto.ImageUrl);
        item.Results = dto.Results?.Trim();
        item.Visibility = dto.Visibility;
        item.Description = dto.ShortDescription?.Trim();
        item.Url = dto.DemoUrl is null ? item.Url : ValidUrl(dto.DemoUrl);
        db.PortfolioItemSkills.RemoveRange(item.Skills);
        await db.SaveChangesAsync(ct);
        await AddSkillsAsync(db, item.Id, dto.SkillIds, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(
        string userId, int itemId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await db.PortfolioItems.FirstOrDefaultAsync(x => x.Id == itemId, ct)
            ?? throw new InvalidOperationException("Элемент портфолио не найден.");
        if (item.UserId != userId)
            throw new UnauthorizedAccessException("Нельзя удалить чужое портфолио.");
        db.PortfolioItems.Remove(item);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<object>> GetCompletedTeamProjectsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var projects = await db.ProjectMembers.AsNoTracking()
            .Include(x => x.Project).Where(x =>
                x.UserId == userId && x.Project.Status == ProjectStatus.Completed)
            .Select(x => new
            {
                x.ProjectId,
                x.Project.Title,
                x.Project.Description,
                x.RoleName,
                x.Project.Category
            }).ToListAsync(ct);
        return projects.Cast<object>().ToList();
    }

    public async Task<PortfolioItemDto> ImportCompletedProjectAsync(
        string userId, int projectId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var member = await db.ProjectMembers.Include(x => x.Project)
            .FirstOrDefaultAsync(x => x.UserId == userId &&
                x.ProjectId == projectId && x.Project.Status == ProjectStatus.Completed, ct)
            ?? throw new UnauthorizedAccessException("Вы не участвовали в завершённом проекте.");
        if (await db.PortfolioItems.AnyAsync(x =>
            x.UserId == userId && x.SourceProjectId == projectId, ct))
            throw new InvalidOperationException("Проект уже добавлен в портфолио.");
        var item = new PortfolioItem
        {
            UserId = userId,
            Title = member.Project.Title,
            ShortDescription = member.Project.Description,
            Description = member.Project.Description,
            FullDescription = member.Project.FullDescription,
            Category = member.Project.Category,
            RoleName = member.RoleName,
            Status = PortfolioStatus.Completed,
            Visibility = PortfolioVisibility.Authenticated,
            IsImportedFromTeamFinder = true,
            SourceProjectId = projectId,
            EndAtUtc = member.Project.TargetEndUtc
        };
        db.PortfolioItems.Add(item);
        await db.SaveChangesAsync(ct);
        return await ReloadDtoAsync(db, item.Id, ct);
    }

    public async Task<PortfolioStatisticsDto> GetStatisticsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var items = db.PortfolioItems.Where(x => x.UserId == userId);
        var count = await items.CountAsync(ct);
        var publicCount = await items.CountAsync(x => x.Visibility == PortfolioVisibility.Public, ct);
        var completed = await items.CountAsync(x => x.Status == PortfolioStatus.Completed, ct);
        var imported = await items.CountAsync(x => x.IsImportedFromTeamFinder, ct);
        var profile = await db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        var skills = await db.UserSkills.CountAsync(x => x.UserId == userId && !x.IsWanted, ct);
        var completeness = Stage7Calculators.CalculatePortfolioCompleteness(
            count, profile is not null, skills, completed);
        return new PortfolioStatisticsDto(count, publicCount, completed, imported, completeness);
    }

    public async Task<ResumeDto> GetResumeAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var profile = await db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        var skillNames = await db.UserSkills.AsNoTracking().Include(x => x.Skill)
            .Where(x => x.UserId == userId && !x.IsWanted)
            .Select(x => x.Skill.Name).Distinct().ToListAsync(ct);
        var items = await GetMyItemsAsync(userId, ct);
        var links = new List<string>();
        if (!string.IsNullOrWhiteSpace(profile?.GitHubUrl)) links.Add(profile.GitHubUrl);
        if (!string.IsNullOrWhiteSpace(profile?.LinkedInUrl)) links.Add(profile.LinkedInUrl);
        if (!string.IsNullOrWhiteSpace(profile?.WebsiteUrl)) links.Add(profile.WebsiteUrl);
        var name = string.Join(" ", new[] { profile?.FirstName, profile?.LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
        return new ResumeDto(name.Length > 0 ? name : "Пользователь", profile?.Specialty,
            profile?.Description, profile?.University, profile?.Specialty,
            skillNames, string.IsNullOrWhiteSpace(profile?.WorkExperience) ? [] : [profile!.WorkExperience!],
            items, links);
    }

    private async Task<PortfolioItem> BuildItemAsync(
        ApplicationDbContext db, string userId, CreatePortfolioItemDto dto, CancellationToken ct)
    {
        var item = new PortfolioItem
        {
            UserId = userId,
            Title = dto.Title.Trim(),
            ShortDescription = dto.ShortDescription?.Trim(),
            Description = dto.ShortDescription?.Trim(),
            FullDescription = dto.FullDescription?.Trim(),
            Category = dto.Category?.Trim(),
            RoleName = dto.RoleName?.Trim(),
            Technologies = dto.Technologies?.Trim(),
            AcquiredSkills = dto.AcquiredSkills?.Trim(),
            StartAtUtc = dto.StartAtUtc,
            EndAtUtc = dto.EndAtUtc,
            Status = dto.Status,
            GitHubUrl = ValidUrl(dto.GitHubUrl),
            DemoUrl = ValidUrl(dto.DemoUrl),
            ImageUrl = ValidUrl(dto.ImageUrl),
            Url = ValidUrl(dto.DemoUrl),
            Results = dto.Results?.Trim(),
            Visibility = dto.Visibility
        };
        db.PortfolioItems.Add(item);
        await db.SaveChangesAsync(ct);
        await AddSkillsAsync(db, item.Id, dto.SkillIds, ct);
        await db.SaveChangesAsync(ct);
        return item;
    }

    private static async Task AddSkillsAsync(
        ApplicationDbContext db, int itemId, IReadOnlyCollection<int> skillIds, CancellationToken ct)
    {
        foreach (var skillId in skillIds.Distinct())
        {
            if (await db.Skills.AnyAsync(x => x.Id == skillId, ct))
                db.PortfolioItemSkills.Add(new PortfolioItemSkill { PortfolioItemId = itemId, SkillId = skillId });
        }
    }

    private async Task<PortfolioItemDto> ReloadDtoAsync(
        ApplicationDbContext db, int itemId, CancellationToken ct)
    {
        var item = await db.PortfolioItems.AsNoTracking().Include(x => x.Skills).ThenInclude(x => x.Skill)
            .FirstAsync(x => x.Id == itemId, ct);
        return ToDto(item);
    }

    private static PortfolioItemDto ToDto(PortfolioItem item) =>
        new(item.Id, item.Title, item.ShortDescription, item.FullDescription,
            item.Category, item.RoleName, item.Technologies, item.AcquiredSkills,
            item.GitHubUrl, item.DemoUrl, item.ImageUrl, item.Results,
            item.StartAtUtc, item.EndAtUtc, item.Status, item.Visibility,
            item.IsImportedFromTeamFinder, item.SourceProjectId,
            item.Skills.Select(x => x.Skill.Name).Distinct().ToList());

    private static void Validate(CreatePortfolioItemDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Trim().Length > 200)
            throw new ArgumentException("Название проекта должно содержать от 1 до 200 символов.");
        if (dto.EndAtUtc.HasValue && dto.StartAtUtc.HasValue && dto.EndAtUtc < dto.StartAtUtc)
            throw new ArgumentException("Дата завершения не может быть раньше даты начала.");
        ValidUrl(dto.GitHubUrl);
        ValidUrl(dto.DemoUrl);
        ValidUrl(dto.ImageUrl);
    }

    private static string? ValidUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            return uri.ToString();
        throw new ArgumentException("Ссылка должна начинаться с http:// или https://.");
    }
}
