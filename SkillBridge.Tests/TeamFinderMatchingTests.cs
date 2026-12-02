using SkillBridge.Services;

namespace SkillBridge.Tests;

public class TeamFinderMatchingTests
{
    private readonly MatchingService _matching = new();
    private readonly Dictionary<int, string> _names = new()
    {
        [1] = "C#", [2] = "Figma", [3] = "SQL"
    };

    [Fact]
    public void Full_role_match_is_100_percent()
    {
        var result = _matching.CalculateProjectMatch([1, 2, 3],
            [[1, 2]], _names, [(10, "Developer", [1, 2])]);
        Assert.Equal(100, result.Percentage);
        Assert.Equal("Developer", result.RecommendedRole);
        Assert.True(result.HasEnoughData);
    }

    [Fact]
    public void Partial_role_match_is_calculated()
    {
        var result = _matching.CalculateProjectMatch([1],
            [[1, 2, 3]], _names, [(10, "Developer", [1, 2, 3])]);
        Assert.Equal(33, result.Percentage);
        Assert.Single(result.MatchedSkills);
        Assert.Equal(2, result.MissingSkills.Count);
    }

    [Fact]
    public void No_match_is_zero()
    {
        var result = _matching.CalculateProjectMatch([3],
            [[1, 2]], _names, [(10, "Designer", [1, 2])]);
        Assert.Equal(0, result.Percentage);
    }

    [Fact]
    public void Empty_requirements_have_no_score()
    {
        var result = _matching.CalculateProjectMatch([1],
            [[]], _names, [(10, "General", [])]);
        Assert.False(result.HasEnoughData);
        Assert.Equal(0, result.Percentage);
    }

    [Fact]
    public void Repeated_requirements_are_not_double_counted()
    {
        var result = _matching.CalculateProjectMatch([1],
            [[1, 1]], _names, [(10, "Developer", [1, 1])]);
        Assert.Equal(100, result.Percentage);
        Assert.Single(result.MatchedSkills);
    }

    [Fact]
    public void Best_open_role_is_recommended()
    {
        var result = _matching.CalculateProjectMatch([1, 2],
            [[1], [1, 2, 3]], _names,
            [(10, "Low", [1]), (11, "Best", [1, 2, 3])]);
        Assert.Equal("Low", result.RecommendedRole);
        Assert.Equal(100, result.Percentage);
    }
}
