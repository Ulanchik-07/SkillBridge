namespace SkillBridge.Services;

public static class MessagePolicy
{
    public static bool IsValidText(string? text) =>
        !string.IsNullOrWhiteSpace(text) && text.Trim().Length <= 4000;

    public static bool IsRateLimited(int messagesInLastTenSeconds, int limit = 5) =>
        messagesInLastTenSeconds >= limit;

    public static bool CanAccessConversation(IReadOnlyCollection<string> participantIds, string userId) =>
        participantIds.Contains(userId);

    public static bool IsBlocked(IReadOnlyCollection<(string BlockerId, string BlockedId)> blocks,
        string userId, string otherUserId) =>
        blocks.Any(x =>
            (x.BlockerId == userId && x.BlockedId == otherUserId) ||
            (x.BlockerId == otherUserId && x.BlockedId == userId));

    public static string PairKey(string a, string b)
    {
        var ids = new[] { a, b }.OrderBy(x => x, StringComparer.Ordinal).ToArray();
        return $"{ids[0]}:{ids[1]}";
    }
}
