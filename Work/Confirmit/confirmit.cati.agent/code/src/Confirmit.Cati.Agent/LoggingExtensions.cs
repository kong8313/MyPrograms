using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using Confirmit.Cati.Agent.Handlers.CompanyAddonsChanged;
using Confirmit.Cati.Agent.Handlers.DeleteCompany;
using Confirmit.Cati.Agent.Handlers.ReviewSessionStatusChanged;

namespace Confirmit.Cati.Agent
{
    internal static class LoggingExtensions
    {
        public static IDisposable BeginCompanyAddonsChangedScope(this ILogger logger, CompanyAddonsChangedMessage message)
        {
            return logger.BeginScope(new Dictionary<string, object>
            {
                { "CompanyId", message.CompanyId }
            });
        }

        public static IDisposable BeginDeleteCompanyScope(this ILogger logger, DeleteCompanyMessage message)
        {
            return logger.BeginScope(new Dictionary<string, object>
            {
                { "CompanyId", message.CompanyId }
            });
        }

        public static IDisposable BeginReviewSessionStatusChangedScope(this ILogger logger, ReviewSessionStatusChangedMessage message)
        {
            return logger.BeginScope(new Dictionary<string, object>
            {
                { "CompanyId", message.CompanyId },
                { "ProjectId", message.ProjectId }
            });
        }
    }
}
