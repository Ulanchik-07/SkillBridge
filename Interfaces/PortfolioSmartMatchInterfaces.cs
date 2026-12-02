using SkillBridge.DTOs;
using SkillBridge.Models;

namespace SkillBridge.Interfaces;

public interface IPortfolioService
{
    Task<IReadOnlyList<PortfolioItemDto>> GetMyItemsAsync(string userId, CancellationToken ct = default);
    Task<IReadOnlyList<PortfolioItemDto>> GetPublicItemsAsync(string userId, CancellationToken ct = default);
    Task<PortfolioItemDto?> GetItemAsync(string viewerId, int itemId, CancellationToken ct = default);
    Task<PortfolioItemDto> CreateAsync(string userId, CreatePortfolioItemDto dto, CancellationToken ct = default);
    Task UpdateAsync(string userId, int itemId, UpdatePortfolioItemDto dto, CancellationToken ct = default);
    Task DeleteAsync(string userId, int itemId, CancellationToken ct = default);
    Task<IReadOnlyList<object>> GetCompletedTeamProjectsAsync(string userId, CancellationToken ct = default);
    Task<PortfolioItemDto> ImportCompletedProjectAsync(string userId, int projectId, CancellationToken ct = default);
    Task<PortfolioStatisticsDto> GetStatisticsAsync(string userId, CancellationToken ct = default);
    Task<ResumeDto> GetResumeAsync(string userId, CancellationToken ct = default);
}

public interface ISmartMatchService
{
    Task<IReadOnlyList<CareerGoalDto>> GetGoalsAsync(string userId, CancellationToken ct = default);
    Task<CareerGoalDto> SetGoalAsync(string userId, string name, int? sourceJobId, IReadOnlyCollection<int>? requiredSkillIds = null, CancellationToken ct = default);
    Task DeleteGoalAsync(string userId, int goalId, CancellationToken ct = default);
    Task<SkillGapDto> AnalyzeGapAsync(string userId, int? goalId = null, CancellationToken ct = default);
    Task<SmartMatchDto> GetSmartMatchAsync(string userId, CancellationToken ct = default);
}

public interface ICareerRoadmapService
{
    Task<CareerRoadmapDto?> GetAsync(string userId, CancellationToken ct = default);
    Task UpdateStepAsync(string userId, int stepId, RoadmapStepStatus status, bool manual, CancellationToken ct = default);
}
