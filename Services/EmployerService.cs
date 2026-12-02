using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class EmployerService(
    IDbContextFactory<ApplicationDbContext> factory,
    IMatchingService matching) : IEmployerService
{
    public async Task<EmployerProfileDto?> GetProfileAsync(
        string employerId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var profile = await db.EmployerProfiles.AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == employerId, ct);
        return profile is null ? null : new EmployerProfileDto
        {
            CompanyName = profile.CompanyName,
            LogoInitials = profile.LogoInitials,
            Description = profile.Description,
            Industry = profile.Industry,
            City = profile.City,
            WebsiteUrl = profile.WebsiteUrl
        };
    }

    public async Task SaveProfileAsync(
        string employerId, EmployerProfileDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.CompanyName))
            throw new ArgumentException("Название компании обязательно.");
        await using var db = await factory.CreateDbContextAsync(ct);
        var profile = await db.EmployerProfiles.FirstOrDefaultAsync(x => x.UserId == employerId, ct);
        if (profile is null)
        {
            profile = new EmployerProfile { UserId = employerId };
            db.EmployerProfiles.Add(profile);
        }
        profile.CompanyName = dto.CompanyName.Trim();
        profile.LogoInitials = dto.LogoInitials?.Trim();
        profile.Description = dto.Description?.Trim();
        profile.Industry = dto.Industry?.Trim();
        profile.City = dto.City?.Trim();
        profile.WebsiteUrl = ValidUrl(dto.WebsiteUrl);
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> CreateJobAsync(
        string employerId, CreateJobDto dto, CancellationToken ct = default)
    {
        Validate(dto);
        await using var db = await factory.CreateDbContextAsync(ct);
        var job = ToEntity(dto);
        job.EmployerId = employerId;
        job.Status = JobStatus.Draft;
        db.Jobs.Add(job);
        await db.SaveChangesAsync(ct);
        return job.Id;
    }

    public async Task UpdateJobAsync(
        string employerId, int jobId, UpdateJobDto dto, CancellationToken ct = default)
    {
        Validate(dto);
        await using var db = await factory.CreateDbContextAsync(ct);
        var job = await db.Jobs.FirstOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException("Вакансия не найдена.");
        if (job.EmployerId != employerId)
            throw new UnauthorizedAccessException("Нельзя редактировать чужую вакансию.");
        Copy(job, dto);
        await db.SaveChangesAsync(ct);
    }

    public async Task PublishOrCloseJobAsync(
        string employerId, int jobId, bool publish, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var job = await db.Jobs.FirstOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException("Вакансия не найдена.");
        if (job.EmployerId != employerId)
            throw new UnauthorizedAccessException("Нельзя управлять чужой вакансией.");
        var next = publish ? JobStatus.Published : JobStatus.Closed;
        if (!JobStatusRules.CanChange(job.Status, next))
            throw new InvalidOperationException("Этот переход статуса вакансии запрещён.");
        job.Status = next;
        if (!publish)
        {
            foreach (var application in await db.JobApplications.Where(x => x.JobId == jobId).ToListAsync(ct))
            {
                db.Notifications.Add(new Notification
                {
                    UserId = application.ApplicantId,
                    Title = "Вакансия закрыта",
                    Body = $"Приём откликов на вакансию «{job.Title}» завершён."
                });
            }
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<JobDto>> GetMyJobsAsync(
        string employerId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var jobs = await db.Jobs.AsNoTracking().Where(x => x.EmployerId == employerId)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        return jobs.Select(job => new JobDto(job.Id, job.Title, job.CompanyName, job.City,
            job.WorkFormat, job.EmploymentType, job.CareerExperienceLevel,
            job.SalaryFrom, job.SalaryTo, job.Description, job.RequiredSkills,
            job.CreatedAtUtc, job.ApplicationDeadlineUtc, job.IsDemo, false,
            new JobMatchDto(0, [], [], [], [], false))).ToList();
    }

    public async Task<IReadOnlyList<JobApplicationDto>> GetApplicationsAsync(
        string employerId, int jobId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var job = await db.Jobs.FirstOrDefaultAsync(x => x.Id == jobId, ct)
            ?? throw new InvalidOperationException("Вакансия не найдена.");
        if (job.EmployerId != employerId)
            throw new UnauthorizedAccessException("Нельзя просматривать чужие отклики.");
        var applications = await db.JobApplications.AsNoTracking()
            .Include(x => x.Job).Include(x => x.Applicant).Include(x => x.Applicant.Profile)
            .Where(x => x.JobId == jobId).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        var names = await db.Skills.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var result = new List<JobApplicationDto>();
        foreach (var application in applications)
        {
            var mastered = await db.UserSkills.AsNoTracking()
                .Where(x => x.UserId == application.ApplicantId && !x.IsWanted)
                .Select(x => x.SkillId).ToListAsync(ct);
            var requiredNames = (job.RequiredSkills ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            var requiredIds = await db.Skills.AsNoTracking().Where(x => requiredNames.Contains(x.Name)).Select(x => x.Id).ToListAsync(ct);
            var match = matching.CalculateJobMatch(mastered, requiredIds, names, []);
            result.Add(new JobApplicationDto(application.Id, application.JobId, job.Title,
                application.ApplicantId, ProfileName(application.Applicant),
                application.Applicant.Profile?.University, application.Applicant.Profile?.Specialty,
                application.CoverLetter, application.About, application.Experience,
                application.PortfolioUrl, application.GitHubUrl, application.PreferredContact,
                application.Status, match, application.CreatedAtUtc));
        }
        return result;
    }

    public async Task ChangeApplicationStatusAsync(
        string employerId, int applicationId, JobApplicationStatus status, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var application = await db.JobApplications.Include(x => x.Job)
            .FirstOrDefaultAsync(x => x.Id == applicationId, ct)
            ?? throw new InvalidOperationException("Отклик не найден.");
        if (application.Job.EmployerId != employerId)
            throw new UnauthorizedAccessException("Нельзя управлять чужим откликом.");
        if (!JobApplicationStatusRules.CanEmployerSet(application.Status, status))
            throw new InvalidOperationException("Этот переход статуса отклика запрещён.");
        application.Status = status;
        application.UpdatedAtUtc = DateTime.UtcNow;
        var title = status switch
        {
            JobApplicationStatus.Reviewed => "Отклик просмотрен",
            JobApplicationStatus.Interview => "Приглашение на собеседование",
            JobApplicationStatus.Accepted => "Отклик принят",
            JobApplicationStatus.Rejected => "Отклик отклонён",
            _ => "Статус отклика обновлён"
        };
        db.Notifications.Add(new Notification
        {
            UserId = application.ApplicantId,
            Title = title,
            Body = $"Статус отклика на вакансию «{application.Job.Title}» изменён."
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<EmployerStatisticsDto> GetStatisticsAsync(
        string employerId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var jobs = db.Jobs.Where(x => x.EmployerId == employerId);
        var applications = db.JobApplications.Where(x => x.Job.EmployerId == employerId);
        return new EmployerStatisticsDto(
            await jobs.CountAsync(ct),
            await jobs.CountAsync(x => x.Status == JobStatus.Published, ct),
            await jobs.CountAsync(x => x.Status == JobStatus.Closed, ct),
            await applications.CountAsync(ct),
            await applications.CountAsync(x => x.Status == JobApplicationStatus.Pending, ct),
            await applications.CountAsync(x => x.Status == JobApplicationStatus.Interview, ct),
            await applications.CountAsync(x => x.Status == JobApplicationStatus.Accepted, ct));
    }

    private static void Validate(CreateJobDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) || dto.Title.Trim().Length > 200)
            throw new ArgumentException("Название вакансии обязательно.");
        if (string.IsNullOrWhiteSpace(dto.CompanyName) || dto.CompanyName.Trim().Length > 200)
            throw new ArgumentException("Название компании обязательно.");
        if (string.IsNullOrWhiteSpace(dto.City))
            throw new ArgumentException("Укажите город.");
        if (string.IsNullOrWhiteSpace(dto.Description))
            throw new ArgumentException("Краткое описание обязательно.");
        if (dto.SalaryFrom.HasValue && dto.SalaryTo.HasValue && dto.SalaryFrom > dto.SalaryTo)
            throw new ArgumentException("Минимальная зарплата не может превышать максимальную.");
        if (dto.ApplicationDeadlineUtc.HasValue && dto.ApplicationDeadlineUtc.Value <= DateTime.UtcNow)
            throw new ArgumentException("Срок приёма откликов должен быть в будущем.");
    }

    private static Job ToEntity(CreateJobDto dto)
    {
        var job = new Job();
        Copy(job, dto);
        return job;
    }

    private static void Copy(Job job, CreateJobDto dto)
    {
        job.Title = dto.Title.Trim();
        job.CompanyName = dto.CompanyName.Trim();
        job.Category = dto.Category;
        job.City = dto.City.Trim();
        job.WorkFormat = dto.WorkFormat;
        job.EmploymentType = dto.EmploymentType;
        job.CareerExperienceLevel = dto.ExperienceLevel;
        job.SalaryFrom = dto.SalaryFrom;
        job.SalaryTo = dto.SalaryTo;
        job.Schedule = dto.Schedule?.Trim();
        job.FlexibleSchedule = dto.FlexibleSchedule;
        job.Description = dto.Description.Trim();
        job.FullDescription = dto.FullDescription?.Trim();
        job.Responsibilities = dto.Responsibilities?.Trim();
        job.Requirements = dto.Requirements?.Trim();
        job.Conditions = dto.Conditions?.Trim();
        job.RequiredSkills = dto.RequiredSkills?.Trim();
        job.ApplicationDeadlineUtc = dto.ApplicationDeadlineUtc;
    }

    private static string? ValidUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        if (Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri) &&
            (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            return uri.ToString();
        throw new ArgumentException("Ссылка должна начинаться с http:// или https://.");
    }

    private static string ProfileName(ApplicationUser user)
    {
        var name = string.Join(" ", new[] { user.Profile?.FirstName, user.Profile?.LastName }
            .Where(x => !string.IsNullOrWhiteSpace(x)));
        return name.Length > 0 ? name : "Пользователь";
    }
}
