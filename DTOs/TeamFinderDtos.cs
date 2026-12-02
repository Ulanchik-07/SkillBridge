using SkillBridge.Models;

namespace SkillBridge.DTOs;

public sealed record ProjectRoleDto(int Id, string Name, string? Description, string? RequiredSkills,
    SkillLevel RequiredLevel, int Slots);

public sealed record ProjectMemberDto(string UserId, string DisplayName, string RoleName, DateTime JoinedAtUtc);

public sealed record ProjectMatchDto(int Percentage, string? RecommendedRole,
    IReadOnlyList<string> MatchedSkills, IReadOnlyList<string> MissingSkills, bool HasEnoughData);

public sealed record ProjectDto(int Id, string Title, string ShortDescription, string Category,
    ProjectStatus Status, WorkFormat WorkFormat, string? City, int MemberCount, int MaxMembers,
    int OpenSlots, DateTime CreatedAtUtc, string OwnerName, bool IsDemo,
    IReadOnlyList<ProjectRoleDto> Roles, ProjectMatchDto Match);

public sealed record ProjectDetailsDto(int Id, string Title, string ShortDescription, string? FullDescription,
    string? Goal, string Category, ProjectStatus Status, WorkFormat WorkFormat, string? City,
    int MemberCount, int MaxMembers, DateTime? TargetEndUtc, string? GithubUrl, string? ExternalUrl,
    DateTime CreatedAtUtc, string OwnerId, string OwnerName, bool IsDemo,
    IReadOnlyList<ProjectRoleDto> Roles, IReadOnlyList<ProjectMemberDto> Members,
    ProjectMatchDto Match);

public sealed class CreateProjectDto
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string? FullDescription { get; set; }
    public string? Goal { get; set; }
    public string Category { get; set; } = "IT";
    public WorkFormat WorkFormat { get; set; } = WorkFormat.Online;
    public string? City { get; set; }
    public int MaxMembers { get; set; } = 10;
    public DateTime? TargetEndUtc { get; set; }
    public string? GithubUrl { get; set; }
    public string? ExternalUrl { get; set; }
    public List<CreateProjectRoleDto> Roles { get; set; } = [];
}

public sealed class UpdateProjectDto
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string? FullDescription { get; set; }
    public string? Goal { get; set; }
    public string Category { get; set; } = "IT";
    public WorkFormat WorkFormat { get; set; } = WorkFormat.Online;
    public string? City { get; set; }
    public int MaxMembers { get; set; } = 10;
    public DateTime? TargetEndUtc { get; set; }
    public string? GithubUrl { get; set; }
    public string? ExternalUrl { get; set; }
}

public sealed class CreateProjectRoleDto
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string? RequiredSkills { get; set; }
    public SkillLevel RequiredLevel { get; set; } = SkillLevel.Beginner;
    public int Slots { get; set; } = 1;
}

public sealed class ProjectFilterDto
{
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string? City { get; set; }
    public WorkFormat? WorkFormat { get; set; }
    public ProjectStatus? Status { get; set; }
    public string? RequiredSkill { get; set; }
    public bool OnlyWithOpenSlots { get; set; }
    public int MinimumMatch { get; set; }
    public string SortBy { get; set; } = "recent";
}

public sealed class CreateProjectApplicationDto
{
    public int ProjectRoleId { get; set; }
    public string? Message { get; set; }
    public string? Motivation { get; set; }
    public string? Experience { get; set; }
    public string? PortfolioUrl { get; set; }
}

public sealed record ProjectApplicationDto(int Id, int ProjectId, string ProjectTitle, string ApplicantId,
    string ApplicantName, int? ProjectRoleId, string? ProjectRoleName, string? Motivation,
    string? Experience, string? PortfolioUrl, string? Message, ApplicationStatus Status,
    ProjectMatchDto Match, DateTime CreatedAtUtc);

public sealed record TeamFinderStatisticsDto(int AvailableProjects, int MyTeams,
    int ActiveApplications, int CompletedProjects);
