CREATE UNIQUE INDEX IF NOT EXISTS UX_SkillExchangeRequests_Active
ON SkillExchangeRequests(SenderId, ReceiverId, OfferedSkillId, RequestedSkillId)
WHERE Status IN (0, 1);

CREATE UNIQUE INDEX IF NOT EXISTS UX_ProjectApplications_Active
ON ProjectApplications(ProjectId, ApplicantId)
WHERE Status = 0;

CREATE UNIQUE INDEX IF NOT EXISTS UX_JobApplications_Active
ON JobApplications(JobId, ApplicantId)
WHERE Status IN (0, 1, 2, 3);
