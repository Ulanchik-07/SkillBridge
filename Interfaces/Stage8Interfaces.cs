using SkillBridge.DTOs;
using SkillBridge.Models;

namespace SkillBridge.Interfaces;

public interface IMessageService
{
    Task<IReadOnlyList<ConversationDto>> GetConversationsAsync(string userId, CancellationToken ct = default);
    Task<int> GetOrCreateConversationAsync(string userId, string otherUserId, CancellationToken ct = default);
    Task<IReadOnlyList<MessageDto>> GetMessagesAsync(string userId, int conversationId, CancellationToken ct = default);
    Task<MessageDto> SendAsync(string userId, int conversationId, string text, CancellationToken ct = default);
    Task MarkReadAsync(string userId, int conversationId, CancellationToken ct = default);
    Task ArchiveAsync(string userId, int conversationId, CancellationToken ct = default);
    Task BlockAsync(string userId, string blockedId, CancellationToken ct = default);
    Task UnblockAsync(string userId, string blockedId, CancellationToken ct = default);
}

public interface INotificationService
{
    Task<IReadOnlyList<NotificationDto>> GetAsync(string userId, NotificationCategory? category, bool unreadOnly, int page, int pageSize, CancellationToken ct = default);
    Task<int> GetUnreadCountAsync(string userId, CancellationToken ct = default);
    Task MarkReadAsync(string userId, int notificationId, CancellationToken ct = default);
    Task MarkAllReadAsync(string userId, CancellationToken ct = default);
    Task DeleteAsync(string userId, int notificationId, CancellationToken ct = default);
}

public interface IUserSettingsService
{
    Task<UserSettingsDto> GetAsync(string userId, CancellationToken ct = default);
    Task SaveAsync(string userId, UserSettingsDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<(string Id,string Name)>> GetBlockedUsersAsync(string userId, CancellationToken ct = default);
}

public interface IAdminService
{
    Task<AdminStatsDto> GetStatsAsync(string adminId, CancellationToken ct = default);
    Task<IReadOnlyList<AdminItemDto>> GetProjectsAsync(string adminId, CancellationToken ct = default);
    Task<IReadOnlyList<AdminItemDto>> GetJobsAsync(string adminId, CancellationToken ct = default);
    Task<IReadOnlyList<AdminItemDto>> GetExchangesAsync(string adminId, CancellationToken ct = default);
    Task<IReadOnlyList<AdminAuditLogDto>> GetAuditLogsAsync(string adminId, CancellationToken ct = default);
    Task LockUserAsync(string adminId, string userId, string reason, CancellationToken ct = default);
    Task UnlockUserAsync(string adminId, string userId, CancellationToken ct = default);
    Task SetEmployerRoleAsync(string adminId, string userId, bool employer, CancellationToken ct = default);
    Task HideContentAsync(string adminId, string objectType, string objectId, string reason, CancellationToken ct = default);
    Task RestoreContentAsync(string adminId, string objectType, string objectId, string reason, CancellationToken ct = default);
    Task<IReadOnlyList<ComplaintDto>> GetComplaintsAsync(string adminId, ComplaintStatus? status = null, CancellationToken ct = default);
    Task ResolveComplaintAsync(string adminId, int complaintId, ComplaintStatus status, string resolution, CancellationToken ct = default);
    Task CreateComplaintAsync(string reporterId, ComplaintTargetType targetType, string targetId, ComplaintReason reason, string? description, CancellationToken ct = default);
}
