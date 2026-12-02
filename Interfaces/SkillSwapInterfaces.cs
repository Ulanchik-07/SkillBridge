using SkillBridge.DTOs;
using SkillBridge.Models;

namespace SkillBridge.Interfaces;

public interface IMatchingService
{
    SkillMatchDto Calculate(IReadOnlyCollection<int> currentWantedIds,
        IReadOnlyCollection<int> otherTeachingIds,
        IReadOnlyCollection<int> otherWantedIds,
        IReadOnlyCollection<int> currentTeachingIds,
        IReadOnlyDictionary<int, string> skillNames);
    ProjectMatchDto CalculateProjectMatch(IReadOnlyCollection<int> userSkillIds,
        IReadOnlyCollection<IReadOnlyCollection<int>> openRoleSkillIds,
        IReadOnlyDictionary<int, string> skillNames,
        IReadOnlyList<(int RoleId, string RoleName, IReadOnlyCollection<int> SkillIds)> roles);
    JobMatchDto CalculateJobMatch(IReadOnlyCollection<int> masteredSkillIds,
        IReadOnlyCollection<int> requiredSkillIds,
        IReadOnlyDictionary<int, string> skillNames,
        IReadOnlyCollection<string> availableProjects);
}

public interface ISkillSwapService
{
    Task<IReadOnlyList<SkillSwapUserDto>> GetAvailableUsersAsync(string currentUserId, SkillSwapFilterDto? filter = null, CancellationToken ct = default);
    Task<SkillSwapUserDto?> GetUserAsync(string currentUserId, string userId, CancellationToken ct = default);
    Task<IReadOnlyList<UserSkillDto>> GetMyTeachingSkillsAsync(string currentUserId, CancellationToken ct = default);
    Task<IReadOnlyList<SkillSwapUserDto>> GetRecommendationsAsync(string currentUserId, int count = 3, CancellationToken ct = default);
    Task<SkillExchangeRequestDto> CreateRequestAsync(string currentUserId, CreateSkillExchangeRequestDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<SkillExchangeRequestDto>> GetIncomingAsync(string currentUserId, CancellationToken ct = default);
    Task<IReadOnlyList<SkillExchangeRequestDto>> GetOutgoingAsync(string currentUserId, CancellationToken ct = default);
    Task<IReadOnlyList<SkillExchangeRequestDto>> GetByStatusAsync(string currentUserId, RequestStatus status, CancellationToken ct = default);
    Task AcceptAsync(string currentUserId, int requestId, CancellationToken ct = default);
    Task RejectAsync(string currentUserId, int requestId, CancellationToken ct = default);
    Task CancelAsync(string currentUserId, int requestId, CancellationToken ct = default);
    Task CompleteAsync(string currentUserId, int requestId, CancellationToken ct = default);
    Task<SkillSwapStatisticsDto> GetStatisticsAsync(string currentUserId, CancellationToken ct = default);
}
