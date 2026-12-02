using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class CareerHubService(
    IDbContextFactory<ApplicationDbContext> factory,
    IMatchingService matching) : ICareerHubService
{
    public async Task<IReadOnlyList<JobDto>> GetJobsAsync(
        string userId, JobFilterDto? filter = null, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        filter ??= new JobFilterDto();
        var query = db.Jobs.AsNoTracking()
            .Where(x => x.Status == JobStatus.Published && !x.IsHidden);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.Trim();
            query = query.Where(x => x.Title.Contains(s) || x.CompanyName.Contains(s) ||
                x.Description.Contains(s) || (x.RequiredSkills ?? "").Contains(s));
        }
        if (!string.IsNullOrWhiteSpace(filter.City))
            query = query.Where(x => x.City == filter.City);
        if (filter.Category.HasValue)
            query = query.Where(x => x.Category == filter.Category.Value);
        if (filter.WorkFormat.HasValue)
            query = query.Where(x => x.WorkFormat == filter.WorkFormat.Value);
        if (filter.EmploymentType.HasValue)
            query = query.Where(x => x.EmploymentType == filter.EmploymentType.Value);
        if (filter.ExperienceLevel.HasValue)
            query = query.Where(x => x.CareerExperienceLevel == filter.ExperienceLevel.Value);
        if (filter.SalaryFrom.HasValue)
            query = query.Where(x => x.SalaryTo == null || x.SalaryTo >= filter.SalaryFrom.Value);
        if (filter.SalaryTo.HasValue)
            query = query.Where(x => x.SalaryFrom == null || x.SalaryFrom <= filter.SalaryTo.Value);
        if (!string.IsNullOrWhiteSpace(filter.RequiredSkill))
            query = query.Where(x => (x.RequiredSkills ?? "").Contains(filter.RequiredSkill));
        if (filter.FlexibleSchedule)
            query = query.Where(x => x.FlexibleSchedule);
        if (filter.NoExperience)
            query = query.Where(x => x.CareerExperienceLevel == JobExperienceLevel.NoExperience ||
                x.CareerExperienceLevel == JobExperienceLevel.Intern);

        var jobs = await query.OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync(ct);
        var result = new List<JobDto>();
        foreach (var job in jobs)
        {
            var match = await CalculateJobMatchAsync(db, userId, job, ct);
            if (match.HasEnoughData && match.Percentage < filter.MinimumMatch) continue;
            var isSaved = await db.SavedJobs.AnyAsync(x => x.UserId == userId && x.JobId == job.Id, ct);
            result.Add(ToJobDto(job, isSaved, match));
        }

        result = filter.SortBy switch
        {
            "match" => result.OrderByDescending(x => x.Match.HasEnoughData).ThenByDescending(x => x.Match.Percentage).ThenByDescending(x => x.CreatedAtUtc).ToList(),
            "salary" => result.OrderByDescending(x => x.SalaryTo ?? x.SalaryFrom ?? 0).ToList(),
            "name" => result.OrderBy(x => x.Title).ToList(),
            _ => result.OrderByDescending(x => x.CreatedAtUtc).ToList()
        };
        var page = Math.Max(1, filter.Page);
        var pageSize = Math.Clamp(filter.PageSize, 1, 50);
        return result.Skip((page - 1) * pageSize).Take(pageSize).ToList();
    }

    public async Task<JobDetailsDto?> GetJobAsync(
        string userId, int jobId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var job = await db.Jobs.AsNoTracking().FirstOrDefaultAsync(x =>
            x.Id == jobId && x.Status != JobStatus.Closed && !x.IsHidden, ct);
        if (job is null) return null;
        var isSaved = await db.SavedJobs.AnyAsync(x => x.UserId == userId && x.JobId == jobId, ct);
        var match = await CalculateJobMatchAsync(db, userId, job, ct);
        return new JobDetailsDto(job.Id, job.Title, job.CompanyName, job.City,
            job.WorkFormat, job.EmploymentType, job.CareerExperienceLevel,
            job.SalaryFrom, job.SalaryTo, job.Schedule, job.FlexibleSchedule,
            job.Description, job.FullDescription, job.Responsibilities,
            job.Requirements, job.Conditions, job.RequiredSkills, job.CreatedAtUtc,
            job.ApplicationDeadlineUtc, job.IsDemo, isSaved, match);
    }

    public async Task<IReadOnlyList<JobDto>> GetRecommendationsAsync(
        string userId, int count = 3, CancellationToken ct = default)
    {
        var jobs = await GetJobsAsync(userId, new JobFilterDto { SortBy = "match", PageSize = 50 }, ct);
        return jobs.Where(x => x.Match.HasEnoughData).Take(count).ToList();
    }

    public async Task<IReadOnlyList<JobDto>> GetSavedJobsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var jobs = await db.SavedJobs.AsNoTracking().Include(x => x.Job)
            .Where(x => x.UserId == userId && x.Job.Status == JobStatus.Published)
            .Select(x => x.Job).ToListAsync(ct);
        var result = new List<JobDto>();
        foreach (var job in jobs)
            result.Add(ToJobDto(job, true, await CalculateJobMatchAsync(db, userId, job, ct)));
        return result;
    }

    public async Task ToggleSavedJobAsync(
        string userId, int jobId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        if (!await db.Jobs.AnyAsync(x => x.Id == jobId && x.Status != JobStatus.Closed, ct))
            throw new InvalidOperationException("Вакансия не найдена.");
        var saved = await db.SavedJobs.FirstOrDefaultAsync(x => x.UserId == userId && x.JobId == jobId, ct);
        if (saved is null) db.SavedJobs.Add(new SavedJob { UserId = userId, JobId = jobId });
        else db.SavedJobs.Remove(saved);
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> ApplyAsync(
        string applicantId, int jobId, CreateJobApplicationDto dto, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var job = await db.Jobs.FirstOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException("Вакансия не найдена.");
        if (job.EmployerId == applicantId)
            throw new InvalidOperationException("Нельзя откликнуться на собственную вакансию.");
        if (!JobStatusRules.AllowsApplication(job, DateTime.UtcNow))
            throw new InvalidOperationException("Приём откликов закрыт.");
        if (await db.JobApplications.AnyAsync(x =>
            x.JobId == jobId && x.ApplicantId == applicantId &&
            (x.Status == JobApplicationStatus.Pending ||
             x.Status == JobApplicationStatus.Reviewed ||
             x.Status == JobApplicationStatus.Interview ||
             x.Status == JobApplicationStatus.Accepted), ct))
            throw new InvalidOperationException("Активный отклик на эту вакансию уже отправлен.");

        var application = new JobApplication
        {
            JobId = jobId,
            ApplicantId = applicantId,
            About = dto.About?.Trim(),
            CoverLetter = dto.CoverLetter?.Trim(),
            Experience = dto.Experience?.Trim(),
            PortfolioUrl = ValidUrl(dto.PortfolioUrl),
            GitHubUrl = ValidUrl(dto.GitHubUrl),
            PreferredContact = dto.PreferredContact?.Trim(),
            Status = JobApplicationStatus.Pending
        };
        db.JobApplications.Add(application);
        db.Notifications.Add(new Notification
        {
            UserId = job.EmployerId,
            Title = "Новый отклик на вакансию",
            Body = $"Получен отклик на вакансию «{job.Title}»."
        });
        await db.SaveChangesAsync(ct);
        return application.Id;
    }

    public async Task WithdrawApplicationAsync(
        string applicantId, int applicationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var application = await db.JobApplications.FirstOrDefaultAsync(x => x.Id == applicationId, ct)
            ?? throw new InvalidOperationException("Отклик не найден.");
        if (application.ApplicantId != applicantId)
            throw new UnauthorizedAccessException("Нельзя отзывать чужой отклик.");
        if (!JobApplicationStatusRules.CanWithdraw(application.Status))
            throw new InvalidOperationException("Этот отклик нельзя отозвать.");
        application.Status = JobApplicationStatus.Withdrawn;
        application.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<JobApplicationDto>> GetMyApplicationsAsync(
        string applicantId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var applications = await db.JobApplications.AsNoTracking()
            .Include(x => x.Job).Include(x => x.Applicant).Include(x => x.Applicant.Profile)
            .Where(x => x.ApplicantId == applicantId)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        var result = new List<JobApplicationDto>();
        foreach (var application in applications)
        {
            var match = await CalculateJobMatchAsync(db, applicantId, application.Job, ct);
            result.Add(ToApplicationDto(application, match));
        }
        return result;
    }

    public async Task<CareerHubStatisticsDto> GetStatisticsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var applications = db.JobApplications.Where(x => x.ApplicantId == userId);
        return new CareerHubStatisticsDto(
            await applications.CountAsync(ct),
            await applications.CountAsync(x => x.Status == JobApplicationStatus.Pending ||
                x.Status == JobApplicationStatus.Reviewed, ct),
            await applications.CountAsync(x => x.Status == JobApplicationStatus.Interview, ct),
            await db.SavedJobs.CountAsync(x => x.UserId == userId, ct));
    }

    private async Task<JobMatchDto> CalculateJobMatchAsync(
        ApplicationDbContext db, string userId, Job job, CancellationToken ct)
    {
        var names = await db.Skills.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var mastered = await db.UserSkills.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsWanted).Select(x => x.SkillId).ToListAsync(ct);
        var requiredNames = (job.RequiredSkills ?? "").Split(',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var requiredIds = await db.Skills.AsNoTracking()
            .Where(x => requiredNames.Contains(x.Name)).Select(x => x.Id).ToListAsync(ct);
        var projects = await db.Projects.AsNoTracking()
            .Where(x => x.Status == ProjectStatus.Recruiting || x.Status == ProjectStatus.InProgress)
            .Select(x => x.Title).Take(3).ToListAsync(ct);
        return matching.CalculateJobMatch(mastered, requiredIds, names, projects);
    }

    private static JobDto ToJobDto(Job job, bool isSaved, JobMatchDto match) =>
        new(job.Id, job.Title, job.CompanyName, job.City, job.WorkFormat,
            job.EmploymentType, job.CareerExperienceLevel, job.SalaryFrom, job.SalaryTo,
            job.Description, job.RequiredSkills, job.CreatedAtUtc,
            job.ApplicationDeadlineUtc, job.IsDemo, isSaved, match);

    private static JobApplicationDto ToApplicationDto(JobApplication application, JobMatchDto match) =>
        new(application.Id, application.JobId, application.Job.Title,
            application.ApplicantId, ProfileName(application.Applicant),
            application.Applicant.Profile?.University, application.Applicant.Profile?.Specialty,
            application.CoverLetter, application.About, application.Experience,
            application.PortfolioUrl, application.GitHubUrl, application.PreferredContact,
            application.Status, match, application.CreatedAtUtc);

    private static string ProfileName(ApplicationUser user)
    {
        var name = string.Join(" ", new[] { user.Profile?.FirstName, user.Profile?.LastName }
            .Where(x => !string.IsNullOrWhiteSpace(x)));
        return name.Length > 0 ? name : "Пользователь";
    }

    private static string? ValidUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            return uri.ToString();
        throw new ArgumentException("Ссылка должна начинаться с http:// или https://.");
    }
}
