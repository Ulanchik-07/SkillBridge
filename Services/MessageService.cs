using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.DTOs;
using SkillBridge.Interfaces;
using SkillBridge.Models;

namespace SkillBridge.Services;

public sealed class MessageService(IDbContextFactory<ApplicationDbContext> factory) : IMessageService
{
    public async Task<IReadOnlyList<ConversationDto>> GetConversationsAsync(
        string userId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var conversations = await db.ConversationParticipants.AsNoTracking()
            .Include(x => x.Conversation).ThenInclude(x => x.Participants).ThenInclude(x => x.User).ThenInclude(x => x.Profile)
            .Include(x => x.Conversation).ThenInclude(x => x.Messages)
            .Where(x => x.UserId == userId)
            .Select(x => x.Conversation).Distinct()
            .ToListAsync(ct);

        var result = new List<ConversationDto>();
        foreach (var conversation in conversations)
        {
            var other = conversation.Participants.FirstOrDefault(x => x.UserId != userId)?.User;
            if (other is null) continue;
            var last = conversation.Messages.OrderByDescending(x => x.SentAtUtc).FirstOrDefault();
            var unread = conversation.Messages.Count(x => x.SenderId != userId && !x.IsRead);
            var name = ProfileName(other);
            result.Add(new ConversationDto(conversation.Id, other.Id, name,
                last?.Text, last?.SentAtUtc, unread));
        }
        return result.OrderByDescending(x => x.LastMessageAtUtc).ToList();
    }

    public async Task<int> GetOrCreateConversationAsync(
        string userId, string otherUserId, CancellationToken ct = default)
    {
        if (userId == otherUserId)
            throw new InvalidOperationException("Нельзя создать диалог с самим собой.");
        await using var db = await factory.CreateDbContextAsync(ct);
        var current = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (current is not null && AccountPolicy.IsBlocked(current, DateTimeOffset.UtcNow))
            throw new UnauthorizedAccessException("Аккаунт заблокирован.");
        if (!await db.Users.AnyAsync(x => x.Id == otherUserId, ct))
            throw new InvalidOperationException("Пользователь не найден.");

        var blocked = await db.UserBlocks.AnyAsync(x =>
            (x.BlockerId == userId && x.BlockedId == otherUserId) ||
            (x.BlockerId == otherUserId && x.BlockedId == userId), ct);
        if (blocked) throw new InvalidOperationException("Диалог недоступен из-за блокировки.");

        var settings = await db.UserSettings.AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserId == otherUserId, ct);
        if (settings is not null && !settings.AllowMessages)
            throw new InvalidOperationException("Пользователь отключил новые личные сообщения.");

        var key = MessagePolicy.PairKey(userId, otherUserId);
        var conversation = await db.Conversations.Include(x => x.Participants)
            .FirstOrDefaultAsync(x => x.ParticipantKey == key, ct);
        if (conversation is null)
        {
            conversation = new Conversation { ParticipantKey = key };
            db.Conversations.Add(conversation);
            await db.SaveChangesAsync(ct);
            db.ConversationParticipants.Add(new ConversationParticipant
            { ConversationId = conversation.Id, UserId = userId });
            db.ConversationParticipants.Add(new ConversationParticipant
            { ConversationId = conversation.Id, UserId = otherUserId });
            await db.SaveChangesAsync(ct);
        }
        return conversation.Id;
    }

    public async Task<IReadOnlyList<MessageDto>> GetMessagesAsync(
        string userId, int conversationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var participant = await db.ConversationParticipants.AnyAsync(x =>
            x.ConversationId == conversationId && x.UserId == userId, ct);
        if (!participant)
            throw new UnauthorizedAccessException("Вы не участвуете в этом диалоге.");
        var messages = await db.Messages.AsNoTracking()
            .Include(x => x.Sender).ThenInclude(x => x.Profile)
            .Where(x => x.ConversationId == conversationId)
            .OrderBy(x => x.SentAtUtc).ToListAsync(ct);
        return messages.Select(x => new MessageDto(x.Id, x.ConversationId, x.SenderId,
            ProfileName(x.Sender), x.Text, x.IsRead, x.SentAtUtc)).ToList();
    }

    public async Task<MessageDto> SendAsync(
        string userId, int conversationId, string text, CancellationToken ct = default)
    {
        if (!MessagePolicy.IsValidText(text))
            throw new ArgumentException("Сообщение не может быть пустым.");
        text = text.Trim();
        if (text.Length > 4000)
            throw new ArgumentException("Максимальная длина сообщения — 4000 символов.");

        await using var db = await factory.CreateDbContextAsync(ct);
        var sendingAccount = await db.Users.FirstOrDefaultAsync(x => x.Id == userId, ct);
        if (sendingAccount is not null && AccountPolicy.IsBlocked(sendingAccount, DateTimeOffset.UtcNow))
            throw new UnauthorizedAccessException("Аккаунт заблокирован.");
        var conversation = await db.Conversations.Include(x => x.Participants)
            .FirstOrDefaultAsync(x => x.Id == conversationId, ct)
            ?? throw new InvalidOperationException("Диалог не найден.");
        if (!conversation.Participants.Any(x => x.UserId == userId))
            throw new UnauthorizedAccessException("Вы не участвуете в этом диалоге.");
        var otherId = conversation.Participants.First(x => x.UserId != userId).UserId;
        if (await db.UserBlocks.AnyAsync(x =>
            (x.BlockerId == userId && x.BlockedId == otherId) ||
            (x.BlockerId == otherId && x.BlockedId == userId), ct))
            throw new InvalidOperationException("Отправка сообщений заблокирована.");

        var cutoff = DateTime.UtcNow.AddSeconds(-10);
        var recentCount = await db.Messages.CountAsync(x =>
            x.SenderId == userId && x.SentAtUtc >= cutoff, ct);
        if (MessagePolicy.IsRateLimited(recentCount))
            throw new InvalidOperationException("Слишком много сообщений. Повторите попытку чуть позже.");

        var message = new Message
        {
            ConversationId = conversationId,
            SenderId = userId,
            Text = text,
            SentAtUtc = DateTime.UtcNow
        };
        db.Messages.Add(message);
        db.Notifications.Add(new Notification
        {
            UserId = otherId,
            Title = "Новое личное сообщение",
            Body = "Получено новое сообщение.",
            Category = NotificationCategory.Messages,
            LinkUrl = $"/messages?conversation={conversationId}"
        });
        await db.SaveChangesAsync(ct);
        var senderProfile = await db.Users.Include(x => x.Profile).FirstAsync(x => x.Id == userId, ct);
        return new MessageDto(message.Id, conversationId, userId, ProfileName(senderProfile),
            message.Text, false, message.SentAtUtc);
    }

    public async Task MarkReadAsync(
        string userId, int conversationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        if (!await db.ConversationParticipants.AnyAsync(x =>
            x.ConversationId == conversationId && x.UserId == userId, ct))
            throw new UnauthorizedAccessException("Вы не участвуете в этом диалоге.");
        var unread = await db.Messages.Where(x =>
            x.ConversationId == conversationId && x.SenderId != userId && !x.IsRead).ToListAsync(ct);
        foreach (var message in unread)
        {
            message.IsRead = true;
            message.ReadAtUtc = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task ArchiveAsync(
        string userId, int conversationId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var conversation = await db.Conversations.Include(x => x.Participants)
            .FirstOrDefaultAsync(x => x.Id == conversationId, ct)
            ?? throw new InvalidOperationException("Диалог не найден.");
        if (!conversation.Participants.Any(x => x.UserId == userId))
            throw new UnauthorizedAccessException("Вы не участвуете в этом диалоге.");
        var participantIds = conversation.Participants.Select(x => x.UserId).OrderBy(x => x).ToList();
        if (participantIds.Count >= 1 && participantIds[0] == userId)
            conversation.IsArchivedByParticipantOne = true;
        else
            conversation.IsArchivedByParticipantTwo = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task BlockAsync(
        string userId, string blockedId, CancellationToken ct = default)
    {
        if (userId == blockedId) throw new InvalidOperationException("Нельзя заблокировать самого себя.");
        await using var db = await factory.CreateDbContextAsync(ct);
        if (!await db.Users.AnyAsync(x => x.Id == blockedId, ct))
            throw new InvalidOperationException("Пользователь не найден.");
        if (!await db.UserBlocks.AnyAsync(x => x.BlockerId == userId && x.BlockedId == blockedId, ct))
            db.UserBlocks.Add(new UserBlock { BlockerId = userId, BlockedId = blockedId });
        await db.SaveChangesAsync(ct);
    }

    public async Task UnblockAsync(
        string userId, string blockedId, CancellationToken ct = default)
    {
        await using var db = await factory.CreateDbContextAsync(ct);
        var block = await db.UserBlocks.FirstOrDefaultAsync(x =>
            x.BlockerId == userId && x.BlockedId == blockedId, ct);
        if (block is not null) db.UserBlocks.Remove(block);
        await db.SaveChangesAsync(ct);
    }

    private static string PairKey(string a, string b)
    {
        var ordered = new[] { a, b }.OrderBy(x => x).ToArray();
        return $"{ordered[0]}:{ordered[1]}";
    }
    private static string ProfileName(ApplicationUser user)
    {
        var name = string.Join(" ", new[] { user.Profile?.FirstName, user.Profile?.LastName }
            .Where(x => !string.IsNullOrWhiteSpace(x)));
        return name.Length > 0 ? name : "Пользователь";
    }
}
