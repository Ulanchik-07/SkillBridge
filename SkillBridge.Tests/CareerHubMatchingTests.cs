using SkillBridge.Services;

namespace SkillBridge.Tests;

public class CareerHubMatchingTests
{
    private readonly MatchingService _matching = new();
    private readonly Dictionary<int,string> _names = new() { [1]="C#", [2]="SQL", [3]="English" };

    [Fact]
    public void Full_job_match_is_100()
    {
        var result = _matching.CalculateJobMatch([1,2], [1,2], _names, ["Project"]);
        Assert.Equal(100, result.Percentage);
        Assert.True(result.HasEnoughData);
    }

    [Fact]
    public void Partial_job_match_shows_missing_skill()
    {
        var result = _matching.CalculateJobMatch([1], [1,2], _names, ["Project"]);
        Assert.Equal(50, result.Percentage);
        Assert.Single(result.MatchedSkills);
        Assert.Single(result.MissingSkills);
    }

    [Fact]
    public void Empty_requirements_return_no_data()
    {
        var result = _matching.CalculateJobMatch([1], [], _names, ["Project"]);
        Assert.False(result.HasEnoughData);
        Assert.Equal(0, result.Percentage);
    }

    [Fact]
    public void Wanted_only_skill_is_not_considered_mastered()
    {
        var result = _matching.CalculateJobMatch([1], [1,3], _names, []);
        Assert.Equal(50, result.Percentage);
    }

    [Fact]
    public void Duplicate_requirements_are_not_double_counted()
    {
        var result = _matching.CalculateJobMatch([1], [1,1], _names, []);
        Assert.Equal(100, result.Percentage);
        Assert.Single(result.MatchedSkills);
    }
}
