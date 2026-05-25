using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.CatiInterviewer.Api.Services;

public class PerformanceMetricsService : IPerformanceMetricsService
{
    private readonly IPersonSessionHistoryQueries _personSessionHistoryQueries;
    private readonly ITimeBreaksHistoryQueries _timeBreaksHistoryQueries;
    private readonly IInterviewHistoryQueries _interviewHistoryQueries;
    private readonly IPerformanceMetricsSettingsProvider _performanceMetricsSettingsProvider;
    private readonly ISurveyQueries _surveyQueries;
    private readonly ITimezoneService _timezoneService;
    private readonly IDialerQueries _dialerQueries;
    private readonly IPersonQueries _personQueries;
    private readonly ICallCenterQueries _callCenterQueries;

    public PerformanceMetricsService(
        IPersonSessionHistoryQueries personSessionHistoryQueries,
        ITimezoneService timezoneService,
        ITimeBreaksHistoryQueries timeBreaksHistoryQueries, 
        IInterviewHistoryQueries interviewHistoryQueries, 
        IPerformanceMetricsSettingsProvider performanceMetricsSettingsProvider, 
        ISurveyQueries surveyQueries,
        IDialerQueries dialerQueries, 
        IPersonQueries personQueries, 
        ICallCenterQueries callCenterQueries)
    {
        _personSessionHistoryQueries = personSessionHistoryQueries;
        _timezoneService = timezoneService;
        _timeBreaksHistoryQueries = timeBreaksHistoryQueries;
        _interviewHistoryQueries = interviewHistoryQueries;
        _performanceMetricsSettingsProvider = performanceMetricsSettingsProvider;
        _surveyQueries = surveyQueries;
        _dialerQueries = dialerQueries;
        _personQueries = personQueries;
        _callCenterQueries = callCenterQueries;
    }

    public async Task<InterviewerPerformanceMetrics> GetInterviewerPerformanceMetrics(int companyId, int persondId, int? surveyId)
    {
        var result = new InterviewerPerformanceMetrics();

        if (!_performanceMetricsSettingsProvider.AreMetricsEnabled(companyId))
        {
            return result;
        }
        
        var (startTime, endTime) = await GetTimeFrameInCallCenterTimezone(companyId, persondId);
        
        result.LoginSessionDurationInSeconds = _performanceMetricsSettingsProvider.IsLoginSessionDurationEnabled(companyId) ? await _personSessionHistoryQueries.GetLogonTime(companyId, startTime, endTime, persondId) : null;
        result.BreakDurationInSeconds = _performanceMetricsSettingsProvider.IsBreakDurationEnabled(companyId) ? await _timeBreaksHistoryQueries.GetPersonTotalBreakTime(companyId, persondId, startTime, endTime) : null;
                
        if (surveyId == null) return result;
        var survey = await _surveyQueries.GetAsync(companyId, (int)surveyId);
        if (survey == null) return result;

        var metrics = await _interviewHistoryQueries.GetPersonalMetricsForInterviewer(companyId, persondId, (int)surveyId, startTime, endTime);
        
        result.TotalInterviewDurationInSeconds = _performanceMetricsSettingsProvider.IsTotalInterviewingTimeEnabled(companyId) ? metrics.TotalInterviewDurationInSeconds : null;
        result.CallAttempts = _performanceMetricsSettingsProvider.IsCallAttemptsEnabled(companyId)
            ? metrics.CallAttempts
            : null;
        result.CallAttemptsPerHour = _performanceMetricsSettingsProvider.IsCallAttemptsPerHourEnabled(companyId) ? CalculateValuePerHour(metrics.CallAttempts, metrics.TotalInterviewDurationInSeconds)
            : null;
        result.CallAttemptsPerComplete =
            _performanceMetricsSettingsProvider.IsCallAttemptsPerCompleteEnabled(companyId)
                ? CalculateValuePerValue(metrics.CallAttempts, metrics.CompletedInterviews)
                : null;
        result.Refusals = _performanceMetricsSettingsProvider.IsRefusalsEnabled(companyId) ? metrics.Refusals : null;
        result.AppointmentsMade = _performanceMetricsSettingsProvider.IsAppointmentsEnabled(companyId) ? metrics.AppointmentsMade : null;
        result.CompletedInterviews = _performanceMetricsSettingsProvider.IsCompletedInterviewsEnabled(companyId)
            ? metrics.CompletedInterviews
            : null;
        result.CompletedInterviewsPerHour = _performanceMetricsSettingsProvider.IsCompletedInterviewsPerHourEnabled(companyId) ? CalculateValuePerHour(metrics.CompletedInterviews, metrics.TotalInterviewDurationInSeconds) : null;
        result.TotalCompletedInterviews = _performanceMetricsSettingsProvider.IsTotalCompletedInterviewsEnabled(companyId) ? await _surveyQueries.GetTotalInterviewsByITS(companyId, (int)surveyId, CallOutcome.Completed) : null;

        var averageCompanyMetrics = await _surveyQueries.GetAggregatedSurveyMetrics(companyId, (int)surveyId);
        result.CallAttemptsLastHourInCompany =
            _performanceMetricsSettingsProvider.IsAverageCallAttemptsPerHourInCompanyEnabled(companyId) ? averageCompanyMetrics.CountCalls1h : null;
        result.CompletesLastHourInCompany =
            _performanceMetricsSettingsProvider.IsAverageCompletesPerHourInCompanyEnabled(companyId) ? averageCompanyMetrics.StrikeRate1h : null;
        
        if (survey.DialingMode != DialingMode.Manual)
        {
            result.AverageWrapTimeInSeconds = _performanceMetricsSettingsProvider.IsAverageWrapTimeEnabled(
                companyId) ? metrics.AverageWrapTimeInSeconds : null;
            result.AverageCallConnectedTimeInSeconds = _performanceMetricsSettingsProvider.IsAverageCallConnectedTimeEnabled(companyId) ? metrics.AverageCallConnectedTimeInSeconds : null;
            result.CallConnectedTimeInSeconds =
                _performanceMetricsSettingsProvider.IsCallConnectedTimeEnabled(companyId)
                    ? metrics.CallConnectedTimeInSeconds
                    : null;
        }
        
        if (survey.DialingMode == DialingMode.Preview)
        {
            var hasDialers = (await _dialerQueries.GetAllAsync(companyId)).Length > 0;
            result.CallsConnected = hasDialers && _performanceMetricsSettingsProvider.IsCallsConnectedEnabled(companyId) ? metrics.CallsConnected : null;
        }
        
        if (result.TotalCompletedInterviews != null)
        {
            result.SurveyTarget = await _surveyQueries.GetSurveyTarget(companyId, (int)surveyId);
            result.SurveyTargetPercentage = result.SurveyTarget != null && result.SurveyTarget != 0 ? (float)result.TotalCompletedInterviews / result.SurveyTarget : null;
        }
        
        var companyInterviewDurationLastHour = averageCompanyMetrics.AvgDuration1h * averageCompanyMetrics.CountCalls1h; //Total interview duration is more than an hour
        // If total interviewing duration is less than an hour, no need to calculate above/below badge statistics
        if (metrics.TotalInterviewDurationInSeconds < 3600 || companyInterviewDurationLastHour < 3600) return result;

        var averageCompletesPerHourInCompany = averageCompanyMetrics.AvgDuration1h * averageCompanyMetrics.CountCalls1h != 0 ? (double)averageCompanyMetrics.StrikeRate1h /
            ((double)averageCompanyMetrics.AvgDuration1h * averageCompanyMetrics.CountCalls1h / 3600) : 0;
        if (result.CompletedInterviewsPerHour != null && averageCompletesPerHourInCompany != 0 && Math.Abs((double)result.CompletedInterviewsPerHour - averageCompletesPerHourInCompany) > averageCompletesPerHourInCompany * 0.05)
        {
            result.AverageCompletesPerHourInCompany = averageCompletesPerHourInCompany;
            if (result.CompletedInterviewsPerHour >= averageCompletesPerHourInCompany)
            {
                result.IsCompletedInterviewsPerHourAboveAverage = _performanceMetricsSettingsProvider.IsInterviewsCompletedPerHourAboveAverageComparisonEnabled(companyId) ? true : null;
            }
            else
            {
                result.IsCompletedInterviewsPerHourAboveAverage = _performanceMetricsSettingsProvider.IsInterviewsCompletedPerHourBelowAverageComparisonEnabled(companyId) ? false : null;
            }
        }
        var averageCallAttemptsPerHourInCompany = averageCompanyMetrics.AvgDuration1h != 0 ? (double)1 / ((double)averageCompanyMetrics.AvgDuration1h / 3600) : 0;
        if (result.CallAttemptsPerHour != null && averageCallAttemptsPerHourInCompany != 0 && Math.Abs((double)result.CallAttemptsPerHour - averageCallAttemptsPerHourInCompany) > averageCallAttemptsPerHourInCompany * 0.05)
        {
            result.AverageCallAttemptsPerHourInCompany = averageCallAttemptsPerHourInCompany;
            if (result.CallAttemptsPerHour >= averageCallAttemptsPerHourInCompany)
            {
                result.IsCallAttemptsPerHourAboveAverage = _performanceMetricsSettingsProvider.IsCallAttemptsPerHourAboveAverageComparisonEnabled(companyId) ? true : null;
            }
            else
            {
                result.IsCallAttemptsPerHourAboveAverage = _performanceMetricsSettingsProvider.IsCallAttemptsPerHourBelowAverageComparisonEnabled(companyId) ? false : null;
            }
        }

        var averageCallAttemptsPerCompleteInCompany = averageCompanyMetrics.StrikeRate1h != 0 ?
            (double)averageCompanyMetrics.CountCalls1h / averageCompanyMetrics.StrikeRate1h : 0;
        if (result.CallAttemptsPerComplete != null && result.CallAttemptsPerComplete !=0 && averageCallAttemptsPerCompleteInCompany != 0 && Math.Abs((double)result.CallAttemptsPerComplete - averageCallAttemptsPerCompleteInCompany) > averageCallAttemptsPerCompleteInCompany * 0.05)
        {
            result.AverageCallAttemptsPerCompleteInCompany = averageCallAttemptsPerCompleteInCompany;
            if (result.CallAttemptsPerComplete >= averageCallAttemptsPerCompleteInCompany)
            {
                result.IsCallAttemptsPerCompleteAboveAverage = _performanceMetricsSettingsProvider.IsCallAttemptsPerCompleteAboveAverageComparisonEnabled(companyId) ? true : null;
            }
            else
            {
                result.IsCallAttemptsPerCompleteAboveAverage = _performanceMetricsSettingsProvider.IsCallAttemptsPerCompleteBelowAverageComparisonEnabled(companyId) ? false : null;
            }
        }
        
        return result;
    }

    public async Task<List<SurveyDescription>> GetSurveysWorkedOn(int companyId, int persondId)
    {
        var (startTime, endTime) = await GetTimeFrameInCallCenterTimezone(companyId, persondId);
        var result = await _interviewHistoryQueries.GetWorkedOnSurveys(companyId, persondId, startTime, endTime);
        return result;
    }
    
    private async Task<(DateTime start, DateTime finish)> GetTimeFrameInCallCenterTimezone(int companyId, int personId)
    {
        DateTime currentUtc = DateTime.UtcNow;

        var interviewerCallCenterId = (await _personQueries.TryGetByIdAsync(companyId, personId)).CallCenterId;
        var localCallCenterTimezoneId =
            (await _callCenterQueries.GetAsync(companyId, interviewerCallCenterId)).LocalTimezoneId;
        var timezoneInfo = await _timezoneService.GetTimezoneInfo(companyId, localCallCenterTimezoneId);
        
        var currentDateInLocalTimezone = TimeZoneInfo.ConvertTimeFromUtc(currentUtc, timezoneInfo);

        var startOfDayInLocalTimezone = currentDateInLocalTimezone.Date;
        var endOfDayInLocalTimezone = startOfDayInLocalTimezone.AddDays(1).AddTicks(-1);

        var startOfDayUtc = await _timezoneService.ConvertTimeToUtc(companyId, localCallCenterTimezoneId, startOfDayInLocalTimezone);
        var endOfDayUtc = await _timezoneService.ConvertTimeToUtc(companyId, localCallCenterTimezoneId, endOfDayInLocalTimezone);

        return (startOfDayUtc, endOfDayUtc);
    }

    private double CalculateValuePerHour(int? totalValue, int? totalTimeInSeconds)
    {
        if (totalValue == null || totalTimeInSeconds == 0) return 0;
        return totalTimeInSeconds > 3600 ? (float)totalValue / ((float)totalTimeInSeconds / 3600) : (float)totalValue;
    }

    private double? CalculateValuePerValue(int? valueMain, int? valueComparison)
    {
        if (valueMain == null || valueComparison == null || valueComparison == 0) return 0;
        return (float)valueMain / valueComparison;
    }
}