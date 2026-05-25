using System;
using System.Collections.Generic;
using System.Diagnostics;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.ActivityLogging
{
    public class ActivityLogCapture
    {
        private readonly IActivityLogger _activityLogger;
        private readonly int _activityEventTypeId;
        private readonly string _activityEventName;
        private readonly int _companyId;
        private readonly int _interviewerSid;
        private readonly int? _surveyId;
        private readonly string _projectId;
        private readonly string _phoneNumber;
        private readonly int? _interviewId;
        
        private readonly Stopwatch _stopwatch;
        private readonly DateTime _startTime;
        private Dictionary<string, string> _details;

        internal ActivityLogCapture(
            IActivityLogger activityLogger,
            int activityEventTypeId,
            string activityEventName,
            int companyId,
            int interviewerSid,
            int? surveyId = null,
            string projectId = null,
            string phoneNumber = null,
            int? interviewId = null)
        {
            _activityLogger = activityLogger;
            _activityEventTypeId = activityEventTypeId;
            _activityEventName = activityEventName;
            _companyId = companyId;
            _interviewerSid = interviewerSid;
            _surveyId = surveyId;
            _projectId = projectId;
            _phoneNumber = phoneNumber;
            _interviewId = interviewId;
            
            _stopwatch = Stopwatch.StartNew();
            _startTime = DateTime.UtcNow;
        }

        public ActivityLogCapture WithDetails(Dictionary<string, string> details)
        {
            _details = details;
            return this;
        }

        public ActivityLogCapture WithDetail(string key, string value)
        {
            _details ??= new Dictionary<string, string>();
            _details[key] = value;
            return this;
        }

        public void Save()
        {
            _stopwatch.Stop();
            var durationMs = (int)_stopwatch.ElapsedMilliseconds;
            
            _activityLogger.LogActivity(
                _activityEventTypeId,
                _activityEventName,
                _companyId,
                _interviewerSid,
                _startTime,
                _startTime.AddMilliseconds(durationMs),
                durationMs,
                _surveyId,
                _projectId,
                _phoneNumber,
                _interviewId,
                _details);
        }
    }
}
