using SkillBridge.Models;

namespace SkillBridge.Services;

public static class ProjectStatusRules
{
    public static bool CanChange(ProjectStatus from, ProjectStatus to)
    {
        return (from, to) switch
        {
            (ProjectStatus.Recruiting, ProjectStatus.InProgress) => true,
            (ProjectStatus.Recruiting, ProjectStatus.Completed) => true,
            (ProjectStatus.Recruiting, ProjectStatus.Archived) => true,
            (ProjectStatus.InProgress, ProjectStatus.Completed) => true,
            (ProjectStatus.InProgress, ProjectStatus.Archived) => true,
            (ProjectStatus.Archived, ProjectStatus.Recruiting) => true,
            _ => false
        };
    }

    public static bool AllowsApplications(ProjectStatus status) =>
        status is ProjectStatus.Recruiting or ProjectStatus.InProgress;
}
