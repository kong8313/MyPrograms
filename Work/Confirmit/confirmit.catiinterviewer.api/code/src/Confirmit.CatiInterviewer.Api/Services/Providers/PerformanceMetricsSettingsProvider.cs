using System;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.Providers
{
    public class PerformanceMetricsSettingsProvider : IPerformanceMetricsSettingsProvider
    {
        private readonly IConfigurationService _configurationService;

        public PerformanceMetricsSettingsProvider(IConfigurationService configurationService)
        {
            _configurationService = configurationService;
        }

        public bool AreMetricsEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableInterviewerMetrics", companyId, "False");
            return Convert.ToBoolean(result);
        }
        
        public bool IsTotalInterviewingTimeEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableTotalInterviewingTime", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsLoginSessionDurationEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableLoginSessionDuration", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsBreakDurationEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableBreakDuration", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsAverageWrapTimeEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableAverageWrapTime", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsAverageCallConnectedTimeEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableAverageConnectedCallTime", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallsConnectedEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallsConnected", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallAttemptsEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallAttempts", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallAttemptsPerHourEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallAttemptsPerHour", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallAttemptsPerCompleteEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallAttemptsPerComplete", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsRefusalsEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableRefusals", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsAppointmentsEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableAppointmentsMade", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCompletedInterviewsEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableInterviewsCompleted", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCompletedInterviewsPerHourEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableInterviewsCompletedPerHour", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsTotalCompletedInterviewsEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableTotalCompletedInterviews", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsAverageCallAttemptsPerHourInCompanyEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableAverageCallAttemptsPerHour", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsAverageCompletesPerHourInCompanyEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableAverageCompletedInterviewsPerHour", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallConnectedTimeEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallConnectedTime", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallAttemptsPerCompleteAboveAverageComparisonEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallAttemptsPerCompleteAboveAverageComparison", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallAttemptsPerCompleteBelowAverageComparisonEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallAttemptsPerCompleteBelowAverageComparison", companyId, "False");
            return Convert.ToBoolean(result);
        }
        
        public bool IsCallAttemptsPerHourAboveAverageComparisonEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallAttemptsPerHourAboveAverageComparison", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsCallAttemptsPerHourBelowAverageComparisonEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableCallAttemptsPerHourBelowAverageComparison", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsInterviewsCompletedPerHourAboveAverageComparisonEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableInterviewsCompletedPerHourAboveAverageComparison", companyId, "False");
            return Convert.ToBoolean(result);
        }
        public bool IsInterviewsCompletedPerHourBelowAverageComparisonEnabled(int companyId)
        {
            var result = _configurationService.GetSetting("Console.Metrics.EnableInterviewsCompletedPerHourBelowAverageComparison", companyId, "False");
            return Convert.ToBoolean(result);
        }
    }
}