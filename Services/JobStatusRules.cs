using SkillBridge.Models;

namespace SkillBridge.Services;

public static class JobStatusRules
{
    public static bool AllowsApplication(Job job, DateTime utcNow)
    {
        if (job.Status != JobStatus.Published) return false;
        return !job.ApplicationDeadlineUtc.HasValue || job.ApplicationDeadlineUtc.Value >= utcNow;
    }

    public static bool CanChange(JobStatus current, JobStatus next) =>
        (current, next) switch
        {
            (JobStatus.Draft, JobStatus.Published) => true,
            (JobStatus.Published, JobStatus.Closed) => true,
            (JobStatus.Closed, JobStatus.Published) => true,
            _ => false
        };
}
