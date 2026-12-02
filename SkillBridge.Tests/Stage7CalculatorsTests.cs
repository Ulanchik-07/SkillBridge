using SkillBridge.Models;
using SkillBridge.Services;

namespace SkillBridge.Tests;

public class Stage7CalculatorsTests
{
    [Theory]
    [InlineData(new int[] { 1, 2 }, new int[] { 1, 2 }, 100)]
    [InlineData(new int[] { 1, 2 }, new int[] { 1 }, 50)]
    [InlineData(new int[] { 1, 2 }, new int[] { 3 }, 0)]
    [InlineData(new int[] { }, new int[] { 1 }, 0)]
    [InlineData(new int[] { 1, 1, 2 }, new int[] { 1, 2 }, 100)]
    public void Skill_gap_percentage_is_calculated(
        int[] required, int[] mastered, int expected)
    {
        Assert.Equal(expected, Stage7Calculators.CalculateSkillGapPercentage(required, mastered));
    }

    [Fact]
    public void Roadmap_progress_counts_completed_steps()
    {
        var statuses = new[]
        {
            RoadmapStepStatus.Completed,
            RoadmapStepStatus.Completed,
            RoadmapStepStatus.NotStarted,
            RoadmapStepStatus.InProgress
        };
        Assert.Equal(50, Stage7Calculators.CalculateRoadmapProgress(statuses));
    }

    [Theory]
    [InlineData(0,false,0,0,0)]
    [InlineData(1,true,1,1,100)]
    [InlineData(1,true,0,0,50)]
    [InlineData(1,false,1,1,75)]
    public void Portfolio_completeness_is_bounded(
        int items, bool profile, int skills, int completed, int expected)
    {
        Assert.Equal(expected, Stage7Calculators.CalculatePortfolioCompleteness(
            items, profile, skills, completed));
    }
}
