using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Models;

namespace SkillBridge.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<UserSkill> UserSkills => Set<UserSkill>();
    public DbSet<UserInterest> UserInterests => Set<UserInterest>();
    public DbSet<SkillExchangeRequest> SkillExchangeRequests => Set<SkillExchangeRequest>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectRole> ProjectRoles => Set<ProjectRole>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<ProjectApplication> ProjectApplications => Set<ProjectApplication>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();
    public DbSet<EmployerProfile> EmployerProfiles => Set<EmployerProfile>();
    public DbSet<PortfolioItem> PortfolioItems => Set<PortfolioItem>();
    public DbSet<PortfolioItemSkill> PortfolioItemSkills => Set<PortfolioItemSkill>();
    public DbSet<CareerGoal> CareerGoals => Set<CareerGoal>();
    public DbSet<CareerGoalSkill> CareerGoalSkills => Set<CareerGoalSkill>();
    public DbSet<RoadmapStep> RoadmapSteps => Set<RoadmapStep>();
    public DbSet<Conversation> Conversations => Set<Conversation>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ConversationParticipant> ConversationParticipants => Set<ConversationParticipant>();
    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<UserBlock> UserBlocks => Set<UserBlock>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<AdminAuditLog> AdminAuditLogs => Set<AdminAuditLog>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<UserProfile>(e =>
        {
            e.HasKey(x => x.UserId);
            e.Property(x => x.FirstName).HasMaxLength(100);
            e.Property(x => x.LastName).HasMaxLength(100);
            e.Property(x => x.City).HasMaxLength(100);
            e.Property(x => x.University).HasMaxLength(150);
            e.Property(x => x.Specialty).HasMaxLength(150);
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.GitHubUrl).HasMaxLength(500);
            e.Property(x => x.LinkedInUrl).HasMaxLength(500);
            e.Property(x => x.WebsiteUrl).HasMaxLength(500);
        });

        builder.Entity<Skill>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Category).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
        });

        builder.Entity<UserSkill>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.SkillId, x.IsWanted }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Skill).WithMany(x => x.UserSkills).HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<UserInterest>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => new { x.UserId, x.Name }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SkillExchangeRequest>(e =>
        {
            e.HasIndex(x => new { x.SenderId, x.ReceiverId, x.OfferedSkillId, x.RequestedSkillId, x.Status });
            e.Property(x => x.PreferredTime).HasMaxLength(200);
            e.Property(x => x.Message).HasMaxLength(4000);
            e.HasOne(x => x.Sender).WithMany().HasForeignKey(x => x.SenderId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Receiver).WithMany().HasForeignKey(x => x.ReceiverId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.OfferedSkill).WithMany().HasForeignKey(x => x.OfferedSkillId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.RequestedSkill).WithMany().HasForeignKey(x => x.RequestedSkillId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Project>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(4000).IsRequired();
            e.Property(x => x.Category).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Status);
            e.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ProjectRole>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(2000);
            e.Property(x => x.RequiredSkills).HasMaxLength(1000);
            e.HasIndex(x => new { x.ProjectId, x.Name });
            e.HasOne(x => x.Project).WithMany(x => x.Roles).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ProjectMember>(e => e.HasIndex(x => new { x.ProjectId, x.UserId }).IsUnique());
        builder.Entity<ProjectApplication>(e =>
        {
            e.Property(x => x.Motivation).HasMaxLength(2000);
            e.Property(x => x.Experience).HasMaxLength(3000);
            e.Property(x => x.PortfolioUrl).HasMaxLength(500);
            e.HasIndex(x => new { x.ProjectId, x.ApplicantId }).IsUnique();
            e.HasOne(x => x.ProjectRole).WithMany().HasForeignKey(x => x.ProjectRoleId).OnDelete(DeleteBehavior.SetNull);
        });
        builder.Entity<Job>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.CompanyName).HasMaxLength(200).IsRequired();
            e.Property(x => x.City).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(8000).IsRequired();
            e.Property(x => x.Schedule).HasMaxLength(200);
            e.Property(x => x.FullDescription).HasMaxLength(10000);
            e.Property(x => x.Responsibilities).HasMaxLength(5000);
            e.Property(x => x.Requirements).HasMaxLength(5000);
            e.Property(x => x.Conditions).HasMaxLength(5000);
            e.Property(x => x.RequiredSkills).HasMaxLength(1000);
            e.HasIndex(x => x.City);
            e.HasIndex(x => x.Status);
            e.HasIndex(x => x.Category);
            e.HasIndex(x => x.ApplicationDeadlineUtc);
        });
        builder.Entity<JobApplication>(e =>
        {
            e.Property(x => x.About).HasMaxLength(2000);
            e.Property(x => x.Experience).HasMaxLength(3000);
            e.Property(x => x.PortfolioUrl).HasMaxLength(500);
            e.Property(x => x.GitHubUrl).HasMaxLength(500);
            e.Property(x => x.PreferredContact).HasMaxLength(200);
            e.Property(x => x.CoverLetter).HasMaxLength(5000);
            e.HasIndex(x => new { x.JobId, x.ApplicantId });
        });
        builder.Entity<EmployerProfile>(e =>
        {
            e.HasKey(x => x.UserId);
            e.Property(x => x.CompanyName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(3000);
            e.Property(x => x.Industry).HasMaxLength(200);
            e.Property(x => x.City).HasMaxLength(100);
            e.Property(x => x.WebsiteUrl).HasMaxLength(500);
            e.HasOne(x => x.User).WithOne().HasForeignKey<EmployerProfile>(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<SavedJob>(e =>
        {
            e.HasIndex(x => new { x.UserId, x.JobId }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Job).WithMany().HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<PortfolioItem>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.ShortDescription).HasMaxLength(1000);
            e.Property(x => x.FullDescription).HasMaxLength(5000);
            e.Property(x => x.Category).HasMaxLength(100);
            e.Property(x => x.RoleName).HasMaxLength(100);
            e.Property(x => x.Technologies).HasMaxLength(1000);
            e.Property(x => x.AcquiredSkills).HasMaxLength(1000);
            e.Property(x => x.GitHubUrl).HasMaxLength(500);
            e.Property(x => x.DemoUrl).HasMaxLength(500);
            e.Property(x => x.ImageUrl).HasMaxLength(500);
            e.Property(x => x.Results).HasMaxLength(3000);
            e.HasIndex(x => new { x.UserId, x.SourceProjectId }).IsUnique();
            e.HasOne(x => x.SourceProject).WithMany().HasForeignKey(x => x.SourceProjectId).OnDelete(DeleteBehavior.SetNull);
        });
        builder.Entity<PortfolioItemSkill>(e =>
        {
            e.HasIndex(x => new { x.PortfolioItemId, x.SkillId }).IsUnique();
            e.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<CareerGoal>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(150).IsRequired();
            e.HasIndex(x => new { x.UserId, x.Name }).IsUnique();
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.SourceJob).WithMany().HasForeignKey(x => x.SourceJobId).OnDelete(DeleteBehavior.SetNull);
        });
        builder.Entity<CareerGoalSkill>(e =>
        {
            e.HasIndex(x => new { x.CareerGoalId, x.SkillId }).IsUnique();
            e.HasOne(x => x.CareerGoal).WithMany(x => x.RequiredSkills).HasForeignKey(x => x.CareerGoalId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Skill).WithMany().HasForeignKey(x => x.SkillId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<RoadmapStep>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.Description).HasMaxLength(1000);
            e.HasIndex(x => new { x.CareerGoalId, x.Order }).IsUnique();
            e.HasOne(x => x.CareerGoal).WithMany(x => x.RoadmapSteps).HasForeignKey(x => x.CareerGoalId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Message>(e => e.Property(x => x.Text).HasMaxLength(4000).IsRequired());
        builder.Entity<Notification>(e => e.Property(x => x.Title).HasMaxLength(200).IsRequired());
        builder.Entity<Notification>(e =>
        {
            e.Property(x => x.LinkUrl).HasMaxLength(500);
            e.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAtUtc });
        });
        builder.Entity<Conversation>(e =>
        {
            e.Property(x => x.ParticipantKey).HasMaxLength(200);
            e.HasIndex(x => x.ParticipantKey).IsUnique();
        });
        builder.Entity<ConversationParticipant>(e =>
        {
            e.HasKey(x => new { x.ConversationId, x.UserId });
            e.HasOne(x => x.Conversation).WithMany(x => x.Participants)
                .HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Message>(e =>
        {
            e.Property(x => x.Text).HasMaxLength(4000).IsRequired();
            e.HasIndex(x => new { x.ConversationId, x.SentAtUtc });
        });
        builder.Entity<UserSettings>(e =>
        {
            e.HasKey(x => x.UserId);
            e.Property(x => x.Theme).HasMaxLength(20).IsRequired();
        });
        builder.Entity<UserBlock>(e =>
        {
            e.HasIndex(x => new { x.BlockerId, x.BlockedId }).IsUnique();
            e.HasOne(x => x.Blocker).WithMany().HasForeignKey(x => x.BlockerId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Blocked).WithMany().HasForeignKey(x => x.BlockedId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Complaint>(e =>
        {
            e.Property(x => x.TargetId).HasMaxLength(100).IsRequired();
            e.Property(x => x.Description).HasMaxLength(3000);
            e.Property(x => x.Resolution).HasMaxLength(3000);
            e.HasIndex(x => new { x.ReporterId, x.TargetType, x.TargetId, x.Status });
        });
        builder.Entity<AdminAuditLog>(e =>
        {
            e.Property(x => x.ActionType).HasMaxLength(100).IsRequired();
            e.Property(x => x.ObjectType).HasMaxLength(100).IsRequired();
            e.Property(x => x.ObjectId).HasMaxLength(100).IsRequired();
            e.Property(x => x.Reason).HasMaxLength(3000);
            e.HasIndex(x => x.CreatedAtUtc);
        });
    }
}
