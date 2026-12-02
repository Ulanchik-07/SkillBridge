using SkillBridge.Data;

namespace SkillBridge.Services;

public static class AccountPolicy
{
    public static bool IsBlocked(ApplicationUser user, DateTimeOffset utcNow) =>
        user.LockoutEnd.HasValue && user.LockoutEnd.Value > utcNow;
}
