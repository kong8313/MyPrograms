using System;
using System.Collections.Generic;
using System.Xml.Linq;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.ActivityLogging
{
    public class ActivityLogger : IActivityLogger
    {
        private readonly IActivityLogService _activityLogService;

        public ActivityLogger(IActivityLogService activityLogService)
        {
            _activityLogService = activityLogService;
        }

        public void LogActivity(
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
            Dictionary<string, string> details)
        {
            var entry = new ActivityLogEntry
            {
                EventTypeId = eventTypeId,
                EventTypeName = eventTypeName,
                CompanyId = companyId,
                InterviewerSid = interviewerSid,
                StartTime = startTime,
                FinishTime = finishTime,
                Duration = durationMs,
                SurveyId = surveyId,
                ProjectId = projectId,
                PhoneNumber = phoneNumber,
                InterviewId = interviewId,
                Details = BuildDetailsXml(details)
            };

            _activityLogService.LogActivity(entry);
        }

        private static string BuildDetailsXml(Dictionary<string, string> details)
        {
            if (details == null || details.Count == 0)
            {
                return null;
            }

            var root = new XElement("Details");
            foreach (var kvp in details)
            {
                root.Add(new XElement(kvp.Key, kvp.Value));
            }

            return root.ToString();
        }
    }
}
