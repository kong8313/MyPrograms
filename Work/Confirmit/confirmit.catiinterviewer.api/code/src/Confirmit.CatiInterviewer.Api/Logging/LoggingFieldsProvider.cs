using System.Collections.Generic;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.Common;

namespace Confirmit.CatiInterviewer.Api.Logging
{
    public static class LoggingFieldsProvider
    {

        public static Dictionary<string, object> GetAuthLoggingFields(Company company, string personName)
        {
            var fields = new Dictionary<string, object>();
            fields["CompanyId"] = company.Id;
            fields["CompanyName"] = company.Name;
            fields["InterviewerName"] = personName;
            return fields;
        }

        public static Dictionary<string, object> GetAuthLoggingFields(Company company, Person person)
        {
            var fields = new Dictionary<string, object>();
            fields["CompanyId"] = company.Id;
            fields["CompanyName"] = company.Name;
            fields["InterviewerSid"] = person.Id;
            fields["InterviewerName"] = person.Name;
            return fields;
        }

        public static Dictionary<string, object> GetNotificationsLoggingFields(int companyId, int? personId = null)
        {
            var fields = new Dictionary<string, object>();

            fields["CompanyId"] = companyId;

            if (personId != null)
            {
                fields["InterviewerSid"] = personId;
            }
            return fields;
        }
        
        public static Dictionary<string, object> GetRabbitMqPublishingLoggingFields(string correlationId, long durationMs, int? companyId, int? personId = null)
        {
            var fields = new Dictionary<string, object>();
            
            fields["CorrelationId"] = correlationId;
            fields["Duration"] = durationMs;
            if (companyId != null)
            {
                fields["CompanyId"] = companyId;
            }
            if (personId != null)
            {
                fields["InterviewerSid"] = personId;
            }
            return fields;
        }

        public static Dictionary<string, object> GetDilerNotificationsLoggingFields(int companyId, int personId, int dialerId, long campaignId, long? callId = null)
        {
            var fields = GetNotificationsLoggingFields(companyId, personId);
            fields["DialerId"] = dialerId;
            fields["ProjectId"] = "p" + campaignId;
            if (callId != null)
            {
                fields["CallId"] = callId;
            }
            return fields;
        }

        public static Dictionary<string, object> GetDilerTransferStateLoggingFields(int companyId, int personId, int dialerId, string transferId)
        {
            var fields = GetNotificationsLoggingFields(companyId, personId);
            fields["DialerId"] = dialerId;
            fields["TransferId"] = transferId;
            return fields;
        }
    }
}
