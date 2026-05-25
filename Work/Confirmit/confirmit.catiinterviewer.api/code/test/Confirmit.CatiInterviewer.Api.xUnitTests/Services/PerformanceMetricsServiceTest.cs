using System;
using Xunit;
using Moq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.CatiInterviewer.Api.xUnitTests
{
    public class PerformanceMetricsServiceTests
    {
        private readonly Mock<IPersonSessionHistoryQueries> _personSessionHistoryQueriesMock;
        private readonly Mock<ITimezoneService> _timezoneServiceMock;
        private readonly Mock<ITimeBreaksHistoryQueries> _timeBreaksHistoryQueriesMock;
        private readonly Mock<IInterviewHistoryQueries> _interviewHistoryQueriesMock;
        private readonly Mock<IPerformanceMetricsSettingsProvider> _performanceMetricsSettingsProviderMock;
        private readonly Mock<ISurveyQueries> _surveyQueriesMock;
        private readonly Mock<IDialerQueries> _dialerQueriesMock;
        private readonly Mock<IPersonQueries> _personQueriesMock;
        private readonly Mock<ICallCenterQueries> _callCenterQueriesMock;

        public PerformanceMetricsServiceTests()
        {
            _personSessionHistoryQueriesMock = new Mock<IPersonSessionHistoryQueries>();
            _timezoneServiceMock = new Mock<ITimezoneService>();
            _timeBreaksHistoryQueriesMock = new Mock<ITimeBreaksHistoryQueries>();
            _interviewHistoryQueriesMock = new Mock<IInterviewHistoryQueries>();
            _performanceMetricsSettingsProviderMock = new Mock<IPerformanceMetricsSettingsProvider>();
            _surveyQueriesMock = new Mock<ISurveyQueries>();
            _dialerQueriesMock = new Mock<IDialerQueries>();
            _personQueriesMock = new Mock<IPersonQueries>();
            _callCenterQueriesMock = new Mock<ICallCenterQueries>();
        }

        [Fact]
        public async Task GetInterviewerPerformanceMetrics_CheckPossibleMetricsCombinations()
        {
            // Arrange
            var companyId = 1;
            var personId = 1;
            var surveyId = 1;
            var callCenterId = 1;
            var loginSessionDuration = 100;
            var breakDuration = 40;
            var localTimezoneId = 1;
            var totalInterviewDuration = 200;
            var callAttempts = 10;
            var callAttemptsPerComplete = 2.0;
            var refusals = 3;
            var appointmentsMade = 2;
            var averageWrapTime = 3;
            var completedInterviews = 5;
            var averageCallConnectedTime = 3;
            var callConnectedTimeInSeconds = 4;
            var countCalls1h = 20;
            var strikeRate1h = 10;
            var callsConnected = 15;
            var totalCompletedInterviews = 4;
            var timezoneInfo = TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
            var currentDateInLocalTimezone = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timezoneInfo);

            var startOfDayInLocalTimezone = currentDateInLocalTimezone.Date;
            var endOfDayInLocalTimezone = startOfDayInLocalTimezone.AddDays(1).AddTicks(-1);
            var startDayUTC = startOfDayInLocalTimezone.ToUniversalTime();
            var endDayUTC = endOfDayInLocalTimezone.ToUniversalTime();

            SetMetricSettings(companyId, true);

            _timeBreaksHistoryQueriesMock
                .Setup(p => p.GetPersonTotalBreakTime(companyId, personId, startDayUTC, endDayUTC))
                .ReturnsAsync(breakDuration);
            _personSessionHistoryQueriesMock.Setup(p => p.GetLogonTime(companyId, startDayUTC, endDayUTC, personId))
                .ReturnsAsync(loginSessionDuration);
            _interviewHistoryQueriesMock
                .Setup(p => p.GetPersonalMetricsForInterviewer(companyId, personId, surveyId, It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).ReturnsAsync(new PersonalPerformanceMetrics
                {
                    TotalInterviewDurationInSeconds = totalInterviewDuration,
                    CallAttempts = callAttempts,
                    Refusals = refusals,
                    AppointmentsMade = appointmentsMade,
                    CompletedInterviews = completedInterviews,
                    AverageWrapTimeInSeconds = averageWrapTime,
                    AverageCallConnectedTimeInSeconds = averageCallConnectedTime,
                    CallConnectedTimeInSeconds = callConnectedTimeInSeconds,
                    CallsConnected = callsConnected,
                });
            _surveyQueriesMock.Setup(s => s.GetAggregatedSurveyMetrics(companyId, surveyId))
                .ReturnsAsync(new AggregatedSurveyStats() { CountCalls1h = countCalls1h, StrikeRate1h = strikeRate1h });

            _surveyQueriesMock.Setup(p => p.GetAsync(companyId, surveyId))
                .ReturnsAsync(new Survey() { DialingMode = DialingMode.Automatic });
            _surveyQueriesMock.Setup(p => p.GetTotalInterviewsByITS(companyId, surveyId, CallOutcome.Completed))
                .ReturnsAsync(totalCompletedInterviews);

            _personQueriesMock.Setup(p => p.TryGetByIdAsync(companyId, personId))
                .ReturnsAsync(new Person() { CallCenterId = callCenterId });
            _callCenterQueriesMock.Setup(c => c.GetAsync(companyId, callCenterId))
                .ReturnsAsync(new CallCenterInfo() { LocalTimezoneId = 1 });
            _timezoneServiceMock.Setup(p => p.GetTimezoneInfo(companyId, surveyId)).ReturnsAsync(timezoneInfo);
            _timezoneServiceMock.Setup(p => p.ConvertTimeToUtc(companyId, localTimezoneId, startOfDayInLocalTimezone))
                .ReturnsAsync(startDayUTC);
            _timezoneServiceMock.Setup(p => p.ConvertTimeToUtc(companyId, localTimezoneId, endOfDayInLocalTimezone))
                .ReturnsAsync(endDayUTC);

            var service = new PerformanceMetricsService(
                _personSessionHistoryQueriesMock.Object,
                _timezoneServiceMock.Object,
                _timeBreaksHistoryQueriesMock.Object,
                _interviewHistoryQueriesMock.Object,
                _performanceMetricsSettingsProviderMock.Object,
                _surveyQueriesMock.Object,
                _dialerQueriesMock.Object,
                _personQueriesMock.Object,
                _callCenterQueriesMock.Object);

            _performanceMetricsSettingsProviderMock.Setup(p => p.AreMetricsEnabled(companyId)).Returns(false);
            var result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            //When main setting is disabled = no metrics are returned
            CheckMetricsAreNull(result);
            _performanceMetricsSettingsProviderMock.Setup(p => p.AreMetricsEnabled(companyId)).Returns(true);
            // Check metrics are shown because settings are enabled
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            Assert.Equal(loginSessionDuration, result.LoginSessionDurationInSeconds);
            Assert.Equal(breakDuration, result.BreakDurationInSeconds);
            Assert.Equal(loginSessionDuration, result.LoginSessionDurationInSeconds);
            Assert.Equal(breakDuration, result.BreakDurationInSeconds);
            Assert.Equal(totalInterviewDuration, result.TotalInterviewDurationInSeconds);
            Assert.Equal(callAttempts, result.CallAttempts);
            //Because total duration is less than an hour, return total call attempts
            Assert.Equal(callAttempts, result.CallAttemptsPerHour);
            Assert.Equal(callAttemptsPerComplete, result.CallAttemptsPerComplete);
            Assert.Equal(refusals, result.Refusals);
            Assert.Equal(appointmentsMade, result.AppointmentsMade);
            Assert.Equal(completedInterviews, result.CompletedInterviews);
            Assert.Equal(completedInterviews, result.CompletedInterviewsPerHour);
            Assert.Equal(countCalls1h, result.CallAttemptsLastHourInCompany);
            Assert.Equal(strikeRate1h, result.CompletesLastHourInCompany);
            Assert.Equal(totalCompletedInterviews, result.TotalCompletedInterviews);

            // Shown because survey dialing mode is not manual
            Assert.Equal(averageWrapTime, result.AverageWrapTimeInSeconds);
            Assert.Equal(averageCallConnectedTime, result.AverageCallConnectedTimeInSeconds);
            Assert.Equal(callConnectedTimeInSeconds, result.CallConnectedTimeInSeconds);
            // Not shown because survey dialing mode is not Preview
            Assert.Null(result.CallsConnected);
            // Null because survey target is not set
            Assert.Null(result.SurveyTarget);
            Assert.Null(result.SurveyTargetPercentage);
            //Null because total interview duration is less than an hour
            Assert.Null(result.IsCallAttemptsPerCompleteAboveAverage);
            Assert.Null(result.IsCallAttemptsPerHourAboveAverage);
            Assert.Null(result.IsCompletedInterviewsPerHourAboveAverage);

            //Check metrics for preview dialing
            _surveyQueriesMock.Setup(p => p.GetAsync(companyId, surveyId))
                .ReturnsAsync(new Survey() { DialingMode = DialingMode.Preview });
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            // Null because company has no dialers
            Assert.Null(result.CallsConnected);
            _dialerQueriesMock.Setup(d => d.GetAllAsync(companyId)).ReturnsAsync(new DialerInfo[] { new DialerInfo() });
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            Assert.Equal(callsConnected, result.CallsConnected);

            //Check survey target shown when survey has survey target
            var surveyTarget = 20;
            _surveyQueriesMock.Setup(s => s.GetSurveyTarget(companyId, surveyId)).ReturnsAsync(surveyTarget);
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            Assert.Equal(surveyTarget, result.SurveyTarget);
            Assert.Equal(0.2, (float)result.SurveyTargetPercentage, 0.00001);
            
            //Check below average badge is not show when interviewing duration is longer than hour but values doesn't differ much
            totalInterviewDuration = 3600;
            countCalls1h = 100;
            strikeRate1h = 50;
            callAttempts = 97;
            completedInterviews = 49;
            
            _surveyQueriesMock.Setup(s => s.GetAggregatedSurveyMetrics(companyId, surveyId))
                .ReturnsAsync(new AggregatedSurveyStats() { CountCalls1h = countCalls1h, StrikeRate1h = strikeRate1h });
            _interviewHistoryQueriesMock
                .Setup(p => p.GetPersonalMetricsForInterviewer(companyId, personId, surveyId, It.IsAny<DateTime>(),
                    It.IsAny<DateTime>())).ReturnsAsync(new PersonalPerformanceMetrics
                {
                    TotalInterviewDurationInSeconds = totalInterviewDuration,
                    CallAttempts = callAttempts,
                    Refusals = refusals,
                    AppointmentsMade = appointmentsMade,
                    CompletedInterviews = completedInterviews,
                    AverageWrapTimeInSeconds = averageWrapTime,
                    AverageCallConnectedTimeInSeconds = averageCallConnectedTime,
                    CallConnectedTimeInSeconds = callConnectedTimeInSeconds,
                    CallsConnected = callsConnected,
                });
            _surveyQueriesMock.Setup(p => p.GetTotalInterviewsByITS(companyId, surveyId, CallOutcome.Completed))
                .ReturnsAsync(totalCompletedInterviews);
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            Assert.Null(result.IsCallAttemptsPerCompleteAboveAverage);
            Assert.Null(result.IsCallAttemptsPerHourAboveAverage);
            Assert.Null(result.IsCompletedInterviewsPerHourAboveAverage);
            //Company metrics are higher than persons' - all below average is shown
            countCalls1h = 200;
            strikeRate1h = 180;
            _surveyQueriesMock.Setup(s => s.GetAggregatedSurveyMetrics(companyId, surveyId))
                .ReturnsAsync(new AggregatedSurveyStats() { CountCalls1h = countCalls1h, StrikeRate1h = strikeRate1h, AvgDuration1h = 25});
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            Assert.True(result.IsCallAttemptsPerCompleteAboveAverage);
            Assert.False(result.IsCallAttemptsPerHourAboveAverage);
            Assert.False(result.IsCompletedInterviewsPerHourAboveAverage);
            //Company metrics are lower than persons' - all above average is shown
            countCalls1h = 140;
            strikeRate1h = 35;
            _surveyQueriesMock.Setup(s => s.GetAggregatedSurveyMetrics(companyId, surveyId))
                .ReturnsAsync(new AggregatedSurveyStats() { CountCalls1h = countCalls1h, StrikeRate1h = strikeRate1h, AvgDuration1h = 1000});
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            Assert.False(result.IsCallAttemptsPerCompleteAboveAverage);
            Assert.True(result.IsCallAttemptsPerHourAboveAverage);
            Assert.True(result.IsCompletedInterviewsPerHourAboveAverage);
            
            // When all settings disabled = no metrics are returned
            SetMetricSettings(companyId, false);
            result = await service.GetInterviewerPerformanceMetrics(companyId, personId, surveyId);
            CheckMetricsAreNull(result);
        }

        private static void CheckMetricsAreNull(InterviewerPerformanceMetrics result)
        {
            Assert.Null(result.LoginSessionDurationInSeconds);
            Assert.Null(result.BreakDurationInSeconds);
            Assert.Null(result.TotalInterviewDurationInSeconds);
            Assert.Null(result.CallAttempts);
            Assert.Null(result.CallAttemptsPerHour);
            Assert.Null(result.CallAttemptsPerComplete);
            Assert.Null(result.Refusals);
            Assert.Null(result.AppointmentsMade);
            Assert.Null(result.CompletedInterviews);
            Assert.Null(result.CompletedInterviewsPerHour);
            Assert.Null(result.CallAttemptsLastHourInCompany);
            Assert.Null(result.CompletesLastHourInCompany);
            Assert.Null(result.TotalCompletedInterviews);
            Assert.Null(result.AverageWrapTimeInSeconds);
            Assert.Null(result.AverageCallConnectedTimeInSeconds);
            Assert.Null(result.CallConnectedTimeInSeconds);
            Assert.Null(result.CallsConnected);
            Assert.Null(result.SurveyTarget);
            Assert.Null(result.SurveyTargetPercentage);
            Assert.Null(result.IsCallAttemptsPerCompleteAboveAverage);
            Assert.Null(result.IsCallAttemptsPerHourAboveAverage);
            Assert.Null(result.IsCompletedInterviewsPerHourAboveAverage);
        }

        private void SetMetricSettings(int companyId, bool settingValue)
        {
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsLoginSessionDurationEnabled(companyId))
                .Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsBreakDurationEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsTotalInterviewingTimeEnabled(companyId))
                .Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsCallAttemptsEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsCallAttemptsPerHourEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsCallAttemptsPerCompleteEnabled(companyId))
                .Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsRefusalsEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsAppointmentsEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsCompletedInterviewsEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsCompletedInterviewsPerHourEnabled(companyId))
                .Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsAverageWrapTimeEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsAverageCallConnectedTimeEnabled(companyId))
                .Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsCallConnectedTimeEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock
                .Setup(p => p.IsAverageCallAttemptsPerHourInCompanyEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsAverageCompletesPerHourInCompanyEnabled(companyId))
                .Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsCallsConnectedEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock.Setup(p => p.IsTotalCompletedInterviewsEnabled(companyId))
                .Returns(settingValue);
            _performanceMetricsSettingsProviderMock
                .Setup(p => p.IsCallAttemptsPerCompleteAboveAverageComparisonEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock
                .Setup(p => p.IsCallAttemptsPerCompleteBelowAverageComparisonEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock
                .Setup(p => p.IsCallAttemptsPerHourAboveAverageComparisonEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock
                .Setup(p => p.IsCallAttemptsPerHourBelowAverageComparisonEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock
                .Setup(p => p.IsInterviewsCompletedPerHourAboveAverageComparisonEnabled(companyId)).Returns(settingValue);
            _performanceMetricsSettingsProviderMock
                .Setup(p => p.IsInterviewsCompletedPerHourBelowAverageComparisonEnabled(companyId)).Returns(settingValue);
        }
    }
}