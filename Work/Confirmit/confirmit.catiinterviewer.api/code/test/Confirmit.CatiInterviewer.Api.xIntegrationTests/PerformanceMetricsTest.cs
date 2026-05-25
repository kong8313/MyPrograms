using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using xRetry;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

public class PerformanceMetricsTest: IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    public PerformanceMetricsTest(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
    {
    }
    
    [Fact]
    public async Task ReturnAllMetricsWhenAllSettingsEnabled()
    {
        var context = await new TestData()
        {
            Surveys = new[]
            {
                new Survey()
                {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[]
                    {
                        new Interview {Tag = "S1.I1"}
                    }
                }
            },
            Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Console.Metrics.EnableInterviewerMetrics", true },
                { "Console.Metrics.EnableLoginSessionDuration", true },
                { "Console.Metrics.EnableBreakDuration", true },
                { "Console.Metrics.EnableAverageConnectedCallTime", true },
                { "Console.Metrics.EnableAverageWrapTime", true },
                { "Console.Metrics.EnableCallConnectedTime", true },
                { "Console.Metrics.EnableCallAttempts", true },
                { "Console.Metrics.EnableCallsConnected", true },
                { "Console.Metrics.EnableRefusals", true },
                { "Console.Metrics.EnableAppointmentsMade", true },
                { "Console.Metrics.EnableInterviewsCompleted", true },
                { "Console.Metrics.EnableInterviewsCompletedPerHour", true },
                { "Console.Metrics.EnableCallAttemptsPerHour", true },
                { "Console.Metrics.EnableCallAttemptsPerComplete", true },
                { "Console.Metrics.EnableTotalCompletedInterviews", true },
                { "Console.Metrics.EnableAverageCompletedInterviewsPerHour", true },
                { "Console.Metrics.EnableAverageCallAttemptsPerHour", true },
                { "Console.Metrics.EnableCallAttemptsPerHourAboveAverageComparison", true },
                { "Console.Metrics.EnableInterviewsCompletedPerHourAboveAverageComparison", true },
                { "Console.Metrics.EnableCallAttemptsPerHourBelowAverageComparison", true },
                { "Console.Metrics.EnableInterviewsCompletedPerHourBelowAverageComparison", true },
                { "Console.Metrics.EnableCallAttemptsPerCompleteAboveAverageComparison", true },
                { "Console.Metrics.EnableCallAttemptsPerCompleteBelowAverageComparison", true },
                { "Console.Metrics.EnableTotalInterviewingTime", true }
            }
        }.CreateAsync(Fixture);

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
        {
            var api = scope.GetService<IInterviewerApi>();
            var metricsApi = scope.GetService<IPerformanceMetricsApi>();

            await api.WaitSelectingSurveyStateAsync();

            var metrics = await metricsApi.GetPerformanceMetrics(null);
            Assert.NotNull(metrics);
            Assert.NotNull(metrics.LoginSessionDurationInSeconds);
            Assert.Equal(0, metrics.BreakDurationInSeconds);
            // All other settings are null because of no interviews yet
            Assert.Null(metrics.Refusals);
            Assert.Null(metrics.AppointmentsMade);
            Assert.Null(metrics.CallAttempts);
            Assert.Null(metrics.CallsConnected);
            var currentSurveys = await api.GetSurveysWorkedOnAsync();
            Assert.Empty(currentSurveys);
            await api.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
            await api.WaitInterviewingStateAsync();
            await api.Commands().UpdateTaskChoiceIntentAsync(true);
            await api.Commands().CompleteInterviewAsync();
            await api.WaitSelectingSurveyStateAsync();

            var stopWatch = Stopwatch.StartNew();
            do
            {
                await Task.Delay(500);//need to wait until history record saved to database 
                currentSurveys = await api.GetSurveysWorkedOnAsync();
            } while (currentSurveys.Count == 0 && stopWatch.ElapsedMilliseconds < 5000);

            Assert.Single(currentSurveys);
            Assert.Equal(context.Surveys["S1"].ProjectId, currentSurveys[0].Name);
            metrics = await metricsApi.GetPerformanceMetrics(currentSurveys[0].SurveyId);
            Assert.Equal(0, metrics.AppointmentsMade);
            Assert.Equal(0, metrics.CallConnectedTimeInSeconds);
            ;
            Assert.Equal(0, metrics.AverageWrapTimeInSeconds);
            Assert.Equal(1, metrics.CallAttempts);
            Assert.Equal(0, metrics.Refusals);
            Assert.Equal(0, metrics.CallConnectedTimeInSeconds);
            Assert.Null(metrics.CallsConnected);
            Assert.Equal(1, metrics.CompletedInterviews);
            Assert.Null(metrics.SurveyTarget);
            Assert.Null(metrics.SurveyTargetPercentage);
            // Null because interview duration should be more than an hour
            Assert.Null(metrics.IsCallAttemptsPerCompleteAboveAverage);
            Assert.Null(metrics.IsCallAttemptsPerHourAboveAverage);
            Assert.Null(metrics.IsCompletedInterviewsPerHourAboveAverage);
        }
    }
}