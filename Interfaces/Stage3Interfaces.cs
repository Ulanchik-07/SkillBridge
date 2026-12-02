using SkillBridge.DTOs;
using SkillBridge.Models;

namespace SkillBridge.Interfaces;

public interface IUserProfileService
{
    Task<ProfileDto?> GetProfileAsync(string userId, CancellationToken ct = default);
    Task SaveProfileAsync(string userId, ProfileDto profile, CancellationToken ct = default);
    Task<IReadOnlyList<UserSkillDto>> GetSkillsAsync(string userId, CancellationToken ct = default);
    Task AddSkillAsync(string userId, int skillId, SkillLevel level, bool isWanted, CancellationToken ct = default);
    Task RemoveSkillAsync(string userId, int skillId, bool isWanted, CancellationToken ct = default);
    Task<IReadOnlyList<InterestDto>> GetInterestsAsync(string userId, CancellationToken ct = default);
    Task AddInterestAsync(string userId, string name, CancellationToken ct = default);
    Task RemoveInterestAsync(string userId, int interestId, CancellationToken ct = default);
    int CalculateProfileCompleteness(ProfileDto profile, IReadOnlyCollection<UserSkillDto> skills, IReadOnlyCollection<InterestDto> interests);
}

public interface ISkillService
{
    Task<IReadOnlyList<Skill>> GetCatalogAsync(CancellationToken ct = default);
}

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(string userId, CancellationToken ct = default);
}

public sealed record DashboardDto(string DisplayName, int ProfileCompleteness, int SkillCount, int ProjectCount, int ApplicationCount, int ExchangeRequestCount, int ActiveExchangeCount, int CompletedExchangeCount);
