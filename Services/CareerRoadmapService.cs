using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class CareerRoadmapService(IDbContextFactory<ApplicationDbContext> factory) : ICareerRoadmapService
{
    public async Task<CareerRoadmapDto?> GetAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var goal = await db.CareerGoals.Include(x => x.RoadmapSteps)
            .FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (goal is null) return null;
        var steps = goal.RoadmapSteps.OrderBy(x => x.Order).ToList();
        var progress = Stage7Calculators.CalculateRoadmapProgress(
            steps.Select(x => x.Status).ToList());
        return new CareerRoadmapDto(goal.Id, goal.Name, progress,
            steps.Select(x => new RoadmapStepDto(x.Id, x.Order, x.Title, x.Description,
                x.Status, x.IsVerifiedByPlatform)).ToList());
    }

    public async Task UpdateStepAsync(
        string userId, int stepId, RoadmapStepStatus status, bool manual, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var step = await db.RoadmapSteps.Include(x => x.CareerGoal)
            .FirstOrDefaultAsync(x => x.Id == stepId, ct)
            ?? throw new InvalidOperationException("Шаг дорожной карты не найден.");
        if (step.CareerGoal.UserId != userId)
            throw new UnauthorizedAccessException("Нельзя изменять чужую дорожную карту.");
        if (status == RoadmapStepStatus.Completed && !manual)
            throw new InvalidOperationException("Только подтверждённые действия платформы могут завершаться автоматически.");
        step.Status = status;
        step.IsVerifiedByPlatform = status == RoadmapStepStatus.Completed && !manual;
        step.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }
}
