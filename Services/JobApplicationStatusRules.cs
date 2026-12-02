using SkillBridge.Models;

namespace SkillBridge.Services;

public static class JobApplicationStatusRules
{
    public static bool IsActive(JobApplicationStatus status) =>
        status is JobApplicationStatus.Pending or JobApplicationStatus.Reviewed or
        JobApplicationStatus.Interview or JobApplicationStatus.Accepted;

    public static bool CanWithdraw(JobApplicationStatus status) =>
        status is JobApplicationStatus.Pending or JobApplicationStatus.Reviewed;

    public static bool CanEmployerSet(JobApplicationStatus current, JobApplicationStatus next) =>
        (current, next) switch
        {
            (JobApplicationStatus.Pending, JobApplicationStatus.Reviewed) => true,
            (JobApplicationStatus.Pending, JobApplicationStatus.Interview) => true,
            (JobApplicationStatus.Pending, JobApplicationStatus.Accepted) => true,
            (JobApplicationStatus.Pending, JobApplicationStatus.Rejected) => true,
            (JobApplicationStatus.Reviewed, JobApplicationStatus.Interview) => true,
            (JobApplicationStatus.Reviewed, JobApplicationStatus.Accepted) => true,
            (JobApplicationStatus.Reviewed, JobApplicationStatus.Rejected) => true,
            (JobApplicationStatus.Interview, JobApplicationStatus.Accepted) => true,
            (JobApplicationStatus.Interview, JobApplicationStatus.Rejected) => true,
            _ => false
        };
}
