using SkillBridge.Data;

namespace SkillBridge.Models;

public class UserProfile
{
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? City { get; set; }
    public string? University { get; set; }
    public string? Specialty { get; set; }
    public int? StudyCourse { get; set; }
    public string? Description { get; set; }
    public string? WorkExperience { get; set; }
    public string? GitHubUrl { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? WebsiteUrl { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Skill
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Category { get; set; } = null!;
    public ICollection<UserSkill> UserSkills { get; set; } = [];
}

public class UserSkill
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
    public SkillLevel Level { get; set; }
    public bool IsWanted { get; set; }
}

public class UserInterest
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string Name { get; set; } = null!;
}

public class SkillExchangeRequest
{
    public int Id { get; set; }
    public string SenderId { get; set; } = null!;
    public ApplicationUser Sender { get; set; } = null!;
    public string ReceiverId { get; set; } = null!;
    public ApplicationUser Receiver { get; set; } = null!;
    public int OfferedSkillId { get; set; }
    public Skill OfferedSkill { get; set; } = null!;
    public int RequestedSkillId { get; set; }
    public Skill RequestedSkill { get; set; } = null!;
    public RequestStatus Status { get; set; } = RequestStatus.Pending;
    public string? Message { get; set; }
    public ExchangeFormat Format { get; set; } = ExchangeFormat.Online;
    public string? PreferredTime { get; set; }
    public DateTime? AcceptedAtUtc { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Project
{
    public int Id { get; set; }
    public string OwnerId { get; set; } = null!;
    public ApplicationUser Owner { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Category { get; set; } = null!;
    public string? FullDescription { get; set; }
    public string? Goal { get; set; }
    public WorkFormat WorkFormat { get; set; } = WorkFormat.Online;
    public string? City { get; set; }
    public int MaxMembers { get; set; } = 10;
    public DateTime? TargetEndUtc { get; set; }
    public string? GithubUrl { get; set; }
    public string? ExternalUrl { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Recruiting;
    public bool IsDemo { get; set; }
    public bool IsHidden { get; set; }
    public string? ModerationReason { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<ProjectRole> Roles { get; set; } = [];
    public ICollection<ProjectMember> Members { get; set; } = [];
    public ICollection<ProjectApplication> Applications { get; set; } = [];
}

public class ProjectRole
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public SkillLevel RequiredLevel { get; set; } = SkillLevel.Beginner;
    public string? RequiredSkills { get; set; }
    public int Slots { get; set; } = 1;
}

public class ProjectMember
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string RoleName { get; set; } = null!;
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
}

public class ProjectApplication
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string ApplicantId { get; set; } = null!;
    public ApplicationUser Applicant { get; set; } = null!;
    public string? Message { get; set; }
    public string? Motivation { get; set; }
    public string? Experience { get; set; }
    public string? PortfolioUrl { get; set; }
    public int? ProjectRoleId { get; set; }
    public ProjectRole? ProjectRole { get; set; }
    public ApplicationStatus Status { get; set; } = ApplicationStatus.Pending;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Job
{
    public int Id { get; set; }
    public string EmployerId { get; set; } = null!;
    public ApplicationUser Employer { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string City { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? RequiredSkills { get; set; }
    public JobType JobType { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public decimal? SalaryFrom { get; set; }
    public decimal? SalaryTo { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Published;
    public bool IsDemo { get; set; }
    public bool IsHidden { get; set; }
    public string? ModerationReason { get; set; }
    public JobCategory Category { get; set; } = JobCategory.IT;
    public JobWorkFormat WorkFormat { get; set; } = JobWorkFormat.Office;
    public JobEmploymentType EmploymentType { get; set; } = JobEmploymentType.FullTime;
    public JobExperienceLevel CareerExperienceLevel { get; set; } = JobExperienceLevel.NoExperience;
    public string? Schedule { get; set; }
    public bool FlexibleSchedule { get; set; }
    public string? FullDescription { get; set; }
    public string? Responsibilities { get; set; }
    public string? Requirements { get; set; }
    public string? Conditions { get; set; }
    public DateTime? ApplicationDeadlineUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class JobApplication
{
    public int Id { get; set; }
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    public string ApplicantId { get; set; } = null!;
    public ApplicationUser Applicant { get; set; } = null!;
    public string? CoverLetter { get; set; }
    public JobApplicationStatus Status { get; set; } = JobApplicationStatus.Pending;
    public string? About { get; set; }
    public string? Experience { get; set; }
    public string? PortfolioUrl { get; set; }
    public string? GitHubUrl { get; set; }
    public string? PreferredContact { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class EmployerProfile
{
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string CompanyName { get; set; } = null!;
    public string? LogoInitials { get; set; }
    public string? Description { get; set; }
    public string? Industry { get; set; }
    public string? City { get; set; }
    public string? WebsiteUrl { get; set; }
}

public class SavedJob
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public int JobId { get; set; }
    public Job Job { get; set; } = null!;
    public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;
}

public class PortfolioItem
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public string? Url { get; set; }
    public string? ShortDescription { get; set; }
    public string? FullDescription { get; set; }
    public string? Category { get; set; }
    public string? RoleName { get; set; }
    public string? Technologies { get; set; }
    public string? AcquiredSkills { get; set; }
    public string? GitHubUrl { get; set; }
    public string? DemoUrl { get; set; }
    public string? ImageUrl { get; set; }
    public string? Results { get; set; }
    public DateTime? StartAtUtc { get; set; }
    public DateTime? EndAtUtc { get; set; }
    public PortfolioStatus Status { get; set; } = PortfolioStatus.Completed;
    public PortfolioVisibility Visibility { get; set; } = PortfolioVisibility.Authenticated;
    public bool IsImportedFromTeamFinder { get; set; }
    public bool IsHidden { get; set; }
    public string? ModerationReason { get; set; }
    public int? SourceProjectId { get; set; }
    public Project? SourceProject { get; set; }
    public ICollection<PortfolioItemSkill> Skills { get; set; } = [];
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class PortfolioItemSkill
{
    public int Id { get; set; }
    public int PortfolioItemId { get; set; }
    public PortfolioItem PortfolioItem { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}

public class CareerGoal
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string Name { get; set; } = null!;
    public int? SourceJobId { get; set; }
    public Job? SourceJob { get; set; }
    public ICollection<CareerGoalSkill> RequiredSkills { get; set; } = [];
    public ICollection<RoadmapStep> RoadmapSteps { get; set; } = [];
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class CareerGoalSkill
{
    public int Id { get; set; }
    public int CareerGoalId { get; set; }
    public CareerGoal CareerGoal { get; set; } = null!;
    public int SkillId { get; set; }
    public Skill Skill { get; set; } = null!;
}

public class RoadmapStep
{
    public int Id { get; set; }
    public int CareerGoalId { get; set; }
    public CareerGoal CareerGoal { get; set; } = null!;
    public int Order { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public RoadmapStepStatus Status { get; set; } = RoadmapStepStatus.NotStarted;
    public bool IsVerifiedByPlatform { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Conversation
{
    public int Id { get; set; }
    public string? ParticipantKey { get; set; }
    public bool IsArchivedByParticipantOne { get; set; }
    public bool IsArchivedByParticipantTwo { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public ICollection<ConversationParticipant> Participants { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}

public class ConversationParticipant
{
    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Message
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = null!;
    public string SenderId { get; set; } = null!;
    public ApplicationUser Sender { get; set; } = null!;
    public string Text { get; set; } = null!;
    public bool IsRead { get; set; }
    public DateTime? ReadAtUtc { get; set; }
    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;
}

public class Notification
{
    public int Id { get; set; }
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string Title { get; set; } = null!;
    public string? Body { get; set; }
    public bool IsRead { get; set; }
    public NotificationCategory Category { get; set; } = NotificationCategory.System;
    public string? LinkUrl { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class UserSettings
{
    public string UserId { get; set; } = null!;
    public ApplicationUser User { get; set; } = null!;
    public string Theme { get; set; } = "system";
    public bool ProfileVisible { get; set; } = true;
    public bool PortfolioVisible { get; set; } = true;
    public bool ProfessionalLinksVisible { get; set; } = true;
    public bool AllowMessages { get; set; } = true;
    public bool SkillSwapNotifications { get; set; } = true;
    public bool ProjectNotifications { get; set; } = true;
    public bool CareerNotifications { get; set; } = true;
    public bool MessageNotifications { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class UserBlock
{
    public int Id { get; set; }
    public string BlockerId { get; set; } = null!;
    public ApplicationUser Blocker { get; set; } = null!;
    public string BlockedId { get; set; } = null!;
    public ApplicationUser Blocked { get; set; } = null!;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class Complaint
{
    public int Id { get; set; }
    public string ReporterId { get; set; } = null!;
    public ApplicationUser Reporter { get; set; } = null!;
    public ComplaintTargetType TargetType { get; set; }
    public string TargetId { get; set; } = null!;
    public ComplaintReason Reason { get; set; }
    public string? Description { get; set; }
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Pending;
    public string? Resolution { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public class AdminAuditLog
{
    public long Id { get; set; }
    public string AdminId { get; set; } = null!;
    public ApplicationUser Admin { get; set; } = null!;
    public string ActionType { get; set; } = null!;
    public string ObjectType { get; set; } = null!;
    public string ObjectId { get; set; } = null!;
    public string? Reason { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
