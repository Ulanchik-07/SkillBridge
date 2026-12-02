using SkillBridge.Models;

namespace SkillBridge.DTOs;

public sealed record JobMatchDto(int Percentage, IReadOnlyList<string> MatchedSkills,
    IReadOnlyList<string> MissingSkills, IReadOnlyList<string> SkillSwapSuggestions,
    IReadOnlyList<string> TeamFinderProjects, bool HasEnoughData);

public sealed record JobDto(int Id, string Title, string CompanyName, string City,
    JobWorkFormat WorkFormat, JobEmploymentType EmploymentType, JobExperienceLevel ExperienceLevel,
    decimal? SalaryFrom, decimal? SalaryTo, string Description, string? RequiredSkills,
    DateTime CreatedAtUtc, DateTime? ApplicationDeadlineUtc, bool IsDemo, bool IsSaved,
    JobMatchDto Match);

public sealed record JobDetailsDto(int Id, string Title, string CompanyName, string City,
    JobWorkFormat WorkFormat, JobEmploymentType EmploymentType, JobExperienceLevel ExperienceLevel,
    decimal? SalaryFrom, decimal? SalaryTo, string? Schedule, bool FlexibleSchedule,
    string Description, string? FullDescription, string? Responsibilities, string? Requirements,
    string? Conditions, string? RequiredSkills, DateTime CreatedAtUtc,
    DateTime? ApplicationDeadlineUtc, bool IsDemo, bool IsSaved, JobMatchDto Match);

public class CreateJobDto
{
    public string Title { get; set; } = "";
    public string CompanyName { get; set; } = "";
    public JobCategory Category { get; set; } = JobCategory.IT;
    public string City { get; set; } = "";
    public JobWorkFormat WorkFormat { get; set; } = JobWorkFormat.Office;
    public JobEmploymentType EmploymentType { get; set; } = JobEmploymentType.FullTime;
    public JobExperienceLevel ExperienceLevel { get; set; } = JobExperienceLevel.NoExperience;
    public decimal? SalaryFrom { get; set; }
    public decimal? SalaryTo { get; set; }
    public string? Schedule { get; set; }
    public bool FlexibleSchedule { get; set; }
    public string Description { get; set; } = "";
    public string? FullDescription { get; set; }
    public string? Responsibilities { get; set; }
    public string? Requirements { get; set; }
    public string? Conditions { get; set; }
    public string? RequiredSkills { get; set; }
    public DateTime? ApplicationDeadlineUtc { get; set; }
}

public sealed class UpdateJobDto : CreateJobDto
{
}

public sealed class JobFilterDto
{
    public string? Search { get; set; }
    public string? City { get; set; }
    public JobCategory? Category { get; set; }
    public JobWorkFormat? WorkFormat { get; set; }
    public JobEmploymentType? EmploymentType { get; set; }
    public JobExperienceLevel? ExperienceLevel { get; set; }
    public decimal? SalaryFrom { get; set; }
    public decimal? SalaryTo { get; set; }
    public string? RequiredSkill { get; set; }
    public bool FlexibleSchedule { get; set; }
    public bool NoExperience { get; set; }
    public int MinimumMatch { get; set; }
    public string SortBy { get; set; } = "recent";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public sealed class CreateJobApplicationDto
{
    public string? About { get; set; }
    public string? CoverLetter { get; set; }
    public string? Experience { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? GitHubUrl { get; set; }
    public string? PreferredContact { get; set; }
}

public sealed record JobApplicationDto(int Id, int JobId, string JobTitle, string ApplicantId,
    string ApplicantName, string? University, string? Specialty, string? CoverLetter,
    string? About, string? Experience, string? PortfolioUrl, string? GitHubUrl,
    string? PreferredContact, JobApplicationStatus Status, JobMatchDto Match,
    DateTime CreatedAtUtc);

public sealed record CareerHubStatisticsDto(int AllApplications, int ActiveApplications,
    int InterviewApplications, int SavedJobs);

public sealed record EmployerStatisticsDto(int TotalJobs, int ActiveJobs, int ClosedJobs,
    int TotalApplications, int NewApplications, int InterviewApplications, int AcceptedApplications);

public sealed class EmployerProfileDto
{
    public string CompanyName { get; set; } = "";
    public string? LogoInitials { get; set; }
    public string? Description { get; set; }
    public string? Industry { get; set; }
    public string? City { get; set; }
    public string? WebsiteUrl { get; set; }
}
