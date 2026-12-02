using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class SmartMatchService(
    IDbContextFactory<ApplicationDbContext> factory,
    ISkillSwapService skillSwap,
    ITeamFinderService teamFinder,
    ICareerHubService careerHub) : ISmartMatchService
{
    private static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> GoalCatalog =
        new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["C# Developer"] = ["C#", "SQL", "Git", "ASP.NET Core"],
            ["Backend Developer"] = ["C#", "SQL", "Git", "ASP.NET Core"],
            ["Frontend Developer"] = ["HTML", "CSS", "JavaScript", "Git"],
            ["Full-Stack Developer"] = ["C#", "SQL", "Git", "ASP.NET Core", "HTML", "CSS", "JavaScript"],
            ["UI/UX Designer"] = ["Figma", "UI/UX Design", "Graphic Design"],
            ["Data Analyst"] = ["SQL", "Python", "Excel"],
            ["Cybersecurity Specialist"] = ["Networking", "Linux", "Python"],
            ["Project Manager"] = ["Project Management", "Marketing", "English"],
            ["Marketing Specialist"] = ["Marketing", "SMM", "English"]
        };

    public async Task<IReadOnlyList<CareerGoalDto>> GetGoalsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var goals = await db.CareerGoals.AsNoTracking()
            .Include(x => x.RequiredSkills).Where(x => x.UserId == userId).ToListAsync(ct);
        return goals.Select(x => new CareerGoalDto(x.Id, x.Name, x.SourceJobId,
            x.RequiredSkills.Select(y => y.SkillId).Distinct().ToList())).ToList();
    }

    public async Task<CareerGoalDto> SetGoalAsync(
        string userId, string name, int? sourceJobId,
        IReadOnlyCollection<int>? requiredSkillIds = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Укажите карьерную цель.");
        await using var db = await factory.CreateDbContextAsync(ct);
        var goal = await db.CareerGoals.Include(x => x.RequiredSkills)
            .FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (goal is null)
        {
            goal = new CareerGoal { UserId = userId };
            db.CareerGoals.Add(goal);
        }

        goal.Name = name.Trim();
        goal.SourceJobId = sourceJobId;
        if (sourceJobId.HasValue)
        {
            var job = await db.Jobs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == sourceJobId.Value, ct)
                ?? throw new InvalidOperationException("Вакансия не найдена.");
            var names = (job.RequiredSkills ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            requiredSkillIds = await db.Skills.Where(x => names.Contains(x.Name)).Select(x => x.Id).Distinct().ToListAsync(ct);
        }
        else if (requiredSkillIds is null &&
            GoalCatalog.TryGetValue(goal.Name, out var catalogNames))
        {
            requiredSkillIds = await db.Skills.Where(x => catalogNames.Contains(x.Name))
                .Select(x => x.Id).Distinct().ToListAsync(ct);
        }

        db.CareerGoalSkills.RemoveRange(goal.RequiredSkills);
        goal.RequiredSkills.Clear();
        await db.SaveChangesAsync(ct);
        foreach (var skillId in (requiredSkillIds ?? []).Distinct())
        {
            if (await db.Skills.AnyAsync(x => x.Id == skillId, ct))
                db.CareerGoalSkills.Add(new CareerGoalSkill { CareerGoalId = goal.Id, SkillId = skillId });
        }

        var roadmapSteps = await db.RoadmapSteps.Where(x => x.CareerGoalId == goal.Id).ToListAsync(ct);
        if (roadmapSteps.Count == 0)
        {
            var steps = new[] { "Выбрать карьерную цель", "Определить недостающие навыки",
                "Найти партнёра для обучения", "Найти проект для получения опыта",
                "Пополнить портфолио", "Найти подходящую вакансию", "Отправить отклик" };
            for (var i = 0; i < steps.Length; i++)
                db.RoadmapSteps.Add(new RoadmapStep
                {
                    CareerGoalId = goal.Id,
                    Order = i + 1,
                    Title = steps[i],
                    Status = i == 0 ? RoadmapStepStatus.Completed : RoadmapStepStatus.NotStarted,
                    IsVerifiedByPlatform = i == 0
                });
        }
        goal.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        var ids = await db.CareerGoalSkills.Where(x => x.CareerGoalId == goal.Id)
            .Select(x => x.SkillId).ToListAsync(ct);
        return new CareerGoalDto(goal.Id, goal.Name, goal.SourceJobId, ids);
    }

    public async Task DeleteGoalAsync(
        string userId, int goalId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var goal = await db.CareerGoals.FirstOrDefaultAsync(x => x.Id == goalId, ct)
            ?? throw new InvalidOperationException("Карьерная цель не найдена.");
        if (goal.UserId != userId)
            throw new UnauthorizedAccessException("Нельзя удалить чужую карьерную цель.");
        db.CareerGoals.Remove(goal);
        await db.SaveChangesAsync(ct);
    }

    public async Task<SkillGapDto> AnalyzeGapAsync(
        string userId, int? goalId = null, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var goal = goalId.HasValue
            ? await db.CareerGoals.Include(x => x.RequiredSkills).FirstOrDefaultAsync(x => x.Id == goalId.Value && x.UserId == userId, ct)
            : await db.CareerGoals.Include(x => x.RequiredSkills).FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (goal is null)
            return new SkillGapDto(0, 0, 0, [], [], [], false);

        var requiredIds = goal.RequiredSkills.Select(x => x.SkillId).Distinct().ToList();
        if (requiredIds.Count == 0)
            return new SkillGapDto(0, 0, 0, [], [], [], false);
        var masteredIds = await db.UserSkills.Where(x => x.UserId == userId && !x.IsWanted)
            .Select(x => x.SkillId).Distinct().ToListAsync(ct);
        var names = await db.Skills.Where(x => requiredIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var matchedIds = requiredIds.Intersect(masteredIds).Distinct().ToList();
        var missingIds = requiredIds.Except(masteredIds).Distinct().ToList();
        var percentage = Stage7Calculators.CalculateSkillGapPercentage(requiredIds, masteredIds);
        var matched = matchedIds.Select(x => names[x]).ToList();
        var missing = missingIds.Select(x => names[x]).ToList();
        var suggestions = missing.Select(x => $"SkillSwap: найти партнёра для изучения «{x}»").ToList();
        return new SkillGapDto(requiredIds.Count, matchedIds.Count, percentage,
            matched, missing, suggestions, true);
    }

    public async Task<SmartMatchDto> GetSmartMatchAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var goal = (await GetGoalsAsync(userId, ct)).FirstOrDefault();
        var gap = await AnalyzeGapAsync(userId, goal?.Id, ct);
        var partners = await skillSwap.GetRecommendationsAsync(userId, 3, ct);
        var projects = await teamFinder.GetProjectsAsync(userId,
            new ProjectFilterDto { SortBy = "match", OnlyWithOpenSlots = true }, ct);
        var jobs = await careerHub.GetRecommendationsAsync(userId, 3, ct);
        return new SmartMatchDto(goal, gap, partners, projects.Take(3).ToList(), jobs);
    }
}
