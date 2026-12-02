using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class MatchingService : IMatchingService
{
    public SkillMatchDto Calculate(
        IReadOnlyCollection<int> currentWantedIds,
        IReadOnlyCollection<int> otherTeachingIds,
        IReadOnlyCollection<int> otherWantedIds,
        IReadOnlyCollection<int> currentTeachingIds,
        IReadOnlyDictionary<int, string> skillNames)
    {
        var uniqueCurrentWanted = currentWantedIds.Distinct().ToArray();
        var uniqueOtherWanted = otherWantedIds.Distinct().ToArray();
        var firstMatches = uniqueCurrentWanted.Length == 0
            ? []
            : uniqueCurrentWanted.Intersect(otherTeachingIds).Distinct().ToArray();

        var secondMatches = uniqueOtherWanted.Length == 0
            ? []
            : uniqueOtherWanted.Intersect(currentTeachingIds).Distinct().ToArray();

        var firstScore = uniqueCurrentWanted.Length == 0
            ? 0
            : (int)Math.Round(firstMatches.Length * 50d / uniqueCurrentWanted.Length);
        var secondScore = uniqueOtherWanted.Length == 0
            ? 0
            : (int)Math.Round(secondMatches.Length * 50d / uniqueOtherWanted.Length);

        var names = firstMatches.Concat(secondMatches).Distinct()
            .Select(id => skillNames.TryGetValue(id, out var name) ? name : id.ToString())
            .ToList();

        return new SkillMatchDto(
            Math.Clamp(firstScore + secondScore, 0, 100),
            firstScore,
            secondScore,
            names);
    }

    public ProjectMatchDto CalculateProjectMatch(
        IReadOnlyCollection<int> userSkillIds,
        IReadOnlyCollection<IReadOnlyCollection<int>> openRoleSkillIds,
        IReadOnlyDictionary<int, string> skillNames,
        IReadOnlyList<(int RoleId, string RoleName, IReadOnlyCollection<int> SkillIds)> roles)
    {
        if (roles.Count == 0)
            return new ProjectMatchDto(0, null, [], [], false);

        ProjectMatchDto? best = null;
        foreach (var role in roles)
        {
            var requirements = role.SkillIds.Distinct().ToArray();
            if (requirements.Length == 0)
            {
                var empty = new ProjectMatchDto(0, role.RoleName, [], [], false);
                if (best is null) best = empty;
                continue;
            }

            var matchedIds = requirements.Intersect(userSkillIds.Distinct()).Distinct().ToArray();
            var missingIds = requirements.Except(userSkillIds).Distinct().ToArray();
            var percentage = (int)Math.Round(matchedIds.Length * 100d / requirements.Length);
            var matched = matchedIds.Select(id => skillNames.TryGetValue(id, out var name) ? name : id.ToString()).ToList();
            var missing = missingIds.Select(id => skillNames.TryGetValue(id, out var name) ? name : id.ToString()).ToList();
            var candidate = new ProjectMatchDto(percentage, role.RoleName, matched, missing, true);
            if (best is null || candidate.Percentage > best.Percentage)
                best = candidate;
        }
        return best!;
    }

    public JobMatchDto CalculateJobMatch(
        IReadOnlyCollection<int> masteredSkillIds,
        IReadOnlyCollection<int> requiredSkillIds,
        IReadOnlyDictionary<int, string> skillNames,
        IReadOnlyCollection<string> availableProjects)
    {
        var requirements = requiredSkillIds.Distinct().ToArray();
        if (requirements.Length == 0)
            return new JobMatchDto(0, [], [], [], [], false);

        var mastered = masteredSkillIds.Distinct().ToHashSet();
        var matched = requirements.Where(mastered.Contains).Distinct().ToArray();
        var missing = requirements.Where(id => !mastered.Contains(id)).Distinct().ToArray();
        var percentage = (int)Math.Round(matched.Length * 100d / requirements.Length);
        var matchedNames = matched.Select(id => skillNames.TryGetValue(id, out var name) ? name : id.ToString()).ToList();
        var missingNames = missing.Select(id => skillNames.TryGetValue(id, out var name) ? name : id.ToString()).ToList();
        var skillSwapSuggestions = missingNames.Select(name => $"SkillSwap: найти партнёра для изучения «{name}»").ToList();
        return new JobMatchDto(percentage, matchedNames, missingNames, skillSwapSuggestions,
            availableProjects.ToList(), true);
    }
}
