using SkillBridge.Models;

namespace SkillBridge.Services;

public static class Stage7Calculators
{
    public static int CalculateSkillGapPercentage(IReadOnlyCollection<int> requiredIds,
        IReadOnlyCollection<int> masteredIds)
    {
        var required = requiredIds.Distinct().ToArray();
        if (required.Length == 0) return 0;
        var matched = required.Intersect(masteredIds.Distinct()).Distinct().Count();
        return (int)Math.Round(matched * 100d / required.Length);
    }

    public static int CalculateRoadmapProgress(IReadOnlyCollection<RoadmapStepStatus> statuses)
    {
        if (statuses.Count == 0) return 0;
        return (int)Math.Round(statuses.Count(x => x == RoadmapStepStatus.Completed) * 100d / statuses.Count);
    }

    public static int CalculatePortfolioCompleteness(
        int itemCount, bool hasProfile, int masteredSkillCount, int completedItemCount)
    {
        var score = itemCount > 0 ? 25 : 0;
        if (hasProfile) score += 25;
        if (masteredSkillCount > 0) score += 25;
        if (completedItemCount > 0) score += 25;
        return Math.Clamp(score, 0, 100);
    }
}
