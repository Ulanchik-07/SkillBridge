using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class SkillSwapService(
    IDbContextFactory<ApplicationDbContext> factory,
    IMatchingService matching) : ISkillSwapService
{
    public async Task<IReadOnlyList<SkillSwapUserDto>> GetAvailableUsersAsync(
        string currentUserId, SkillSwapFilterDto? filter = null, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        filter ??= new SkillSwapFilterDto();

        var currentWanted = await db.UserSkills.AsNoTracking()
            .Where(x => x.UserId == currentUserId && x.IsWanted)
            .Select(x => x.SkillId).ToListAsync(ct);
        var currentTeaching = await db.UserSkills.AsNoTracking()
            .Where(x => x.UserId == currentUserId && !x.IsWanted)
            .Select(x => x.SkillId).ToListAsync(ct);
        var skillNames = await db.Skills.AsNoTracking()
            .ToDictionaryAsync(x => x.Id, x => x.Name, ct);

        var usersQuery = db.Users.AsNoTracking()
            .Include(x => x.Profile)
            .Where(x => x.Id != currentUserId);

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            usersQuery = usersQuery.Where(x =>
                (x.Profile != null && ((x.Profile.FirstName ?? "").Contains(search) || (x.Profile.LastName ?? "").Contains(search))) ||
                db.UserSkills.Any(s => s.UserId == x.Id && s.Skill.Name.Contains(search)));
        }
        if (!string.IsNullOrWhiteSpace(filter.City))
            usersQuery = usersQuery.Where(x => x.Profile != null && x.Profile.City == filter.City);
        if (!string.IsNullOrWhiteSpace(filter.University))
            usersQuery = usersQuery.Where(x => x.Profile != null && x.Profile.University == filter.University);
        if (!string.IsNullOrWhiteSpace(filter.Category))
            usersQuery = usersQuery.Where(x => db.UserSkills.Any(s => s.UserId == x.Id && s.Skill.Category == filter.Category));
        if (filter.Level.HasValue)
            usersQuery = usersQuery.Where(x => db.UserSkills.Any(s => s.UserId == x.Id && !s.IsWanted && s.Level == filter.Level.Value));

        var users = await usersQuery.ToListAsync(ct);
        var result = new List<SkillSwapUserDto>();

        foreach (var user in users)
        {
            var userSkills = await db.UserSkills.AsNoTracking().Include(x => x.Skill)
                .Where(x => x.UserId == user.Id).ToListAsync(ct);
            var match = CalculateMatch(currentWanted, currentTeaching, userSkills, skillNames);
            if (match.TotalScore < filter.MinimumMatch) continue;
            result.Add(await ToUserDtoAsync(db, user, userSkills, match, ct));
        }

        result = filter.SortBy switch
        {
            "name" => result.OrderBy(x => x.DisplayName).ToList(),
            "recent" => result.OrderByDescending(x => x.Id).ToList(),
            _ => result.OrderByDescending(x => x.Match.TotalScore).ThenBy(x => x.DisplayName).ToList()
        };
        return result;
    }

    public async Task<SkillSwapUserDto?> GetUserAsync(string currentUserId, string userId, CancellationToken ct = default)
    {
        if (currentUserId == userId) return null;
        await using var db = await factory.CreateDbContextAsync(ct);
        var user = await db.Users.AsNoTracking().Include(x => x.Profile).FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (user is null) return null;
        var privacy = await db.UserSettings.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (privacy is not null && !privacy.ProfileVisible) return null;
        var currentWanted = await db.UserSkills.AsNoTracking().Where(x => x.UserId == currentUserId && x.IsWanted).Select(x => x.SkillId).ToListAsync(ct);
        var currentTeaching = await db.UserSkills.AsNoTracking().Where(x => x.UserId == currentUserId && !x.IsWanted).Select(x => x.SkillId).ToListAsync(ct);
        var userSkills = await db.UserSkills.AsNoTracking().Include(x => x.Skill).Where(x => x.UserId == userId).ToListAsync(ct);
        var names = await db.Skills.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);
        return await ToUserDtoAsync(db, user, userSkills, CalculateMatch(currentWanted, currentTeaching, userSkills, names), ct);
    }

    public async Task<IReadOnlyList<UserSkillDto>> GetMyTeachingSkillsAsync(string currentUserId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        return await db.UserSkills.AsNoTracking().Include(x => x.Skill)
            .Where(x => x.UserId == currentUserId && !x.IsWanted)
            .Select(x => new UserSkillDto(x.SkillId, x.Skill.Name, x.Skill.Category, x.Level, false))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<SkillSwapUserDto>> GetRecommendationsAsync(string currentUserId, int count = 3, CancellationToken ct = default)
    {
        var users = await GetAvailableUsersAsync(currentUserId, new SkillSwapFilterDto { SortBy = "match" }, ct);
        return users.Take(count).ToList();
    }

    public async Task<SkillExchangeRequestDto> CreateRequestAsync(
        string currentUserId, CreateSkillExchangeRequestDto dto, CancellationToken ct = default)
    {
        if (dto is null) throw new ArgumentException("Данные заявки не указаны.");
        if (currentUserId == dto.ReceiverId) throw new InvalidOperationException("Нельзя отправить заявку самому себе.");
        if (dto.OfferedSkillId == dto.RequestedSkillId) throw new InvalidOperationException("Навыки предложения и изучения должны различаться.");

        await using var db = await factory.CreateDbContextAsync(ct);
        var receiverExists = await db.Users.AnyAsync(x => x.Id == dto.ReceiverId, ct);
        if (!receiverExists) throw new InvalidOperationException("Получатель заявки не найден.");

        var offeredExists = await db.UserSkills.AnyAsync(x =>
            x.UserId == currentUserId && x.SkillId == dto.OfferedSkillId && !x.IsWanted, ct);
        var requestedExists = await db.UserSkills.AnyAsync(x =>
            x.UserId == dto.ReceiverId && x.SkillId == dto.RequestedSkillId && !x.IsWanted, ct);
        if (!offeredExists) throw new InvalidOperationException("Выбранный навык для обучения не принадлежит вашему профилю.");
        if (!requestedExists) throw new InvalidOperationException("Получатель не владеет выбранным навыком.");

        var duplicate = await db.SkillExchangeRequests.AnyAsync(x =>
            x.SenderId == currentUserId && x.ReceiverId == dto.ReceiverId &&
            x.OfferedSkillId == dto.OfferedSkillId && x.RequestedSkillId == dto.RequestedSkillId &&
            (x.Status == RequestStatus.Pending || x.Status == RequestStatus.Accepted), ct);
        if (duplicate) throw new InvalidOperationException("Активная заявка на этот обмен уже существует.");

        var request = new SkillExchangeRequest
        {
            SenderId = currentUserId,
            ReceiverId = dto.ReceiverId,
            OfferedSkillId = dto.OfferedSkillId,
            RequestedSkillId = dto.RequestedSkillId,
            Format = dto.Format,
            PreferredTime = dto.PreferredTime?.Trim(),
            Message = dto.Message?.Trim(),
            Status = RequestStatus.Pending
        };
        db.SkillExchangeRequests.Add(request);
        db.Notifications.Add(new Notification
        {
            UserId = dto.ReceiverId,
            Title = "Новая заявка на обмен навыками",
            Body = "Пользователь отправил вам предложение обмена навыками."
        });
        await db.SaveChangesAsync(ct);
        return await ToRequestDtoAsync(db, request, ct);
    }

    public Task<IReadOnlyList<SkillExchangeRequestDto>> GetIncomingAsync(string currentUserId, CancellationToken ct = default) =>
        GetRequestsAsync(db => db.SkillExchangeRequests.Where(x => x.ReceiverId == currentUserId), ct);

    public Task<IReadOnlyList<SkillExchangeRequestDto>> GetOutgoingAsync(string currentUserId, CancellationToken ct = default) =>
        GetRequestsAsync(db => db.SkillExchangeRequests.Where(x => x.SenderId == currentUserId), ct);

    public Task<IReadOnlyList<SkillExchangeRequestDto>> GetByStatusAsync(string currentUserId, RequestStatus status, CancellationToken ct = default) =>
        GetRequestsAsync(db => db.SkillExchangeRequests.Where(x =>
            (x.SenderId == currentUserId || x.ReceiverId == currentUserId) && x.Status == status), ct);

    public async Task AcceptAsync(string currentUserId, int requestId, CancellationToken ct = default) =>
        await ChangeStatusAsync(currentUserId, requestId, RequestStatus.Accepted, true, ct);

    public async Task RejectAsync(string currentUserId, int requestId, CancellationToken ct = default) =>
        await ChangeStatusAsync(currentUserId, requestId, RequestStatus.Rejected, true, ct);

    public async Task CancelAsync(string currentUserId, int requestId, CancellationToken ct = default) =>
        await ChangeStatusAsync(currentUserId, requestId, RequestStatus.Cancelled, false, ct);

    public async Task CompleteAsync(string currentUserId, int requestId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var request = await db.SkillExchangeRequests.FirstOrDefaultAsync(x => x.Id == requestId, ct)
            ?? throw new InvalidOperationException("Заявка не найдена.");
        if (request.SenderId != currentUserId && request.ReceiverId != currentUserId)
            throw new UnauthorizedAccessException("Вы не участвуете в этом обмене.");
        if (request.Status != RequestStatus.Accepted)
            throw new InvalidOperationException("Завершить можно только принятый обмен.");
        request.Status = RequestStatus.Completed;
        request.CompletedAtUtc = DateTime.UtcNow;
        db.Notifications.Add(new Notification
        {
            UserId = request.SenderId == currentUserId ? request.ReceiverId : request.SenderId,
            Title = "Обмен навыками завершён",
            Body = "Участник отметил обмен как завершённый."
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<SkillSwapStatisticsDto> GetStatisticsAsync(string currentUserId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var available = await GetAvailableUsersAsync(currentUserId, null, ct);
        return new SkillSwapStatisticsDto(
            available.Count,
            await db.SkillExchangeRequests.CountAsync(x => x.ReceiverId == currentUserId && x.Status == RequestStatus.Pending, ct),
            await db.SkillExchangeRequests.CountAsync(x => (x.SenderId == currentUserId || x.ReceiverId == currentUserId) && x.Status == RequestStatus.Accepted, ct),
            await db.SkillExchangeRequests.CountAsync(x => (x.SenderId == currentUserId || x.ReceiverId == currentUserId) && x.Status == RequestStatus.Completed, ct));
    }

    private SkillMatchDto CalculateMatch(
        IReadOnlyCollection<int> currentWanted,
        IReadOnlyCollection<int> currentTeaching,
        IReadOnlyCollection<UserSkill> otherSkills,
        IReadOnlyDictionary<int, string> names)
    {
        var otherTeaching = otherSkills.Where(x => !x.IsWanted).Select(x => x.SkillId).ToList();
        var otherWanted = otherSkills.Where(x => x.IsWanted).Select(x => x.SkillId).ToList();
        return matching.Calculate(currentWanted, otherTeaching, otherWanted, currentTeaching, names);
    }

    private async Task<SkillSwapUserDto> ToUserDtoAsync(
        ApplicationDbContext db, ApplicationUser user, IReadOnlyCollection<UserSkill> skills,
        SkillMatchDto match, CancellationToken ct)
    {
        var profile = await db.UserProfiles.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == user.Id, ct);
        var teaching = skills.Where(x => !x.IsWanted).Select(x => new UserSkillDto(x.SkillId, x.Skill.Name, x.Skill.Category, x.Level, false)).ToList();
        var wanted = skills.Where(x => x.IsWanted).Select(x => new UserSkillDto(x.SkillId, x.Skill.Name, x.Skill.Category, x.Level, true)).ToList();
        var displayName = string.Join(" ", new[] { profile?.FirstName, profile?.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))) is { Length: > 0 } name ? name : "Пользователь";
        var initials = string.Join("", new[] { profile?.FirstName, profile?.LastName }.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => char.ToUpper(x![0]))) is { Length: > 0 } value ? value[..Math.Min(2, value.Length)] : "SB";
        return new SkillSwapUserDto(user.Id, initials, displayName, profile?.City, profile?.University, profile?.Specialty, profile?.Description, teaching, wanted, match);
    }

    private async Task<IReadOnlyList<SkillExchangeRequestDto>> GetRequestsAsync(
        Func<ApplicationDbContext, IQueryable<SkillExchangeRequest>> query, CancellationToken ct)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var requests = await query(db).Include(x => x.Sender.Profile).Include(x => x.Receiver.Profile)
            .Include(x => x.OfferedSkill).Include(x => x.RequestedSkill)
            .OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        var result = new List<SkillExchangeRequestDto>();
        foreach (var request in requests) result.Add(await ToRequestDtoAsync(db, request, ct));
        return result;
    }

    private async Task<SkillExchangeRequestDto> ToRequestDtoAsync(
        ApplicationDbContext db, SkillExchangeRequest request, CancellationToken ct)
    {
        await db.Entry(request).Reference(x => x.Sender).LoadAsync(ct);
        await db.Entry(request).Reference(x => x.Receiver).LoadAsync(ct);
        await db.Entry(request).Reference(x => x.OfferedSkill).LoadAsync(ct);
        await db.Entry(request).Reference(x => x.RequestedSkill).LoadAsync(ct);
        await db.Entry(request.Sender).Reference(x => x.Profile).LoadAsync(ct);
        await db.Entry(request.Receiver).Reference(x => x.Profile).LoadAsync(ct);
        static string Name(ApplicationUser user) => string.Join(" ", new[] { user.Profile?.FirstName, user.Profile?.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))) is { Length: > 0 } name ? name : "Пользователь";
        return new SkillExchangeRequestDto(request.Id, request.SenderId, Name(request.Sender),
            request.ReceiverId, Name(request.Receiver), request.OfferedSkillId, request.OfferedSkill.Name,
            request.RequestedSkillId, request.RequestedSkill.Name, request.Status, request.Format,
            request.PreferredTime, request.Message, request.CreatedAtUtc);
    }

    private async Task ChangeStatusAsync(
        string currentUserId, int requestId, RequestStatus targetStatus, bool receiverOnly, CancellationToken ct)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var request = await db.SkillExchangeRequests.FirstOrDefaultAsync(x => x.Id == requestId, ct)
            ?? throw new InvalidOperationException("Заявка не найдена.");
        if (receiverOnly)
        {
            if (request.ReceiverId != currentUserId) throw new UnauthorizedAccessException("Только получатель может изменить статус заявки.");
        }
        else
        {
            if (request.SenderId != currentUserId) throw new UnauthorizedAccessException("Только отправитель может отменить заявку.");
        }
        if (request.Status != RequestStatus.Pending)
            throw new InvalidOperationException("Изменить статус можно только у ожидающей заявки.");

        request.Status = targetStatus;
        if (targetStatus == RequestStatus.Accepted) request.AcceptedAtUtc = DateTime.UtcNow;
        db.Notifications.Add(new Notification
        {
            UserId = receiverOnly ? request.SenderId : request.ReceiverId,
            Title = targetStatus switch
            {
                RequestStatus.Accepted => "Заявка на обмен принята",
                RequestStatus.Rejected => "Заявка на обмен отклонена",
                RequestStatus.Cancelled => "Заявка на обмен отменена",
                _ => "Статус заявки обновлён"
            },
            Body = "Статус заявки на обмен навыками изменился."
        });
        await db.SaveChangesAsync(ct);
    }
}
