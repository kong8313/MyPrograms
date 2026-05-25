using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Extensions
{
    public static class SeverityExtensions
    {
        public static LogLevel ConvertToLogLevel(this Severity severity)
        {
            switch (severity)
            {
                case Severity.Info:
                    return LogLevel.Information;
                case Severity.Error:
                    return LogLevel.Error;
                case Severity.Warning:
                    return LogLevel.Warning;
                default:
                    return LogLevel.Information;
            }
        }
    }
}
