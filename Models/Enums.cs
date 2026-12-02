namespace SkillBridge.Models;

public enum SkillLevel { Beginner, Intermediate, Advanced, Expert }
public enum RequestStatus { Pending, Accepted, Rejected, Cancelled, Completed }
public enum ExchangeFormat { Online, Offline }
public enum ProjectStatus { Recruiting, InProgress, Completed, Archived }
public enum ApplicationStatus { Pending, Accepted, Rejected, Withdrawn }
public enum JobStatus { Draft, Published, Closed }
public enum JobType { FullTime, PartTime, Internship, Practice, Remote, Hybrid }
public enum ExperienceLevel { Beginner, Middle, Senior }
public enum JobCategory
{
    IT, WebDevelopment, DataScienceAI, Cybersecurity, Design, Marketing,
    Finance, Accounting, Sales, Education, Engineering, Logistics,
    ProjectManagement, Administration, Other
}
public enum JobWorkFormat { Office, Remote, Hybrid }
public enum JobEmploymentType { FullTime, PartTime, Internship, Practice, ProjectBased, Freelance }
public enum JobExperienceLevel { NoExperience, Intern, Junior, Middle, Senior }
public enum JobApplicationStatus { Pending, Reviewed, Interview, Accepted, Rejected, Withdrawn }
public enum PortfolioStatus { Planning, InProgress, Completed, Archived }
public enum PortfolioVisibility { Private, Authenticated, Public }
public enum RoadmapStepStatus { NotStarted, InProgress, Completed, Skipped }
public enum NotificationCategory { System, SkillSwap, TeamFinder, CareerHub, Messages }
public enum ComplaintTargetType { User, Project, Job, Message, Portfolio }
public enum ComplaintStatus { Pending, InReview, Resolved, Dismissed }
public enum ComplaintReason { Spam, Fraud, Abuse, Misleading, Inappropriate, Other }

