using SkillBridge.DTOs;
using SkillBridge.Models;

namespace SkillBridge.Interfaces;

public interface ICareerHubService
{
    Task<IReadOnlyList<JobDto>> GetJobsAsync(string userId, JobFilterDto? filter = null, CancellationToken ct = default);
    Task<JobDetailsDto?> GetJobAsync(string userId, int jobId, CancellationToken ct = default);
    Task<IReadOnlyList<JobDto>> GetRecommendationsAsync(string userId, int count = 3, CancellationToken ct = default);
    Task<IReadOnlyList<JobDto>> GetSavedJobsAsync(string userId, CancellationToken ct = default);
    Task ToggleSavedJobAsync(string userId, int jobId, CancellationToken ct = default);
    Task<int> ApplyAsync(string applicantId, int jobId, CreateJobApplicationDto dto, CancellationToken ct = default);
    Task WithdrawApplicationAsync(string applicantId, int applicationId, CancellationToken ct = default);
    Task<IReadOnlyList<JobApplicationDto>> GetMyApplicationsAsync(string applicantId, CancellationToken ct = default);
    Task<CareerHubStatisticsDto> GetStatisticsAsync(string userId, CancellationToken ct = default);
}

public interface IEmployerService
{
    Task<EmployerProfileDto?> GetProfileAsync(string employerId, CancellationToken ct = default);
    Task SaveProfileAsync(string employerId, EmployerProfileDto dto, CancellationToken ct = default);
    Task<int> CreateJobAsync(string employerId, CreateJobDto dto, CancellationToken ct = default);
    Task UpdateJobAsync(string employerId, int jobId, UpdateJobDto dto, CancellationToken ct = default);
    Task PublishOrCloseJobAsync(string employerId, int jobId, bool publish, CancellationToken ct = default);
    Task<IReadOnlyList<JobDto>> GetMyJobsAsync(string employerId, CancellationToken ct = default);
    Task<IReadOnlyList<JobApplicationDto>> GetApplicationsAsync(string employerId, int jobId, CancellationToken ct = default);
    Task ChangeApplicationStatusAsync(string employerId, int applicationId, JobApplicationStatus status, CancellationToken ct = default);
    Task<EmployerStatisticsDto> GetStatisticsAsync(string employerId, CancellationToken ct = default);
}
