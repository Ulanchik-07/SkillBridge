using SkillBridge.Models;

namespace SkillBridge.DTOs;

public sealed record PortfolioItemDto(int Id, string Title, string? ShortDescription,
    string? FullDescription, string? Category, string? RoleName, string? Technologies,
    string? AcquiredSkills, string? GitHubUrl, string? DemoUrl, string? ImageUrl,
    string? Results, DateTime? StartAtUtc, DateTime? EndAtUtc, PortfolioStatus Status,
    PortfolioVisibility Visibility, bool IsImportedFromTeamFinder, int? SourceProjectId,
    IReadOnlyList<string> SkillNames);

public class CreatePortfolioItemDto
{
    public string Title { get; set; } = "";
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Category { get; set; }
    public string? RoleName { get; set; }
    public string? Technologies { get; set; }
    public string? AcquiredSkills { get; set; }
    public DateTime? StartAtUtc { get; set; }
    public DateTime? EndAtUtc { get; set; }
    public PortfolioStatus Status { get; set; } = PortfolioStatus.Completed;
    public string? GitHubUrl { get; set; }
    public string? DemoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public string? Results { get; set; }
    public PortfolioVisibility Visibility { get; set; } = PortfolioVisibility.Authenticated;
    public List<int> SkillIds { get; set; } = [];
}

public sealed class UpdatePortfolioItemDto : CreatePortfolioItemDto { }

public sealed record PortfolioStatisticsDto(int ProjectCount, int PublicCount,
    int CompletedCount, int ImportedCount, int PortfolioCompleteness);

public sealed record ResumeDto(string Name, string? ProfessionalDirection,
    string? Description, string? University, string? Specialty, IReadOnlyList<string> Skills,
    IReadOnlyList<string> WorkExperience, IReadOnlyList<PortfolioItemDto> Projects,
    IReadOnlyList<string> ContactLinks);

public sealed record CareerGoalDto(int Id, string Name, int? SourceJobId,
    IReadOnlyList<int> RequiredSkillIds);

public sealed record SkillGapDto(int RequiredCount, int MatchedCount, int Percentage,
    IReadOnlyList<string> MatchedSkills, IReadOnlyList<string> MissingSkills,
    IReadOnlyList<string> SkillSwapSuggestions, bool HasEnoughData);

public sealed record RoadmapStepDto(int Id, int Order, string Title, string? Description,
    RoadmapStepStatus Status, bool IsVerifiedByPlatform);

public sealed record CareerRoadmapDto(int GoalId, string GoalName, int Progress,
    IReadOnlyList<RoadmapStepDto> Steps);

public sealed record SmartMatchDto(CareerGoalDto? Goal, SkillGapDto Gap,
    IReadOnlyList<SkillSwapUserDto> Partners, IReadOnlyList<ProjectDto> Projects,
    IReadOnlyList<JobDto> Jobs);
