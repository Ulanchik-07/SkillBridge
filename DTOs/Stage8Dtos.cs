using SkillBridge.Models;

namespace SkillBridge.DTOs;

public sealed record MessageDto(int Id, int ConversationId, string SenderId, string SenderName,
    string Text, bool IsRead, DateTime SentAtUtc);

public sealed record ConversationDto(int Id, string ParticipantId, string ParticipantName,
    string? LastMessage, DateTime? LastMessageAtUtc, int UnreadCount);

public sealed record NotificationDto(int Id, NotificationCategory Category, string Title,
    string? Body, bool IsRead, string? LinkUrl, DateTime CreatedAtUtc);

public sealed class UserSettingsDto
{
    public string Theme { get; set; } = "system";
    public bool ProfileVisible { get; set; } = true;
    public bool PortfolioVisible { get; set; } = true;
    public bool ProfessionalLinksVisible { get; set; } = true;
    public bool AllowMessages { get; set; } = true;
    public bool SkillSwapNotifications { get; set; } = true;
    public bool ProjectNotifications { get; set; } = true;
    public bool CareerNotifications { get; set; } = true;
    public bool MessageNotifications { get; set; } = true;
}

public sealed record ComplaintDto(int Id, string ReporterId, ComplaintTargetType TargetType,
    string TargetId, ComplaintReason Reason, string? Description, ComplaintStatus Status,
    DateTime CreatedAtUtc);

public sealed record AdminStatsDto(int Users, int Students, int Employers, int ActiveUsers,
    int Projects, int ActiveProjects, int CompletedProjects, int Jobs, int ActiveJobs,
    int Applications, int Exchanges, int CompletedExchanges, int OpenComplaints);

public sealed record AdminItemDto(int Id, string Title, string Details, string Status, bool IsHidden);

public sealed record AdminAuditLogDto(DateTime CreatedAtUtc, string AdminEmail,
    string Action, string ObjectType, string ObjectId, string? Reason);
