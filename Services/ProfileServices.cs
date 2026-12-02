using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class UserProfileService(IDbContextFactory<ApplicationDbContext> factory) : IUserProfileService
{
    public async Task<ProfileDto?> GetProfileAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var profile = await db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        return profile is null ? null : ToDto(profile);
    }

    public async Task SaveProfileAsync(string userId, ProfileDto profile, CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(userId);
        if (profile.StudyCourse is < 1 or > 6) throw new ArgumentException("Курс должен быть от 1 до 6.");
        await using var db = await factory.CreateDbContextAsync(ct);
        var entity = await db.UserProfiles.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (entity is null)
        {
            entity = new UserProfile { UserId = userId };
            db.UserProfiles.Add(entity);
        }
        entity.FirstName = Trim(profile.FirstName, 100);
        entity.LastName = Trim(profile.LastName, 100);
        entity.City = Trim(profile.City, 100);
        entity.University = Trim(profile.University, 150);
        entity.Specialty = Trim(profile.Specialty, 150);
        entity.StudyCourse = profile.StudyCourse;
        entity.Description = Trim(profile.Description, 2000);
        entity.WorkExperience = Trim(profile.WorkExperience, 4000);
        entity.GitHubUrl = ValidUrl(profile.GitHubUrl);
        entity.LinkedInUrl = ValidUrl(profile.LinkedInUrl);
        entity.WebsiteUrl = ValidUrl(profile.WebsiteUrl);
        entity.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<UserSkillDto>> GetSkillsAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.UserSkills.AsNoTracking().Include(x => x.Skill)
            .Where(x => x.UserId == userId)
            .Select(x => new UserSkillDto(x.SkillId, x.Skill.Name, x.Skill.Category, x.Level, x.IsWanted))
            .ToListAsync(ct);
    }

    public async Task AddSkillAsync(string userId, int skillId, SkillLevel level, bool isWanted, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        if (!await db.Skills.AnyAsync(x => x.Id == skillId, ct)) throw new InvalidOperationException("Навык не найден.");
        if (await db.UserSkills.AnyAsync(x => x.UserId == userId && x.SkillId == skillId && x.IsWanted == isWanted, ct))
            throw new InvalidOperationException("Этот навык уже добавлен.");
        db.UserSkills.Add(new UserSkill { UserId = userId, SkillId = skillId, Level = level, IsWanted = isWanted });
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveSkillAsync(string userId, int skillId, bool isWanted, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await db.UserSkills.FirstOrDefaultAsync(x => x.UserId == userId && x.SkillId == skillId && x.IsWanted == isWanted, ct);
        if (item is not null) db.UserSkills.Remove(item);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<InterestDto>> GetInterestsAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.UserInterests.AsNoTracking().Where(x => x.UserId == userId)
            .Select(x => new InterestDto(x.Id, x.Name)).ToListAsync(ct);
    }

    public async Task AddInterestAsync(string userId, string name, CancellationToken ct = default)
    {
        var value = name?.Trim();
        if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Введите название интереса.");
        await using var db = await factory.CreateDbContextAsync(ct);
        if (await db.UserInterests.AnyAsync(x => x.UserId == userId && x.Name == value, ct))
            throw new InvalidOperationException("Этот интерес уже добавлен.");
        db.UserInterests.Add(new UserInterest { UserId = userId, Name = value[..Math.Min(value.Length, 100)] });
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveInterestAsync(string userId, int interestId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var item = await db.UserInterests.FirstOrDefaultAsync(x => x.UserId == userId && x.Id == interestId, ct);
        if (item is not null) db.UserInterests.Remove(item);
        await db.SaveChangesAsync(ct);
    }

    public int CalculateProfileCompleteness(ProfileDto profile, IReadOnlyCollection<UserSkillDto> skills, IReadOnlyCollection<InterestDto> interests)
    {
        var fields = new[] {
            profile.FirstName, profile.LastName, profile.City, profile.University, profile.Specialty,
            profile.StudyCourse?.ToString(), profile.Description, profile.WorkExperience,
            profile.GitHubUrl, profile.LinkedInUrl
        };
        var completeness = fields.Count(x => !string.IsNullOrWhiteSpace(x)) * 7;
        if (skills.Any(x => !x.IsWanted)) completeness += 15;
        if (skills.Any(x => x.IsWanted)) completeness += 10;
        if (interests.Count > 0) completeness += 5;
        return Math.Clamp(completeness, 0, 100);
    }

    private static ProfileDto ToDto(UserProfile p) => new()
    {
        FirstName = p.FirstName,
        LastName = p.LastName,
        City = p.City,
        University = p.University,
        Specialty = p.Specialty,
        StudyCourse = p.StudyCourse,
        Description = p.Description,
        WorkExperience = p.WorkExperience,
        GitHubUrl = p.GitHubUrl,
        LinkedInUrl = p.LinkedInUrl,
        WebsiteUrl = p.WebsiteUrl
    };
    private static string? Trim(string? value, int max) => string.IsNullOrWhiteSpace(value) ? null : value.Trim()[..Math.Min(value.Trim().Length, max)];
    private static string? ValidUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri.ToString() : throw new ArgumentException("Ссылка должна начинаться с http:// или https://.");
    }
}

public sealed class SkillService(IDbContextFactory<ApplicationDbContext> factory) : ISkillService
{
    public async Task<IReadOnlyList<Skill>> GetCatalogAsync(CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.Skills.AsNoTracking().OrderBy(x => x.Category).ThenBy(x => x.Name).ToListAsync(ct);
    }
}

public sealed class DashboardService(IDbContextFactory<ApplicationDbContext> factory, IUserProfileService profiles) : IDashboardService
{
    public async Task<DashboardDto> GetAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var user = await db.Users.AsNoTracking().FirstAsync(x => x.Id == userId, ct);
        var profile = await profiles.GetProfileAsync(userId, ct) ?? new ProfileDto();
        var skills = await profiles.GetSkillsAsync(userId, ct);
        var interests = await profiles.GetInterestsAsync(userId, ct);
        return new DashboardDto(
            string.Join(" ", new[] { profile.FirstName, profile.LastName }.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!)) is { Length: > 0 } name ? name : (user.Email ?? "Пользователь"),
            profiles.CalculateProfileCompleteness(profile, skills, interests),
            skills.Count(x => !x.IsWanted),
            await db.ProjectMembers.CountAsync(x => x.UserId == userId, ct),
            await db.JobApplications.CountAsync(x => x.ApplicantId == userId, ct),
            await db.SkillExchangeRequests.CountAsync(x => (x.SenderId == userId || x.ReceiverId == userId) && x.Status == RequestStatus.Pending, ct),
            await db.SkillExchangeRequests.CountAsync(x => (x.SenderId == userId || x.ReceiverId == userId) && x.Status == RequestStatus.Accepted, ct),
            await db.SkillExchangeRequests.CountAsync(x => (x.SenderId == userId || x.ReceiverId == userId) && x.Status == RequestStatus.Completed, ct));
    }
}
