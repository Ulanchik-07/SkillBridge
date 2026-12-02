using SkillBridge.Models;
using SkillBridge.Services;

namespace SkillBridge.Tests;

public class TeamFinderStatusRulesTests
{
    [Fact]
    public void Project_status_transitions_are_validated()
    {
        Assert.True(ProjectStatusRules.CanChange(ProjectStatus.Recruiting, ProjectStatus.InProgress));
        Assert.True(ProjectStatusRules.CanChange(ProjectStatus.InProgress, ProjectStatus.Completed));
        Assert.True(ProjectStatusRules.CanChange(ProjectStatus.Archived, ProjectStatus.Recruiting));
        Assert.False(ProjectStatusRules.CanChange(ProjectStatus.Completed, ProjectStatus.InProgress));
    }

    [Fact]
    public void Applications_are_allowed_only_for_active_projects()
    {
        Assert.True(ProjectStatusRules.AllowsApplications(ProjectStatus.Recruiting));
        Assert.True(ProjectStatusRules.AllowsApplications(ProjectStatus.InProgress));
        Assert.False(ProjectStatusRules.AllowsApplications(ProjectStatus.Completed));
        Assert.False(ProjectStatusRules.AllowsApplications(ProjectStatus.Archived));
    }

    [Fact]
    public void Application_actions_require_pending_status()
    {
        Assert.True(ProjectApplicationStatusRules.CanAccept(ApplicationStatus.Pending));
        Assert.True(ProjectApplicationStatusRules.CanReject(ApplicationStatus.Pending));
        Assert.True(ProjectApplicationStatusRules.CanWithdraw(ApplicationStatus.Pending));
        Assert.False(ProjectApplicationStatusRules.CanAccept(ApplicationStatus.Accepted));
        Assert.False(ProjectApplicationStatusRules.CanWithdraw(ApplicationStatus.Rejected));
    }
}
