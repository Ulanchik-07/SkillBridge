using SkillBridge.Models;

namespace SkillBridge.Services;

public static class ProjectApplicationStatusRules
{
    public static bool CanAccept(ApplicationStatus status) => status == ApplicationStatus.Pending;
    public static bool CanReject(ApplicationStatus status) => status == ApplicationStatus.Pending;
    public static bool CanWithdraw(ApplicationStatus status) => status == ApplicationStatus.Pending;
}
