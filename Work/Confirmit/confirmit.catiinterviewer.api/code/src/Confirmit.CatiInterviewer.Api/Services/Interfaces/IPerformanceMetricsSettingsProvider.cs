namespace Confirmit.CatiInterviewer.Api.Services.Interfaces;

public interface IPerformanceMetricsSettingsProvider
{
    bool AreMetricsEnabled(int companyId);
    bool IsLoginSessionDurationEnabled(int companyId);
    bool IsBreakDurationEnabled(int companyId);
    bool IsTotalInterviewingTimeEnabled(int companyId);
    bool IsAverageWrapTimeEnabled(int companyId);
    bool IsAverageCallConnectedTimeEnabled(int companyId);
    bool IsCallsConnectedEnabled(int companyId);
    bool IsCallAttemptsEnabled(int companyId);
    bool IsCallAttemptsPerHourEnabled(int companyId);
    bool IsCallAttemptsPerCompleteEnabled(int companyId);
    bool IsRefusalsEnabled(int companyId);
    bool IsAppointmentsEnabled(int companyId);
    bool IsCompletedInterviewsEnabled(int companyId);
    bool IsCompletedInterviewsPerHourEnabled(int companyId);
    bool IsTotalCompletedInterviewsEnabled(int companyId);
    bool IsAverageCallAttemptsPerHourInCompanyEnabled(int companyId);
    bool IsAverageCompletesPerHourInCompanyEnabled(int companyId);
    bool IsCallConnectedTimeEnabled(int companyId);
    bool IsCallAttemptsPerCompleteAboveAverageComparisonEnabled(int companyId);
    bool IsCallAttemptsPerCompleteBelowAverageComparisonEnabled(int companyId);
    bool IsCallAttemptsPerHourAboveAverageComparisonEnabled(int companyId);
    bool IsCallAttemptsPerHourBelowAverageComparisonEnabled(int companyId);
    bool IsInterviewsCompletedPerHourAboveAverageComparisonEnabled(int companyId);
    bool IsInterviewsCompletedPerHourBelowAverageComparisonEnabled(int companyId);

}