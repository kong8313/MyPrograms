using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Logging;
using Microsoft.AspNetCore.Http;

namespace Confirmit.CatiInterviewer.Api.Logging
{
    public class CatiLogFieldsProvider : ICustomLogFieldsProvider
    {
        public Dictionary<string, object> GetFields(HttpContext httpContext)
        {
            var dictionary = new Dictionary<string, object>();

            var companyIdClaim = httpContext.User.Claims.SingleOrDefault(x => x.Type == AuthService.CompanyIdClaimType);
            var personIdClaim = httpContext.User.Claims.SingleOrDefault(x => x.Type == AuthService.PersonIdClaimType);

            if (companyIdClaim != null)
            {
                dictionary.Add("CompanyId", int.Parse(companyIdClaim.Value));
            }

            if (personIdClaim != null)
            {
                dictionary.Add("InterviewerSid", int.Parse(personIdClaim.Value));
            }

            if (httpContext.Items[LoggingService.CatiLogFieldsHttpContextKey] is Dictionary<string, object> additionalFields)
            {
                foreach ((var key, object value) in additionalFields)
                {
                    dictionary[key] = value;
                }
            }

            return dictionary;
        }
    }
}