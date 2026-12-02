using SkillBridge.DTOs;
using SkillBridge.Models;

namespace SkillBridge.Interfaces;

public interface ITeamFinderService
{
    Task<IReadOnlyList<ProjectDto>> GetMyProjectsAsync(string ownerId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectDto>> GetMyTeamsAsync(string memberId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(string userId, ProjectFilterDto? filter = null, CancellationToken ct = default);
    Task<ProjectDetailsDto?> GetProjectAsync(string userId, int projectId, CancellationToken ct = default);
    Task<ProjectDetailsDto> CreateProjectAsync(string ownerId, CreateProjectDto dto, CancellationToken ct = default);
    Task UpdateProjectAsync(string ownerId, int projectId, UpdateProjectDto dto, CancellationToken ct = default);
    Task AddRoleAsync(string ownerId, int projectId, CreateProjectRoleDto dto, CancellationToken ct = default);
    Task UpdateRoleAsync(string ownerId, int roleId, CreateProjectRoleDto dto, CancellationToken ct = default);
    Task RemoveRoleAsync(string ownerId, int roleId, CancellationToken ct = default);
    Task<int> ApplyAsync(string applicantId, int projectId, CreateProjectApplicationDto dto, CancellationToken ct = default);
    Task CancelApplicationAsync(string applicantId, int applicationId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectApplicationDto>> GetMyApplicationsAsync(string userId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectApplicationDto>> GetProjectApplicationsAsync(string ownerId, int projectId, CancellationToken ct = default);
    Task AcceptApplicationAsync(string ownerId, int applicationId, CancellationToken ct = default);
    Task RejectApplicationAsync(string ownerId, int applicationId, CancellationToken ct = default);
    Task RemoveMemberAsync(string ownerId, int projectId, string memberId, CancellationToken ct = default);
    Task LeaveProjectAsync(string memberId, int projectId, CancellationToken ct = default);
    Task ChangeProjectStatusAsync(string ownerId, int projectId, ProjectStatus status, CancellationToken ct = default);
    Task SetRecruitingAsync(string ownerId, int projectId, bool recruiting, CancellationToken ct = default);
    Task<TeamFinderStatisticsDto> GetStatisticsAsync(string userId, CancellationToken ct = default);
}
