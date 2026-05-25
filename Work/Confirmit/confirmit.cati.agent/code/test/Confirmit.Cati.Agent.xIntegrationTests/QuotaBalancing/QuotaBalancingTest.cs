using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.BackgroundTasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.Cati.Agent.xIntegrationTests.Fixtures;
using Confirmit.Cati.Agent.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Microsoft.Extensions.Logging;
using Xunit;
using Xunit.Abstractions;

namespace Confirmit.Cati.Agent.xIntegrationTests.QuotaBalancing;

public class QuotaBalancingTest : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    private readonly QuotaBalancingTools _quotaBalancingTools;
    private readonly QuotaBalancingBackgroundTask _quotaBalancingBackgroundTask;

    private static readonly SharedSurvey QuotaBalancingSharedSurvey1 = new()
    {
        Questions = new[]
        {
            new SingleQuestion { Name = "q21", Precodes = "1,2" },
            new SingleQuestion { Name = "q22", Precodes = "1,2" },
            new SingleQuestion { Name = "q23", Precodes = "1,2" },
            new SingleQuestion { Name = "q31", Precodes = "1,2,3" },
            new SingleQuestion { Name = "q41", Precodes = "1,2,3,4" },
            new SingleQuestion { Name = "q301", Precodes = string.Join(',', Enumerable.Range(1, 30)) },
            new SingleQuestion { Name = "q302", Precodes = string.Join(',', Enumerable.Range(1, 30)) }
        },
        Quotas = new[]
        {
            new QuotaData { Name = "quota_q2", Fields = new[] { "q21" },
                Cells = new[] {
                    new CellData { Id = 1, Values="q21=1", Counter=0, Limit=100 },
                    new CellData { Id = 2, Values="q21=2", Counter=0, Limit=100 }
                }
            },
            new QuotaData { Name = "quota_q2_q2", Fields = new[] { "q22", "q23" },
                Cells = new[] {
                    new CellData { Id = 1, Values="q22=1,q23=1", Counter=0, Limit=100 },
                    new CellData { Id = 2, Values="q22=1,q23=2", Counter=0, Limit=100 },
                    new CellData { Id = 3, Values="q22=2,q23=1", Counter=0, Limit=100 },
                    new CellData { Id = 4, Values="q22=2,q23=2", Counter=0, Limit=100 }
                }
            },
            new QuotaData { Name = "quota_q3", Fields = new[] { "q31" },
                Cells = new[] {
                    new CellData { Id = 1, Values="q31=1", Counter=0, Limit=100 },
                    new CellData { Id = 2, Values="q31=2", Counter=0, Limit=100 },
                    new CellData { Id = 3, Values="q31=3", Counter=0, Limit=100 }
                }
            },
            new QuotaData { Name = "quota_q4", Fields = new[] { "q41" },
                Cells = new[] {
                    new CellData { Id = 1, Values="q41=1", Counter=0, Limit=100 },
                    new CellData { Id = 2, Values="q41=2", Counter=0, Limit=100 },
                    new CellData { Id = 3, Values="q41=3", Counter=0, Limit=100 },
                    new CellData { Id = 4, Values="q41=4", Counter=0, Limit=100 }
                }
            },
            new QuotaData { Name = "quota_q30_q30", Fields = new[] { "q301", "q302" },
                Cells = CreateCells("q301", "q302", 30, 30)
            }
        }
    };

    private static readonly SharedSurvey QuotaBalancingSharedSurvey2 = new()
    {
        Questions = new[]
        {
            new SingleQuestion { Name = "s2q21", Precodes = "1,2" }
        },
        Quotas = new[]
        {
            new QuotaData { Name = "s2_quota_q2", Fields = new[] { "s2q21" },
                Cells = new[] {
                    new CellData { Id = 1, Values="s2q21=1", Counter=0, Limit=100 },
                    new CellData { Id = 2, Values="s2q21=2", Counter=0, Limit=100 }
                }
            }
        }
    };

    private static CellData[] CreateCells(string quotaName1, string quotaName2, int maxQuotaValue1, int maxQuotaValue2, int counter = 0, int limit = 100)
    {
        var cells = new List<CellData>();

        int id = 1;
        for (int i = 1; i <= maxQuotaValue1; i++)
        for (int j = 1; j <= maxQuotaValue2; j++)
        {
            cells.Add(new CellData { Id = id++, Values = $"{quotaName1}={i},{quotaName2}={j}", Counter = counter, Limit = limit});
        }

        return cells.ToArray();
    }


    //private ITestOutputHelper _outputHelper;

    public QuotaBalancingTest(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
    {
        //_outputHelper = outputHelper;
        ISqlConnectionProvider sqlConnectionProvider = new SqlConnectionProvider();
        var surveyQueries = new SurveyQueries(sqlConnectionProvider);
        var aggregatedSurveyQueries = new AggregatedSurveyQueries(sqlConnectionProvider);
        var promotionHistoryQueries = new PromotionHistoryQueries(sqlConnectionProvider);
        var getMaxAndMinFilledCellsQueries = new GetMaxAndMinFilledCellsQueries();
        var surveyQuotaCellQueries = new SurveyQuotaCellQueries(sqlConnectionProvider);
        var quotaBalancingQueries = new QuotaBalancingQueries(sqlConnectionProvider);
        var contextInfoQueries = new ContextInfoQueries(sqlConnectionProvider);
        var stubSystemSettingsCache = new StubSystemSettingsCache();
        var stubUserInfo = new StubUserInfo("QuotaBalancingTest", fixture.DefaultCompanyId);

        var quotaBalancingSettingsProvider = new QuotaBalancingSettingsProvider(stubSystemSettingsCache);
        var activityLogService = new ActivityLogService(stubUserInfo, new Logger<ActivityLogService>(new TestLoggerFactory(outputHelper)));
        
        var quotaBalancingService = new QuotaBalancingService(surveyQueries, aggregatedSurveyQueries, promotionHistoryQueries,
            getMaxAndMinFilledCellsQueries, surveyQuotaCellQueries, quotaBalancingQueries, 
            new Logger<QuotaBalancingService>(new TestLoggerFactory(outputHelper)), quotaBalancingSettingsProvider, 
            contextInfoQueries, sqlConnectionProvider, activityLogService);

        _quotaBalancingTools = new QuotaBalancingTools(stubSystemSettingsCache, sqlConnectionProvider, stubUserInfo, quotaBalancingService);

        _quotaBalancingBackgroundTask = new QuotaBalancingBackgroundTask(
            quotaBalancingService, quotaBalancingQueries, Fixture.ServiceProvider, quotaBalancingSettingsProvider, new StubWaitingService());
    }

    [Fact]
    public async Task QuotaBalancing_2Cells5InterviewsImbalanced1Cell_PromotedCallsCountEqualsThreshold()
    {
        const string quotaName = "quota_q2";
        const int promotionThreshold = 20;
        const int sleepPeriodInMinutes = 2;
        const int promotionPriority = 20;
        const int processedCallsPerMinute = 2;

        var testData = new TestData
        {
            Surveys = new[] { 
                new Survey(QuotaBalancingSharedSurvey1) { 
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q21=1" },
                        new Interview { Tag = "S1.I2", Data = "q21=1" },
                        new Interview { Tag = "S1.I3", Data = "q21=1" },
                        new Interview { Tag = "S1.I4", Data = "q21=1" },
                        new Interview { Tag = "S1.I5", Data = "q21=1" }
                    }
                } 
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q21=1", Counter=3, Limit=10 },
            new CellData { Id = 2, Values="q21=2", Counter=6, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q21" }, promotionThreshold);

        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        Assert.Equal(2, promotedCalls);
        Assert.Equal(2, _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority).Length);
    }

    [Fact]
    public async Task QuotaBalancing_4Cells4InterviewImbalanced3Cell_PromotedCallBelongToPoorCells()
    {
        const string quotaName = "quota_q4";
        const int promotionThreshold = 10;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 10;
        const int processedCallsPerMinute = 4;
        
        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q41=1" },
                        new Interview { Tag = "S1.I2", Data = "q41=2" },
                        new Interview { Tag = "S1.I3", Data = "q41=3" },
                        new Interview { Tag = "S1.I4", Data = "q41=4" }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q41=1", Counter=5, Limit=10 },
            new CellData { Id = 2, Values="q41=2", Counter=4, Limit=10 },
            new CellData { Id = 3, Values="q41=3", Counter=7, Limit=10 },
            new CellData { Id = 4, Values="q41=4", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetMaxViewedCells(3);
        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q41" }, promotionThreshold);

        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        var interviewIds = _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority);
        Assert.Equal(3, promotedCalls);
        Assert.Equal(3, interviewIds.Length);
        Assert.Equal(new[] { context.Interviews["S1.I1"].Id, context.Interviews["S1.I2"].Id, context.Interviews["S1.I3"].Id }, interviewIds);
    }

    [Fact]
    public async Task QuotaBalancing_FilterHasLessFields_CallsArePromotedCorrectly()
    {
        const string quotaName = "quota_q2_q2";
        const int promotionThreshold = 20;
        const int sleepPeriodInMinutes = 2;
        const int promotionPriority = 10;
        const int processedCallsPerMinute = 2;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q22=1,q23=1" },
                        new Interview { Tag = "S1.I2", Data = "q22=1,q23=2" },
                        new Interview { Tag = "S1.I3", Data = "q22=2,q23=1" },
                        new Interview { Tag = "S1.I4", Data = "q22=2,q23=2" }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q22=1,q23=1", Counter=1, Limit=10 },
            new CellData { Id = 2, Values="q22=1,q23=2", Counter=5, Limit=10 },
            new CellData { Id = 3, Values="q22=2,q23=1", Counter=5, Limit=10 },
            new CellData { Id = 4, Values="q22=2,q23=2", Counter=5, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q23" }, promotionThreshold);

        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        var interviewIds = _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority);
        Assert.Equal(2, promotedCalls);
        Assert.Equal(2, interviewIds.Length);
        Assert.Equal(new[] { context.Interviews["S1.I1"].Id, context.Interviews["S1.I3"].Id }, interviewIds);
    }

    [Fact]
    public async Task QuotaBalancing_2Cells2InterviewsImbalanced1CellRunPromotionTwice_Only1CallIsPromoted()
    {
        const string quotaName = "quota_q2";
        const int promotionThreshold = 10;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 10;
        const int processedCallsPerMinute = 1;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q21=1" },
                        new Interview { Tag = "S1.I2", Data = "q21=1" }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q21=1", Counter=4, Limit=10 },
            new CellData { Id = 2, Values="q21=2", Counter=7, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q21" }, promotionThreshold);

        await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        Assert.Equal(1, promotedCalls);
        Assert.Single(_quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority));
    }

    [Fact]
    public async Task QuotaBalancing_ProcessedCallsCountIsGreaterThanCompletedIn2Times_PromotedCallsCountIsGreaterThanThresholdIn2Times()
    {
        const string quotaName = "quota_q2";
        const int promotionThreshold = 10;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 50;
        const int processedCallsPerMinute = 2;
        const int completedCallsPerMinute = 1;
        const int maxViewedCells = 2;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q21=1" },
                        new Interview { Tag = "S1.I2", Data = "q21=1" },
                        new Interview { Tag = "S1.I3", Data = "q21=1" }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q21=1", Counter=8, Limit=10 },
            new CellData { Id = 2, Values="q21=2", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, completedCallsPerMinute, survey.SurveyId);
        _quotaBalancingTools.SetMaxViewedCells(maxViewedCells);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q21" }, promotionThreshold);

        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        Assert.Equal(2, promotedCalls);
        Assert.Equal(2, _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority).Length);
    }

    [Fact]
    public async Task QuotaBalancing_100CellsMaxViewedCells2_Only2RandomCellsAreChosen()
    {
        const string quotaName = "quota_q30_q30";
        const int promotionThreshold = 10;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 10;
        const int processedCallsPerMinute = 5;
        const int maxViewedCells = 2;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q301=1,q302=1" },
                        new Interview { Tag = "S1.I2", Data = "q301=1,q302=2" }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = CreateCells("q301", "q302", 30, 30, 5, 10);
        quota.Cells[0].Counter = 1;
        quota.Cells[1].Counter = 1;
        quota.Cells[2].Counter = 10;

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);
        _quotaBalancingTools.SetMaxViewedCells(maxViewedCells);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q301", "q302" }, promotionThreshold);

        int promotedCalls1 = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        int promotedCalls2 = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        Assert.True(promotedCalls1 < 2 || promotedCalls2 < 2);
    }

    [Fact]
    public async Task QuotaBalancing_CallHasPriorityGreaterThanPromotionPriorityOtherCallHasLaterTime_CallShouldNotBePromoted()
    {
        const string quotaName = "quota_q3";
        const int promotionThreshold = 10;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 10;
        const int processedCallsPerMinute = 1;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q31=2", Call = new Call{ TimeInShift = DateTime.UtcNow.AddMinutes(sleepPeriodInMinutes + 1) } },
                        new Interview { Tag = "S1.I2", Data = "q31=2", Call = new Call{ Priority = promotionPriority + 1 }  }
                    }
            }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q31=1", Counter=5, Limit=10 },
            new CellData { Id = 2, Values="q31=2", Counter=1, Limit=10 },
            new CellData { Id = 3, Values="q31=3", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetMaxViewedCells(3);
        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q31" }, promotionThreshold);

        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        var interviewIds = _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority);
        Assert.Equal(0, promotedCalls);
        Assert.Empty(interviewIds);
    }

    [Fact]
    public async Task QuotaBalancing_CallsHaveDifferentPriorityTimeInShift_CallsArePromotedInCorrectOrder()
    {
        const string quotaName = "quota_q2";
        const int promotionThreshold = 40;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 10;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q21=2", Call = new Call{ TimeInShift = DateTime.UtcNow.AddMinutes(-1), Priority = 2 } },
                        new Interview { Tag = "S1.I2", Data = "q21=2", Call = new Call{ TimeInShift = DateTime.UtcNow, Priority = 3 } },
                        new Interview { Tag = "S1.I3", Data = "q21=2", Call = new Call{ TimeInShift = DateTime.UtcNow } },
                        new Interview { Tag = "S1.I4", Data = "q21=2", Call = new Call{ TimeInShift = DateTime.UtcNow }  }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q21=1", Counter=10, Limit=10 },
            new CellData { Id = 2, Values="q21=2", Counter=1, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var interview1 = context.Interviews["S1.I1"];
        var interview2 = context.Interviews["S1.I2"];
        var interview3 = context.Interviews["S1.I3"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q21" }, promotionThreshold);
        
        _quotaBalancingTools.SetProcessedCallsPerMinute(1, 1, survey.SurveyId);
        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        var interviewIds = _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority);
        Assert.Equal(1, promotedCalls);
        Assert.Single(interviewIds);
        Assert.Equal(interview2.Id, interviewIds[0]);

        _quotaBalancingTools.SetProcessedCallsPerMinute(2, 2, survey.SurveyId);
        promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        interviewIds = _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority);
        Assert.Equal(2, promotedCalls);
        Assert.Equal(2, interviewIds.Length);
        Assert.Equal(new[] { interview1.Id, interview2.Id }, interviewIds);

        _quotaBalancingTools.SetProcessedCallsPerMinute(4, 4, survey.SurveyId);
        promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        interviewIds = _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority);
        Assert.Equal(3, promotedCalls);
        Assert.Equal(3, interviewIds.Length);
        Assert.Equal(new[] { interview1.Id, interview2.Id, interview3.Id }, interviewIds);
    }

    [Fact]
    public async Task QuotaBalancing_5InterviewsInImbalance1Cell_4InterviewArePromoted()
    {
        const string quotaName = "quota_q2";
        const int promotionThreshold = 50;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 20;
        const int processedCallsPerMinute = 5;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q21=1" },
                        new Interview { Tag = "S1.I2", Data = "q21=1" },
                        new Interview { Tag = "S1.I3", Data = "q21=1" },
                        new Interview { Tag = "S1.I4", Data = "q21=1" },
                        new Interview { Tag = "S1.I5", Data = "q21=1" }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q21=1", Counter=1, Limit=10 },
            new CellData { Id = 2, Values="q21=2", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q21" }, promotionThreshold);

        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);

        Assert.Equal(4, promotedCalls);
    }

    [Fact]
    public async Task QuotaBalancing_SeveralSurveys_CallsArePromotedForAllSurveys()
    {
        const string quotaName1 = "quota_q2";
        const string quotaName2 = "s2_quota_q2";
        const int promotionThreshold = 10;
        const int promotionPriority = 10;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q21=2" }
                    }
                },
                new Survey(QuotaBalancingSharedSurvey2) {
                    Tag = "S2",
                    Interviews = new[] {
                        new Interview { Tag = "S2.I1", Data = "s2q21=2" }
                    }
                }
            }
        };

        var quota1 = testData.Surveys[0].GetQuota(quotaName1);
        quota1.Cells = new[]
        {
            new CellData { Id = 1, Values="q21=1", Counter=5, Limit=10 },
            new CellData { Id = 2, Values="q21=2", Counter=1, Limit=10 }
        };

        var quota2 = testData.Surveys[1].GetQuota(quotaName2);
        quota2.Cells = new[]
        {
            new CellData { Id = 1, Values="s2q21=1", Counter=5, Limit=10 },
            new CellData { Id = 2, Values="s2q21=2", Counter=1, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey1 = context.Surveys["S1"];
        var survey2 = context.Surveys["S2"];

        _quotaBalancingTools.SetProcessedCallsPerMinute(1, 1, survey1.SurveyId);
        _quotaBalancingTools.SetProcessedCallsPerMinute(1, 1, survey2.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey1, quota1.Id, promotionPriority, new[] { "q21" }, promotionThreshold);
        _quotaBalancingTools.MarkQuotaAsBalanced(survey2, quota2.Id, promotionPriority, new[] { "s2q21" }, promotionThreshold);

        await _quotaBalancingBackgroundTask.DoDatabaseWork(Fixture.DefaultCompanyId, CancellationToken.None);

        var interviewIdsCount = _quotaBalancingTools.GetInterviewIdByPromotion(survey1.SurveyId, promotionPriority).Length;
        Assert.Equal(1, interviewIdsCount);

        interviewIdsCount = _quotaBalancingTools.GetInterviewIdByPromotion(survey2.SurveyId, promotionPriority).Length;
        Assert.Equal(1, interviewIdsCount);
    }

    [Fact]
    public async Task QuotaBalancing_CompletePromotionCall_RecordIsAppearedInBvHistory()
    {
        const string quotaName = "quota_q2_q2";
        const int promotionThreshold = 9;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 10;
        const int processedCallsPerMinute = 2;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey1) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "q22=2,q23=1" }
                    }
                }
            }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q22=1,q23=1", Counter=4, Limit=10 },
            new CellData { Id = 2, Values="q22=1,q23=2", Counter=5, Limit=10 },
            new CellData { Id = 3, Values="q22=2,q23=1", Counter=4, Limit=10 },
            new CellData { Id = 4, Values="q22=2,q23=2", Counter=5, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "q22", "q23" }, promotionThreshold);

        DateTime startTime = DateTime.UtcNow;
        var promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        Assert.Equal(1, promotedCalls);

        var orderedHistoryRecord = _quotaBalancingTools.GetOrderedPromotionHistory(survey.SurveyId, quotaName, startTime);

        Assert.Equal(1, orderedHistoryRecord.First().CellId);
        Assert.Equal(3, orderedHistoryRecord.Skip(1).First().CellId);

        Assert.Equal(1, orderedHistoryRecord.First().CallsToPromoteCount);
        Assert.Equal(1, orderedHistoryRecord.Skip(1).First().CallsToPromoteCount);

        Assert.Equal(0, orderedHistoryRecord.First().PromotedCallsCount);
        Assert.Equal(1, orderedHistoryRecord.Skip(1).First().PromotedCallsCount);
    }
    
    [Fact]
    public async Task QuotaBalancing_TwoInterviewsIsRepromouted_OldPriorityIsCorrect()
    {
        const string quotaName = "s2_quota_q2";
        const int promotionThreshold = 25;
        const int sleepPeriodInMinutes = 1;
        const int promotionPriority = 20;
        const int processedCallsPerMinute = 5;

        var testData = new TestData
        {
            Surveys = new[] {
                new Survey(QuotaBalancingSharedSurvey2) {
                    Tag = "S1",
                    Interviews = new[] {
                        new Interview { Tag = "S1.I1", Data = "s2q21=1" },
                        new Interview { Tag = "S1.I2", Data = "s2q21=1" },
                        new Interview { Tag = "S1.I3", Data = "s2q21=1" },
                        new Interview { Tag = "S1.I4", Data = "s2q21=1" },
                        new Interview { Tag = "S1.I5", Data = "s2q21=1" }
                    }
                }
            }
        }; 

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="s2q21=1", Counter=2, Limit=10 },
            new CellData { Id = 2, Values="s2q21=2", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];

        _quotaBalancingTools.SetSleepPeriod(sleepPeriodInMinutes);
        _quotaBalancingTools.SetProcessedCallsPerMinute(processedCallsPerMinute, processedCallsPerMinute, survey.SurveyId);

        _quotaBalancingTools.MarkQuotaAsBalanced(survey, quota.Id, promotionPriority, new[] { "s2q21" }, promotionThreshold);

        int promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        Assert.Equal(2, promotedCalls);

        promotedCalls = await _quotaBalancingTools.BalanceQuotaIfNeeded(survey, quota, sleepPeriodInMinutes, promotionPriority, promotionThreshold);
        Assert.Equal(2, promotedCalls);

        var interviewIds = _quotaBalancingTools.GetInterviewIdByPromotion(survey.SurveyId, promotionPriority);

        foreach (int interviewId in interviewIds)
        {
            var oldPriority = _quotaBalancingTools.GetOldPriority(survey.SurveyId, interviewId);
            Assert.Equal(1, oldPriority);
        }
    }
}