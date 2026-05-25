using System;
using System.Collections.Generic;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IActivityLogger
    {
        void LogActivity(
            int eventTypeId,
            string eventTypeName,
            int companyId,
            int interviewerSid,
            DateTime startTime,
            DateTime finishTime,
            int durationMs,
            int? surveyId,
            string projectId,
            string phoneNumber,
            int? interviewId,
            Dictionary<string, string> details);
    }
}
