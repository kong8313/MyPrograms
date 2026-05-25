using System;
using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.ActivityLogging
{
    public class ActivityLoggerHelper
    {
        private readonly IActivityLogger _activityLogger;

        public ActivityLoggerHelper(IActivityLogger activityLogger)
        {
            _activityLogger = activityLogger;
        }

        public ActivityLogCapture StartCapture(
            int activityEventTypeId,
            string activityEventName,
            int companyId,
            int interviewerSid,
            int? surveyId = null,
            string projectId = null,
            string phoneNumber = null,
            int? interviewId = null)
        {
            return new ActivityLogCapture(
                _activityLogger,
                activityEventTypeId,
                activityEventName,
                companyId,
                interviewerSid,
                surveyId,
                projectId,
                phoneNumber,
                interviewId);
        }

        public void LogActivityNow(
            int activityEventTypeId,
            string activityEventName,
            int companyId,
            int interviewerSid,
            Dictionary<string, string> details,
            int? surveyId = null,
            string projectId = null,
            string phoneNumber = null,
            int? interviewId = null)
        {
            var now = DateTime.UtcNow;
            _activityLogger.LogActivity(
                activityEventTypeId,
                activityEventName,
                companyId,
                interviewerSid,
                now,
                now,
                0,
                surveyId,
                projectId,
                phoneNumber,
                interviewId,
                details);
        }
    }
}
