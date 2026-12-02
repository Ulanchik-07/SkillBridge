using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class TeamFinderService(
    IDbContextFactory<ApplicationDbContext> factory,
    IMatchingService matching) : ITeamFinderService
{
    public async Task<IReadOnlyList<ProjectDto>> GetMyProjectsAsync(
        string ownerId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var projects = await db.Projects.AsNoTracking()
            .Include(x => x.Owner).Include(x => x.Owner.Profile).Include(x => x.Roles).Include(x => x.Members)
            .Where(x => x.OwnerId == ownerId).ToListAsync(ct);
        return await MapProjectDtosAsync(db, ownerId, projects, ct);
    }

    public async Task<IReadOnlyList<ProjectDto>> GetMyTeamsAsync(
        string memberId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var projects = await db.ProjectMembers.AsNoTracking()
            .Include(x => x.Project).ThenInclude(x => x.Owner).ThenInclude(x => x.Profile)
            .Include(x => x.Project).ThenInclude(x => x.Roles)
            .Include(x => x.Project).ThenInclude(x => x.Members)
            .Where(x => x.UserId == memberId)
            .Select(x => x.Project).ToListAsync(ct);
        return await MapProjectDtosAsync(db, memberId, projects, ct);
    }

    public async Task<IReadOnlyList<ProjectDto>> GetProjectsAsync(
        string userId, ProjectFilterDto? filter = null, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        filter ??= new ProjectFilterDto();
        var query = db.Projects.AsNoTracking()
            .Include(x => x.Owner).Include(x => x.Owner.Profile)
            .Include(x => x.Roles).Include(x => x.Members).AsQueryable();
        query = query.Where(x => !x.IsHidden);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var s = filter.Search.Trim();
            query = query.Where(x => x.Title.Contains(s) || x.Description.Contains(s) ||
                x.Roles.Any(r => r.Name.Contains(s) || (r.RequiredSkills ?? "").Contains(s)));
        }
        if (!string.IsNullOrWhiteSpace(filter.Category))
            query = query.Where(x => x.Category == filter.Category);
        if (!string.IsNullOrWhiteSpace(filter.City))
            query = query.Where(x => x.City == filter.City);
        if (filter.WorkFormat.HasValue)
            query = query.Where(x => x.WorkFormat == filter.WorkFormat.Value);
        if (filter.Status.HasValue)
            query = query.Where(x => x.Status == filter.Status.Value);
        if (filter.OnlyWithOpenSlots)
            query = query.Where(x => x.Roles.Sum(r => r.Slots) > x.Members.Count);
        if (!string.IsNullOrWhiteSpace(filter.RequiredSkill))
            query = query.Where(x => x.Roles.Any(r => (r.RequiredSkills ?? "").Contains(filter.RequiredSkill)));

        var projects = await query.ToListAsync(ct);
        var skillNames = await db.Skills.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var userSkillIds = await db.UserSkills.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsWanted).Select(x => x.SkillId).ToListAsync(ct);
        var result = new List<ProjectDto>();

        foreach (var project in projects)
        {
            var match = await CalculateProjectMatchAsync(db, project, userSkillIds, skillNames, ct);
            if (match.Percentage < filter.MinimumMatch && match.HasEnoughData) continue;
            var openSlots = Math.Max(0, project.Roles.Sum(x => x.Slots) - project.Members.Count);
            var roles = project.Roles.Select(x => new ProjectRoleDto(x.Id, x.Name, x.Description,
                x.RequiredSkills, x.RequiredLevel, x.Slots)).ToList();
            result.Add(new ProjectDto(project.Id, project.Title, project.Description, project.Category,
                project.Status, project.WorkFormat, project.City, project.Members.Count, project.MaxMembers,
                openSlots, project.CreatedAtUtc, ProfileName(project.Owner), project.IsDemo, roles, match));
        }

        return filter.SortBy switch
        {
            "name" => result.OrderBy(x => x.Title).ToList(),
            "match" => result.OrderByDescending(x => x.Match.HasEnoughData)
                .ThenByDescending(x => x.Match.Percentage).ThenByDescending(x => x.CreatedAtUtc).ToList(),
            _ => result.OrderByDescending(x => x.CreatedAtUtc).ToList()
        };
    }

    public async Task<ProjectDetailsDto?> GetProjectAsync(
        string userId, int projectId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.AsNoTracking().Include(x => x.Owner).Include(x => x.Owner.Profile)
            .Include(x => x.Roles).Include(x => x.Members).ThenInclude(x => x.User).ThenInclude(x => x.Profile)
            .FirstOrDefaultAsync(x => x.Id == projectId && (!x.IsHidden || x.OwnerId == userId), ct);
        if (project is null) return null;
        var names = await db.Skills.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var userSkills = await db.UserSkills.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsWanted).Select(x => x.SkillId).ToListAsync(ct);
        var match = await CalculateProjectMatchAsync(db, project, userSkills, names, ct);
        var roles = project.Roles.Select(x => new ProjectRoleDto(x.Id, x.Name, x.Description,
            x.RequiredSkills, x.RequiredLevel, x.Slots)).ToList();
        var members = project.Members.Select(x => new ProjectMemberDto(x.UserId,
            ProfileName(x.User), x.RoleName, x.JoinedAtUtc)).ToList();
        return new ProjectDetailsDto(project.Id, project.Title, project.Description,
            project.FullDescription, project.Goal, project.Category, project.Status,
            project.WorkFormat, project.City, project.Members.Count, project.MaxMembers,
            project.TargetEndUtc, project.GithubUrl, project.ExternalUrl, project.CreatedAtUtc,
            project.OwnerId, ProfileName(project.Owner), project.IsDemo, roles, members, match);
    }

    public async Task<ProjectDetailsDto> CreateProjectAsync(
        string ownerId, CreateProjectDto dto, CancellationToken ct = default)
    {
        ValidateProjectDto(dto.Title, dto.Description, dto.Category, dto.MaxMembers,
            dto.GithubUrl, dto.ExternalUrl);
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = new Project
        {
            OwnerId = ownerId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            FullDescription = dto.FullDescription?.Trim(),
            Goal = dto.Goal?.Trim(),
            Category = dto.Category.Trim(),
            WorkFormat = dto.WorkFormat,
            City = dto.City?.Trim(),
            MaxMembers = dto.MaxMembers,
            TargetEndUtc = dto.TargetEndUtc,
            GithubUrl = ValidOptionalUrl(dto.GithubUrl),
            ExternalUrl = ValidOptionalUrl(dto.ExternalUrl),
            Status = ProjectStatus.Recruiting,
            IsDemo = false
        };

        foreach (var roleDto in dto.Roles)
        {
            ValidateRoleDto(roleDto);
            project.Roles.Add(new ProjectRole
            {
                Name = roleDto.Name.Trim(),
                Description = roleDto.Description?.Trim(),
                RequiredSkills = roleDto.RequiredSkills?.Trim(),
                RequiredLevel = roleDto.RequiredLevel,
                Slots = roleDto.Slots
            });
        }

        db.Projects.Add(project);
        await db.SaveChangesAsync(ct);
        db.ProjectMembers.Add(new ProjectMember
        {
            ProjectId = project.Id,
            UserId = ownerId,
            RoleName = "Owner"
        });
        await db.SaveChangesAsync(ct);
        return (await GetProjectAsync(ownerId, project.Id, ct))!;
    }

    public async Task UpdateProjectAsync(
        string ownerId, int projectId, UpdateProjectDto dto, CancellationToken ct = default)
    {
        ValidateProjectDto(dto.Title, dto.Description, dto.Category, dto.MaxMembers,
            dto.GithubUrl, dto.ExternalUrl);
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.Include(x => x.Members).FirstOrDefaultAsync(x => x.Id == projectId, ct)
            ?? throw new InvalidOperationException("Проект не найден.");
        EnsureOwner(project, ownerId);
        if (dto.MaxMembers < project.Members.Count)
            throw new InvalidOperationException("Нельзя установить размер команды меньше количества участников.");
        project.Title = dto.Title.Trim();
        project.Description = dto.Description.Trim();
        project.FullDescription = dto.FullDescription?.Trim();
        project.Goal = dto.Goal?.Trim();
        project.Category = dto.Category.Trim();
        project.WorkFormat = dto.WorkFormat;
        project.City = dto.City?.Trim();
        project.MaxMembers = dto.MaxMembers;
        project.TargetEndUtc = dto.TargetEndUtc;
        project.GithubUrl = ValidOptionalUrl(dto.GithubUrl);
        project.ExternalUrl = ValidOptionalUrl(dto.ExternalUrl);
        await db.SaveChangesAsync(ct);
    }
    public async Task RemoveMemberAsync(
        string ownerId, int projectId, string memberId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.FirstOrDefaultAsync(x => x.Id == projectId, ct)
            ?? throw new InvalidOperationException("Проект не найден.");
        EnsureOwner(project, ownerId);
        if (memberId == ownerId)
            throw new InvalidOperationException("Владелец не может удалить самого себя.");
        var member = await db.ProjectMembers.FirstOrDefaultAsync(x =>
            x.ProjectId == projectId && x.UserId == memberId, ct)
            ?? throw new InvalidOperationException("Участник не найден.");
        db.ProjectMembers.Remove(member);
        db.Notifications.Add(new Notification
        {
            UserId = memberId,
            Title = "Удалены из команды проекта",
            Body = $"Вас удалили из проекта «{project.Title}»."
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task LeaveProjectAsync(
        string memberId, int projectId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.FirstOrDefaultAsync(x => x.Id == projectId, ct)
            ?? throw new InvalidOperationException("Проект не найден.");
        if (project.OwnerId == memberId)
            throw new InvalidOperationException("Владелец не может покинуть проект без передачи владения.");
        var member = await db.ProjectMembers.FirstOrDefaultAsync(x =>
            x.ProjectId == projectId && x.UserId == memberId, ct)
            ?? throw new InvalidOperationException("Вы не состоите в команде.");
        db.ProjectMembers.Remove(member);
        await db.SaveChangesAsync(ct);
    }

    public async Task ChangeProjectStatusAsync(
        string ownerId, int projectId, ProjectStatus status, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.FirstOrDefaultAsync(x => x.Id == projectId, ct)
            ?? throw new InvalidOperationException("Проект не найден.");
        EnsureOwner(project, ownerId);
        if (!ProjectStatusRules.CanChange(project.Status, status))
            throw new InvalidOperationException("Этот переход статуса проекта запрещён.");
        project.Status = status;
        if (status == ProjectStatus.Completed)
        {
            foreach (var member in await db.ProjectMembers.Where(x => x.ProjectId == projectId).ToListAsync(ct))
            {
                db.Notifications.Add(new Notification
                {
                    UserId = member.UserId,
                    Title = "Проект завершён",
                    Body = $"Проект «{project.Title}» отмечен как завершённый."
                });
            }
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task SetRecruitingAsync(
        string ownerId, int projectId, bool recruiting, CancellationToken ct = default)
    {
        var status = recruiting ? ProjectStatus.Recruiting : ProjectStatus.InProgress;
        await ChangeProjectStatusAsync(ownerId, projectId, status, CancellationToken.None);
    }

    public async Task<TeamFinderStatisticsDto> GetStatisticsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var available = await db.Projects.CountAsync(x =>
            (x.Status == ProjectStatus.Recruiting || x.Status == ProjectStatus.InProgress) &&
            x.OwnerId != userId, ct);
        var teams = await db.ProjectMembers.CountAsync(x => x.UserId == userId, ct);
        var applications = await db.ProjectApplications.CountAsync(x =>
            x.ApplicantId == userId && x.Status == ApplicationStatus.Pending, ct);
        var completed = await db.ProjectMembers.CountAsync(x =>
            x.UserId == userId && x.Project.Status == ProjectStatus.Completed, ct);
        return new TeamFinderStatisticsDto(available, teams, applications, completed);
    }

    private async Task<IReadOnlyList<ProjectDto>> MapProjectDtosAsync(
        ApplicationDbContext db, string userId, IReadOnlyCollection<Project> projects, CancellationToken ct)
    {
        var names = await db.Skills.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var skills = await db.UserSkills.AsNoTracking().Where(x => x.UserId == userId && !x.IsWanted)
            .Select(x => x.SkillId).ToListAsync(ct);
        var result = new List<ProjectDto>();
        foreach (var project in projects)
        {
            var match = await CalculateProjectMatchAsync(db, project, skills, names, ct);
            result.Add(new ProjectDto(project.Id, project.Title, project.Description, project.Category,
                project.Status, project.WorkFormat, project.City, project.Members.Count, project.MaxMembers,
                Math.Max(0, project.Roles.Sum(x => x.Slots) - project.Members.Count),
                project.CreatedAtUtc, ProfileName(project.Owner), project.IsDemo,
                project.Roles.Select(x => new ProjectRoleDto(x.Id, x.Name, x.Description,
                    x.RequiredSkills, x.RequiredLevel, x.Slots)).ToList(), match));
        }
        return result;
    }

    private async Task<ProjectMatchDto> CalculateProjectMatchAsync(
        ApplicationDbContext db, Project project, IReadOnlyCollection<int> userSkillIds,
        IReadOnlyDictionary<int, string> skillNames, CancellationToken ct)
    {
        var roles = new List<(int RoleId, string RoleName, IReadOnlyCollection<int> SkillIds)>();
        foreach (var role in project.Roles)
        {
            var skillIds = await ParseSkillIds(db, role.RequiredSkills);
            roles.Add((role.Id, role.Name, skillIds));
        }
        return matching.CalculateProjectMatch(userSkillIds, roles.Select(x => x.Item3).ToList(),
            skillNames, roles);
    }

    private static async Task<IReadOnlyCollection<int>> ParseSkillIds(
        ApplicationDbContext db, string? requiredSkills)
    {
        if (string.IsNullOrWhiteSpace(requiredSkills)) return [];
        var names = requiredSkills.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return await db.Skills.Where(x => names.Contains(x.Name)).Select(x => x.Id).ToListAsync();
    }

    private async Task<IReadOnlyList<ProjectApplicationDto>> MapApplicationsAsync(
        ApplicationDbContext db, IReadOnlyCollection<ProjectApplication> applications, CancellationToken ct)
    {
        var names = await db.Skills.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        var result = new List<ProjectApplicationDto>();
        foreach (var application in applications)
        {
            var userSkills = await db.UserSkills.AsNoTracking()
                .Where(x => x.UserId == application.ApplicantId && !x.IsWanted)
                .Select(x => x.SkillId).ToListAsync(ct);
            var roleSkills = await ParseSkillIds(db, application.ProjectRole?.RequiredSkills);
            var match = matching.CalculateProjectMatch(userSkills,
                [roleSkills], names,
                application.ProjectRole is null
                    ? []
                    : [(application.ProjectRole.Id, application.ProjectRole.Name, roleSkills)]);
            result.Add(new ProjectApplicationDto(application.Id, application.ProjectId,
                application.Project.Title, application.ApplicantId, ProfileName(application.Applicant),
                application.ProjectRoleId, application.ProjectRole?.Name, application.Motivation,
                application.Experience, application.PortfolioUrl, application.Message,
                application.Status, match, application.CreatedAtUtc));
        }
        return result;
    }

    private static void EnsureOwner(Project project, string ownerId)
    {
        if (project.OwnerId != ownerId)
            throw new UnauthorizedAccessException("Только владелец может выполнить это действие.");
    }

    private static void ValidateProjectDto(string title, string description, string category,
        int maxMembers, string? githubUrl, string? externalUrl)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 200)
            throw new ArgumentException("Название проекта должно содержать от 1 до 200 символов.");
        if (string.IsNullOrWhiteSpace(description) || description.Trim().Length > 4000)
            throw new ArgumentException("Краткое описание обязательно и не должно превышать 4000 символов.");
        if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Выберите категорию.");
        if (maxMembers is < 2 or > 100) throw new ArgumentException("Размер команды должен быть от 2 до 100.");
        ValidOptionalUrl(githubUrl);
        ValidOptionalUrl(externalUrl);
    }

    private static void ValidateRoleDto(CreateProjectRoleDto role)
    {
        if (string.IsNullOrWhiteSpace(role.Name) || role.Name.Trim().Length > 100)
            throw new ArgumentException("Название роли должно содержать от 1 до 100 символов.");
        if (role.Slots is < 1 or > 50)
            throw new ArgumentException("Количество мест роли должно быть от 1 до 50.");
    }

    private static string? ValidOptionalUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        if (Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) &&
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
    public async Task AddRoleAsync(
        string ownerId, int projectId, CreateProjectRoleDto dto, CancellationToken ct = default)
    {
        ValidateRoleDto(dto);
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.FirstOrDefaultAsync(x => x.Id == projectId, ct)
            ?? throw new InvalidOperationException("Проект не найден.");
        EnsureOwner(project, ownerId);
        db.ProjectRoles.Add(new ProjectRole
        {
            ProjectId = projectId,
            Name = dto.Name.Trim(),
            Description = dto.Description?.Trim(),
            RequiredSkills = dto.RequiredSkills?.Trim(),
            RequiredLevel = dto.RequiredLevel,
            Slots = dto.Slots
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateRoleAsync(
        string ownerId, int roleId, CreateProjectRoleDto dto, CancellationToken ct = default)
    {
        ValidateRoleDto(dto);
        await using var db = await factory.CreateDbContextAsync(ct);
        var role = await db.ProjectRoles.Include(x => x.Project).FirstOrDefaultAsync(x => x.Id == roleId, ct)
            ?? throw new InvalidOperationException("Роль не найдена.");
        EnsureOwner(role.Project, ownerId);
        role.Name = dto.Name.Trim();
        role.Description = dto.Description?.Trim();
        role.RequiredSkills = dto.RequiredSkills?.Trim();
        role.RequiredLevel = dto.RequiredLevel;
        role.Slots = dto.Slots;
        await db.SaveChangesAsync(ct);
    }

    public async Task RemoveRoleAsync(string ownerId, int roleId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var role = await db.ProjectRoles.Include(x => x.Project).FirstOrDefaultAsync(x => x.Id == roleId, ct)
            ?? throw new InvalidOperationException("Роль не найдена.");
        EnsureOwner(role.Project, ownerId);
        var used = await db.ProjectMembers.AnyAsync(x => x.ProjectId == role.ProjectId && x.RoleName == role.Name, ct);
        if (used) throw new InvalidOperationException("Нельзя удалить роль, к которой привязаны участники.");
        db.ProjectRoles.Remove(role);
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> ApplyAsync(
        string applicantId, int projectId, CreateProjectApplicationDto dto, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.Include(x => x.Members).Include(x => x.Roles)
            .FirstOrDefaultAsync(x => x.Id == projectId, ct)
            ?? throw new InvalidOperationException("Проект не найден.");
        if (project.OwnerId == applicantId)
            throw new InvalidOperationException("Нельзя подавать заявку на собственный проект.");
        if (!ProjectStatusRules.AllowsApplications(project.Status))
            throw new InvalidOperationException("На этот проект нельзя подавать заявки.");
        if (project.Members.Any(x => x.UserId == applicantId))
            throw new InvalidOperationException("Вы уже являетесь участником проекта.");
        var role = project.Roles.FirstOrDefault(x => x.Id == dto.ProjectRoleId)
            ?? throw new InvalidOperationException("Роль не найдена.");
        var roleMemberCount = await db.ProjectMembers.CountAsync(x =>
            x.ProjectId == projectId && x.RoleName == role.Name, ct);
        if (roleMemberCount >= role.Slots)
            throw new InvalidOperationException("Свободные места для этой роли закончились.");
        if (project.Members.Count >= project.MaxMembers)
            throw new InvalidOperationException("Команда проекта заполнена.");
        if (await db.ProjectApplications.AnyAsync(x =>
            x.ProjectId == projectId && x.ApplicantId == applicantId &&
            x.Status == ApplicationStatus.Pending, ct))
            throw new InvalidOperationException("Активная заявка на этот проект уже существует.");

        var application = new ProjectApplication
        {
            ProjectId = projectId,
            ApplicantId = applicantId,
            ProjectRoleId = role.Id,
            Message = dto.Message?.Trim(),
            Motivation = dto.Motivation?.Trim(),
            Experience = dto.Experience?.Trim(),
            PortfolioUrl = ValidOptionalUrl(dto.PortfolioUrl),
            Status = ApplicationStatus.Pending
        };
        db.ProjectApplications.Add(application);
        db.Notifications.Add(new Notification
        {
            UserId = project.OwnerId,
            Title = "Новая заявка на участие в проекте",
            Body = $"Получена заявка на роль «{role.Name}»."
        });
        await db.SaveChangesAsync(ct);
        return application.Id;
    }

    public async Task CancelApplicationAsync(
        string applicantId, int applicationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var application = await db.ProjectApplications.FirstOrDefaultAsync(x => x.Id == applicationId, ct)
            ?? throw new InvalidOperationException("Заявка не найдена.");
        if (application.ApplicantId != applicantId)
            throw new UnauthorizedAccessException("Нельзя отменить чужую заявку.");
        if (!ProjectApplicationStatusRules.CanWithdraw(application.Status))
            throw new InvalidOperationException("Отменить можно только ожидающую заявку.");
        application.Status = ApplicationStatus.Withdrawn;
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ProjectApplicationDto>> GetMyApplicationsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var applications = await db.ProjectApplications.AsNoTracking()
            .Include(x => x.Project).Include(x => x.Applicant).Include(x => x.Applicant.Profile)
            .Include(x => x.ProjectRole).Where(x => x.ApplicantId == userId)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        return await MapApplicationsAsync(db, applications, ct);
    }

    public async Task<IReadOnlyList<ProjectApplicationDto>> GetProjectApplicationsAsync(
        string ownerId, int projectId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var project = await db.Projects.FirstOrDefaultAsync(x => x.Id == projectId, ct)
            ?? throw new InvalidOperationException("Проект не найден.");
        EnsureOwner(project, ownerId);
        var applications = await db.ProjectApplications.AsNoTracking()
            .Include(x => x.Project).Include(x => x.Applicant).Include(x => x.Applicant.Profile)
            .Include(x => x.ProjectRole).Where(x => x.ProjectId == projectId)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        return await MapApplicationsAsync(db, applications, ct);
    }

    public async Task AcceptApplicationAsync(
        string ownerId, int applicationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var application = await db.ProjectApplications.Include(x => x.Project)
            .Include(x => x.ProjectRole).FirstOrDefaultAsync(x => x.Id == applicationId, ct)
            ?? throw new InvalidOperationException("Заявка не найдена.");
        EnsureOwner(application.Project, ownerId);
        if (!ProjectApplicationStatusRules.CanAccept(application.Status))
            throw new InvalidOperationException("Принять можно только ожидающую заявку.");
        if (!ProjectStatusRules.AllowsApplications(application.Project.Status))
            throw new InvalidOperationException("Проект больше не принимает заявки.");

        var project = await db.Projects.Include(x => x.Members).Include(x => x.Roles)
            .FirstAsync(x => x.Id == application.ProjectId, ct);
        var role = application.ProjectRole
            ?? project.Roles.FirstOrDefault(x => x.Id == application.ProjectRoleId);
        if (role is null) throw new InvalidOperationException("Роль не найдена.");
        if (project.Members.Count >= project.MaxMembers)
            throw new InvalidOperationException("Команда проекта заполнена.");
        var roleCount = project.Members.Count(x => x.RoleName == role.Name);
        if (roleCount >= role.Slots)
            throw new InvalidOperationException("Свободные места для роли закончились.");
        if (project.Members.Any(x => x.UserId == application.ApplicantId))
            throw new InvalidOperationException("Пользователь уже состоит в команде.");

        application.Status = ApplicationStatus.Accepted;
        db.ProjectMembers.Add(new ProjectMember
        {
            ProjectId = project.Id,
            UserId = application.ApplicantId,
            RoleName = role.Name
        });
        db.Notifications.Add(new Notification
        {
            UserId = application.ApplicantId,
            Title = "Заявка на участие принята",
            Body = $"Вас приняли в проект «{project.Title}» на роль «{role.Name}»."
        });
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    public async Task RejectApplicationAsync(
        string ownerId, int applicationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var application = await db.ProjectApplications.Include(x => x.Project)
            .FirstOrDefaultAsync(x => x.Id == applicationId, ct)
            ?? throw new InvalidOperationException("Заявка не найдена.");
        EnsureOwner(application.Project, ownerId);
        if (!ProjectApplicationStatusRules.CanReject(application.Status))
            throw new InvalidOperationException("Отклонить можно только ожидающую заявку.");
        application.Status = ApplicationStatus.Rejected;
        db.Notifications.Add(new Notification
        {
            UserId = application.ApplicantId,
            Title = "Заявка на участие отклонена",
            Body = "Владелец отклонил вашу заявку."
        });
        await db.SaveChangesAsync(ct);
    }
}
