using SkillBridge.Services;

namespace SkillBridge.Tests;

public class MatchingServiceTests
{
    private readonly MatchingService _service = new();
    private readonly Dictionary<int, string> _names = new()
    {
        [1] = "C#", [2] = "Английский", [3] = "Figma"
    };

    [Fact]
    public void Full_mutual_match_is_100_percent()
    {
        var result = _service.Calculate([1, 2], [1, 2], [1, 2], [1, 2], _names);
        Assert.Equal(100, result.TotalScore);
        Assert.Equal(50, result.FirstDirectionScore);
        Assert.Equal(50, result.SecondDirectionScore);
        Assert.Equal(2, result.MatchedSkillNames.Count);
    }

    [Fact]
    public void Partial_match_is_calculated_by_each_direction()
    {
        var result = _service.Calculate([1, 2], [1], [2, 3], [2], _names);
        Assert.Equal(50, result.TotalScore);
        Assert.Equal(25, result.FirstDirectionScore);
        Assert.Equal(25, result.SecondDirectionScore);
    }

    [Fact]
    public void One_sided_match_has_only_50_percent()
    {
        var result = _service.Calculate([1], [1], [3], [2], _names);
        Assert.Equal(50, result.TotalScore);
        Assert.Equal(50, result.FirstDirectionScore);
        Assert.Equal(0, result.SecondDirectionScore);
    }

    [Fact]
    public void No_match_is_zero()
    {
        var result = _service.Calculate([1], [3], [3], [2], _names);
        Assert.Equal(0, result.TotalScore);
    }

    [Fact]
    public void Empty_wanted_skills_return_zero()
    {
        var result = _service.Calculate([], [1], [], [1], _names);
        Assert.Equal(0, result.TotalScore);
    }

    [Fact]
    public void Duplicate_matches_are_not_repeated()
    {
        var result = _service.Calculate([1, 1], [1], [1], [1], _names);
        Assert.Equal(100, result.TotalScore);
        Assert.Single(result.MatchedSkillNames);
    }
}
