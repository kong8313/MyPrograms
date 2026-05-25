using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class LoggingService
    {
        public const string CatiLogFieldsHttpContextKey = "CatiLogFields";
        public ILogger Logger { get; }
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoggingService(ILogger logger, IHttpContextAccessor httpContextAccessor)
        {
            Logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public void AddAccessLogField(string name, object value)
        {
            var context = _httpContextAccessor.HttpContext;

            if (context != null)
            {
                if (context.Items[CatiLogFieldsHttpContextKey] == null)
                {
                    context.Items[CatiLogFieldsHttpContextKey] = new Dictionary<string, object>();
                }

                var fieldsDictionary = (Dictionary<string, object>) context.Items[CatiLogFieldsHttpContextKey];

                fieldsDictionary[name] = value;
            }
        }

        public void AddAccessLogFields(ConsoleState state)
        {
            var fields = GetCommonLoggingFields(state);

            foreach (var (key, value) in fields)
            {
                AddAccessLogField(key, value);
            }
        }

        public static LoggingContext ReadLoggingContext(ConsoleState state)
        {
            var surveyInfo = ConsoleStateReader.GetSurvey(state);
            var interviewInfo = ConsoleStateReader.GetInterview(state);

            return new LoggingContext
            {
                SurveySid = surveyInfo?.Id,
                ProjectId = surveyInfo?.ProjectId,
                PhoneNumber = interviewInfo?.PhoneNumber,
                DialerId = state?.Telephony?.Dialer?.DialerId,
                InterviewId = interviewInfo?.InterviewId,
                InterviewerName = state?.Person?.Name,
                CompanyName = state?.Person?.CompanyName
            };
        }

        public static LoggingContext CombineLoggingContexts(LoggingContext prevContext, LoggingContext nextContext)
        {
            return new LoggingContext
            {
                SurveySid = nextContext?.SurveySid ?? prevContext?.SurveySid,
                ProjectId = nextContext?.ProjectId ?? prevContext?.ProjectId,
                PhoneNumber = nextContext?.PhoneNumber ?? prevContext?.PhoneNumber,
                DialerId = nextContext?.DialerId ?? prevContext?.DialerId,
                InterviewId = nextContext?.InterviewId ?? prevContext?.InterviewId,
                InterviewerName = nextContext?.InterviewerName ?? prevContext?.InterviewerName,
                CompanyName = nextContext?.CompanyName ?? prevContext?.CompanyName
            };
        }
        
        public static Dictionary<string, object> GetCommonLoggingFields(ConsoleState state)
        {
            var fields = new Dictionary<string, object>();
            if (state == null) return fields;

            var surveyInfo = ConsoleStateReader.GetSurvey(state);
            var interviewInfo = ConsoleStateReader.GetInterview(state);
            var personInfo = ConsoleStateReader.GetPerson(state);

            if (surveyInfo != null)
            {
                fields["SurveySid"] = surveyInfo.Id;
                fields["ProjectId"] = surveyInfo.ProjectId;
            }

            if (interviewInfo != null)
            {
                fields["InterviewId"] = interviewInfo.InterviewId;
                fields["RespondentId"] = interviewInfo.InterviewId.ToString();

                if (interviewInfo.PhoneNumber != null)
                {
                    fields["PhoneNumber"] = interviewInfo.PhoneNumber;
                }
            }

            if (personInfo != null)
            {
                fields["InterviewerSid"] = personInfo.Id;
                fields["CompanyId"] = personInfo.CompanyId;

                if (!string.IsNullOrEmpty(personInfo.Name))
                {
                    fields["InterviewerName"] = personInfo.Name;
                }
                
                if (!string.IsNullOrEmpty(personInfo.CompanyName))
                {
                    fields["CompanyName"] = personInfo.CompanyName;
                }
            }
            
            if (state.Telephony?.Dialer != null)
            {
                fields["DialerId"] = state.Telephony?.Dialer?.DialerId;
            }

            return fields;
        }
    }

    public class LoggingContext
    {
        public int? SurveySid { get; set; }
        public string ProjectId { get; set; }
        public string PhoneNumber { get; set; }
        public int? DialerId { get; set; }
        public int? InterviewId { get; set; }
        public string InterviewerName { get; set; }
        public string CompanyName { get; set; }
    }
}