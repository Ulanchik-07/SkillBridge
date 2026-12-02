using SkillBridge.Models;
using SkillBridge.Services;

namespace SkillBridge.Tests;

public class CareerHubStatusRulesTests
{
    [Fact]
    public void Job_application_transitions_are_validated()
    {
        Assert.True(JobApplicationStatusRules.CanEmployerSet(JobApplicationStatus.Pending, JobApplicationStatus.Reviewed));
        Assert.True(JobApplicationStatusRules.CanEmployerSet(JobApplicationStatus.Reviewed, JobApplicationStatus.Interview));
        Assert.True(JobApplicationStatusRules.CanEmployerSet(JobApplicationStatus.Interview, JobApplicationStatus.Accepted));
        Assert.False(JobApplicationStatusRules.CanEmployerSet(JobApplicationStatus.Accepted, JobApplicationStatus.Pending));
    }

    [Fact]
    public void Candidate_can_withdraw_only_pending_or_reviewed()
    {
        Assert.True(JobApplicationStatusRules.CanWithdraw(JobApplicationStatus.Pending));
        Assert.True(JobApplicationStatusRules.CanWithdraw(JobApplicationStatus.Reviewed));
        Assert.False(JobApplicationStatusRules.CanWithdraw(JobApplicationStatus.Interview));
        Assert.False(JobApplicationStatusRules.CanWithdraw(JobApplicationStatus.Accepted));
    }

    [Fact]
    public void Job_status_rules_allow_publish_close_and_republish()
    {
        Assert.True(JobStatusRules.CanChange(JobStatus.Draft, JobStatus.Published));
        Assert.True(JobStatusRules.CanChange(JobStatus.Published, JobStatus.Closed));
        Assert.True(JobStatusRules.CanChange(JobStatus.Closed, JobStatus.Published));
        Assert.False(JobStatusRules.CanChange(JobStatus.Draft, JobStatus.Closed));
    }
}
