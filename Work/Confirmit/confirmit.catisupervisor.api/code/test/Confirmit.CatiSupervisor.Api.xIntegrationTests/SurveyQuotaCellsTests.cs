using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Confirmit.SurveyDesign.Model.Quotas;
using Xunit;
using Call = Confirmit.NetCore.Cati.TestFramework.Data.Call;
using CallHistoryQueries = Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries.CallHistoryQueries;
using CellData = Confirmit.NetCore.Cati.TestFramework.Data.CellData;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SurveyQuotaCellsTests : IntegrationTestBase<SurveyQuotaCellsFixture>, IClassFixture<SurveyQuotaCellsFixture>
{
    private readonly CallHistoryQueries _callHistoryQueries;
    private SurveyQuotaCellQueries _surveyQuotaCellQueries;
    public SurveyQuotaCellsTests(ITestOutputHelper outputHelper, SurveyQuotaCellsFixture fixture) : base(outputHelper, fixture)
    {
        _callHistoryQueries = new CallHistoryQueries();
        _surveyQuotaCellQueries = new SurveyQuotaCellQueries();
    }

    private readonly Survey SharedSurvey = new Survey() {
        Tag = "S1",
        Open = true,
        Questions =
        [
            new SingleQuestion() { Name = "q1", Precodes = "1,2", EntityId = "q1" },
            new SingleQuestion() { Name = "q2", Precodes = "1,2", EntityId = "q2" },
            new SingleQuestion() { Name = "q3", Precodes = "1,2", EntityId = "q3" }
        ],
        Quotas =
        [
            new QuotaData() {
                Name = "quota_1", Fields = ["q1", "q2"], IsOptimistic = true,
                Cells =
                [
                    new CellData() { Id = 1, Values = "q1=1,q2=1", Limit = 10, Counter = 4, Priority = QuotaLimitPriority.High},
                    new CellData() { Id = 2, Values = "q1=1,q2=2", Limit = 10, Counter = 3, Priority = QuotaLimitPriority.High, IsDisabled = true },
                    new CellData() { Id = 3, Values = "q1=2,q2=1", Limit = 10, Counter = 2, Priority = QuotaLimitPriority.High },
                    new CellData() { Id = 4, Values = "q1=2,q2=2", Limit = 10, Counter = 1, Priority = QuotaLimitPriority.High }
                ]
            },
            new QuotaData() {
                Name = "quota_2", Fields = ["q1", "q3"], IsOptimistic = false,
                Cells =
                [
                    new CellData() { Id = 1, Values = "q1=1,q3=1", Limit = 10, Counter = 5, Priority = QuotaLimitPriority.High },
                    new CellData() { Id = 2, Values = "q1=1,q3=2", Limit = 10, Counter = 6, Priority = QuotaLimitPriority.High },
                    new CellData() { Id = 3, Values = "q1=2,q3=1", Limit = 10, Counter = 7, Priority = QuotaLimitPriority.High },
                    new CellData() { Id = 4, Values = "q1=2,q3=2", Limit = 10, Counter = 8, Priority = QuotaLimitPriority.High }
                ]
            }
        ],
        Interviews =
        [
            new Interview { Tag = "S1.I1", Data = "q1=1,q2=1", ITS = 16, Call = new Call { State = CallState.Scheduled }  },
            new Interview { Tag = "S1.I2", Data = "q1=1,q2=1", ITS = 16, Call = new Call { State = CallState.InterviewInProgress }  },
            new Interview { Tag = "S1.I3", Data = "q1=1,q2=2", ITS = 13, Call = new Call { State = CallState.ToBeDeleted } },
            new Interview { Tag = "S1.I4", Data = "q1=2,q2=1", ITS = 13, Call = new Call { State = CallState.DisabledByUser } },
            new Interview { Tag = "S1.I5", Data = "q1=2,q3=2", ITS = 16, Call = new Call { State = CallState.Scheduled } }
        ]
    };

    [Fact]
    public async Task GetQuotaCells_UpdateQuotaCells_PropertiesUpdatedCorrectly()
    {
        var context = await new TestData {
            Surveys =
            [
                SharedSurvey
            ]
        }.CreateAsync(Fixture);

        var projectId = context.Surveys["S1"].ProjectId;
        var quota1Name = "quota_1";
        var quota2Name = "quota_2";
        var quota1Id = context.Surveys["S1"].Data.Quotas.Single(x => x.Name == quota1Name).Id;
        var quota2Id = context.Surveys["S1"].Data.Quotas.Single(x => x.Name == quota2Name).Id;
        
        //add one in progress interview
        await _surveyQuotaCellQueries.UpdateQuotaCellsLiveCounterInSurveyDatabase(projectId, quota1Id, 1, 1);
        
        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Delete, context, SurveyObjectPermission.SuperviseCati);
        using (Fixture.CreateScope(user))
        {
            var top = 5;
            var skip = 0;
            string filter = null;
            var orderBy = "Id";
            var res = await Fixture.SurveyQuotaCells.GetQuotas(projectId, false, true, false, top, skip, orderBy, filter);
            Assert.Equal(8, res.Data.TotalCount);
            Assert.Equal(5, res.Data.Items.Count());
            Assert.True(res.IsOptimisticQuotaEnabled);
            Assert.False(res.IsBalancingEnabled);
            
            var resUpdate = await Fixture.QuotasService.UpdateQuotaBalancingParameters(context.Surveys["S1"].ProjectId, new QuotaBalancingConfiguration()
            {
                PromotionPriority = 500,
                PromotionThreshold = 1,
                Quotas =
                [
                    new QuotaBalancingConfiguration.Quota()
                    {
                        QuotaId = quota1Id,
                        QuotaName = quota1Name,
                        IsEnabled = true,
                        QuotaFieldIds = new string[] {"q1"},
                    }
                ],
                 Fields = new [] { new QuotaBalancingConfiguration.Field { FieldId = "q1", FieldName = "q1", IsEnabled = true } }
            });
            Assert.Equal(HttpStatusCode.NoContent, resUpdate.StatusCode);
            
            filter = $"QuotaName eq '{quota1Name}'";
            res = await Fixture.SurveyQuotaCells.GetQuotas(projectId, false, true, false, top, skip, orderBy, filter);
            Assert.Equal(4, res.Data.TotalCount);
            Assert.Equal(4, res.Data.Items.Count());
            Assert.True(res.IsOptimisticQuotaEnabled);
            Assert.True(res.IsBalancingEnabled);

            var cells = res.Data.Items.ToArray();
            var cell1 = cells[0];
            var cell2 = cells[1];
            var cell3 = cells[2];
            var cell4 = cells[3];
            
            Assert.Equal(quota1Id, cell1.QuotaId);
            Assert.Equal(quota1Name, cell1.QuotaName);
            Assert.Equal(1, cell1.CellId);
            Assert.Equal(4, cell1.Counter);
            Assert.Equal(10, cell1.Limit);
            Assert.Equal(40, cell1.CounterPercentage);
            Assert.Equal(6, cell1.Remaining);
            Assert.Equal(10, cell1.OptimisticTotalLimit);
            Assert.Equal(1, cell1.InProgress);
            Assert.Equal("q1=1; q2=1", cell1.Criteria);
            Assert.Equal(1, cell1.EnabledCalls);
            Assert.Null(cell1.CriteriaWithLabels);            
            Assert.Equal(1, cell1.ScheduledCalls);
            Assert.True(cell1.IsFCD);
            Assert.Equal(QuotaLimitPriority.High, cell1.BalancingPriority);
            Assert.False(cell1.IsDisabled);
            Assert.Null(cell1.DailyAchievedCount);

            Assert.Equal(quota1Id, cell2.QuotaId);
            Assert.Equal(quota1Name, cell2.QuotaName);
            Assert.Equal(2, cell2.CellId);
            Assert.Equal(3, cell2.Counter);
            Assert.Equal(10, cell2.Limit);
            Assert.Equal(30, cell2.CounterPercentage);
            Assert.Equal(7, cell2.Remaining);
            Assert.Equal(10, cell2.OptimisticTotalLimit);
            Assert.Equal(0, cell2.InProgress);
            Assert.Equal("q1=1; q2=2", cell2.Criteria);
            Assert.Null(cell2.CriteriaWithLabels);
            Assert.Equal(0, cell2.EnabledCalls);
            Assert.Equal(0, cell2.ScheduledCalls);
            Assert.True(cell2.IsFCD);
            Assert.Equal(QuotaLimitPriority.High, cell1.BalancingPriority);
            Assert.True(cell2.IsDisabled);
            Assert.Null(cell2.DailyAchievedCount);

            Assert.Equal(quota1Id, cell3.QuotaId);
            Assert.Equal(quota1Name, cell3.QuotaName);
            Assert.Equal(3, cell3.CellId);
            Assert.Equal(2, cell3.Counter);
            Assert.Equal(10, cell3.Limit);
            Assert.Equal(20, cell3.CounterPercentage);
            Assert.Equal(8, cell3.Remaining);
            Assert.Equal(10, cell3.OptimisticTotalLimit);
            Assert.Equal(0, cell3.InProgress);
            Assert.Equal("q1=2; q2=1", cell3.Criteria);
            Assert.Null(cell3.CriteriaWithLabels);
            Assert.Equal(0, cell3.EnabledCalls);
            Assert.Equal(1, cell3.ScheduledCalls);
            Assert.True(cell3.IsFCD);
            Assert.Equal(QuotaLimitPriority.High, cell1.BalancingPriority);
            Assert.False(cell3.IsDisabled);
            Assert.Null(cell3.DailyAchievedCount);

            Assert.Equal(quota1Id, cell4.QuotaId);
            Assert.Equal(quota1Name, cell4.QuotaName);
            Assert.Equal(4, cell4.CellId);
            Assert.Equal(1, cell4.Counter);
            Assert.Equal(10, cell4.Limit);
            Assert.Equal(10, cell4.CounterPercentage);
            Assert.Equal(9, cell4.Remaining);
            Assert.Equal(10, cell4.OptimisticTotalLimit);
            Assert.Equal(0, cell4.InProgress);
            Assert.Equal("q1=2; q2=2", cell4.Criteria);
            Assert.Null(cell4.CriteriaWithLabels);
            Assert.Equal(0, cell4.EnabledCalls);
            Assert.Equal(0, cell4.ScheduledCalls);
            Assert.True(cell4.IsFCD);
            Assert.Equal(QuotaLimitPriority.High, cell4.BalancingPriority);
            Assert.False(cell4.IsDisabled);
            Assert.Null(cell4.DailyAchievedCount);

            top = 1;
            skip = 3;
            filter = $"QuotaName eq '{quota2Name}'";
            res = await Fixture.SurveyQuotaCells.GetQuotas(projectId, true, false, true, top, skip, orderBy, filter);
            Assert.Equal(4, res.Data.TotalCount);
            Assert.Single(res.Data.Items);

            cells = res.Data.Items.ToArray();
            cell4 = cells[0];

            Assert.Equal(quota2Id, cell4.QuotaId);
            Assert.Equal(quota2Name, cell4.QuotaName);
            Assert.Equal(4, cell4.CellId);
            Assert.Equal(8, cell4.Counter);
            Assert.Equal(10, cell4.Limit);
            Assert.Equal(80, cell4.CounterPercentage);
            Assert.Equal(2, cell4.Remaining);
            Assert.Null(cell4.OptimisticTotalLimit);
            Assert.Null(cell4.InProgress);
            Assert.Equal("q1=2; q3=2", cell4.Criteria);
            Assert.Equal("q1=2; q3=2", string.Join("; ", cell4.CriteriaWithLabels));
            Assert.Null(cell4.EnabledCalls);
            Assert.Null(cell4.ScheduledCalls);
            Assert.True(cell4.IsFCD);
            Assert.Null(cell4.BalancingPriority);
            //No BvHistoryRecords
            Assert.Equal(0, cell4.DailyAchievedCount);

            var updateLimitsReponse = await Fixture.SurveyQuotaCells.UpdateQuotaLimits(projectId, [
                new PatchQuotaCellLimit() {
                    QuotaId = quota1Id,
                    CellId = 1,
                    Limit = 21
                },
                new PatchQuotaCellLimit() {
                    QuotaId = quota1Id,
                    CellId = 2,
                    Limit = 22
                },new PatchQuotaCellLimit() {
                    QuotaId = quota1Id,
                    CellId = 3,
                    Limit = 23
                }
            ]);
            Assert.Equal(HttpStatusCode.NoContent ,updateLimitsReponse.StatusCode);

            var updateIsDisabledState = await Fixture.SurveyQuotaCells.UpdateIsDisabledState(projectId, new PatchQuotaCellDisabledState[] {
                new PatchQuotaCellDisabledState() {
                    QuotaId = quota1Id,
                    CellId = 1,
                    IsDisabled = false
                },
                new PatchQuotaCellDisabledState() {
                    QuotaId = quota1Id,
                    CellId = 2,
                    IsDisabled = false
                },
                new PatchQuotaCellDisabledState() {
                    QuotaId = quota1Id,
                    CellId = 3,
                    IsDisabled = true
                },
                new PatchQuotaCellDisabledState() {
                    QuotaId = quota1Id,
                    CellId = 4,
                    IsDisabled = true
                },
            });
            Assert.Equal(HttpStatusCode.NoContent, updateLimitsReponse.StatusCode);
            await _callHistoryQueries.Add(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I4"].Id, 0, DateTime.UtcNow, 10, "1234567890", CallOutcome.Completed, 1, 1, 4, 5, 6, 1);

            top = 4;
            skip = 0;
            filter = $"QuotaName eq '{quota1Name}'";
            res = await Fixture.SurveyQuotaCells.GetQuotas(projectId, true, false, true, top, skip, orderBy, filter);
            Assert.Equal(4, res.Data.TotalCount);
            Assert.Equal(4, res.Data.Items.Count());

            cells = res.Data.Items.ToArray();
            cell1 = cells[0];
            cell2 = cells[1];
            cell3 = cells[2];
            cell4 = cells[3];
            
            Assert.Equal(quota1Id, cell1.QuotaId);
            Assert.Equal(quota1Name, cell1.QuotaName);
            Assert.Equal(1, cell1.CellId);
            Assert.Equal(4, cell1.Counter);
            Assert.Equal(21, cell1.Limit);
            Assert.Equal(19, cell1.CounterPercentage);
            Assert.Equal(17, cell1.Remaining);
            Assert.Equal(21, cell1.OptimisticTotalLimit);
            Assert.Equal(1, cell1.InProgress);
            Assert.Equal("q1=1; q2=1", cell1.Criteria);
            Assert.Equal("q1=1; q2=1", string.Join("; ", cell1.CriteriaWithLabels));
            Assert.Null(cell1.EnabledCalls);
            Assert.Null(cell1.ScheduledCalls);
            Assert.True(cell1.IsFCD);
            Assert.False(cell1.IsDisabled);
            Assert.Equal(0, cell1.DailyAchievedCount);

            Assert.Equal(quota1Id, cell2.QuotaId);
            Assert.Equal(quota1Name, cell2.QuotaName);
            Assert.Equal(2, cell2.CellId);
            Assert.Equal(3, cell2.Counter);
            Assert.Equal(22, cell2.Limit);
            Assert.Equal(14, cell2.CounterPercentage);
            Assert.Equal(19, cell2.Remaining);
            Assert.Equal(22, cell2.OptimisticTotalLimit);
            Assert.Equal(0, cell2.InProgress);
            Assert.Equal("q1=1; q2=2", cell2.Criteria);
            Assert.Equal("q1=1; q2=2", string.Join("; ", cell2.CriteriaWithLabels));
            Assert.Null(cell2.EnabledCalls);
            Assert.Null(cell2.ScheduledCalls);
            Assert.False(cell2.IsDisabled);
            Assert.Equal(0, cell2.DailyAchievedCount);

            Assert.Equal(quota1Id, cell3.QuotaId);
            Assert.Equal(quota1Name, cell3.QuotaName);
            Assert.Equal(3, cell3.CellId);
            Assert.Equal(2, cell3.Counter);
            Assert.Equal(23, cell3.Limit);
            Assert.Equal(9, cell3.CounterPercentage);
            Assert.Equal(21, cell3.Remaining);
            Assert.Equal(23, cell3.OptimisticTotalLimit);
            Assert.Equal(0, cell3.InProgress);
            Assert.Equal("q1=2; q2=1", cell3.Criteria);
            Assert.Equal("q1=2; q2=1", string.Join("; ", cell3.CriteriaWithLabels));
            Assert.Null(cell3.EnabledCalls);
            Assert.Null(cell3.ScheduledCalls);
            Assert.True(cell3.IsDisabled);
            Assert.Equal(1, cell3.DailyAchievedCount);

            Assert.Equal(quota1Id, cell4.QuotaId);
            Assert.Equal(quota1Name, cell4.QuotaName);
            Assert.Equal(4, cell4.CellId);
            Assert.Equal(1, cell4.Counter);
            Assert.Equal(10, cell4.Limit);
            Assert.Equal(10, cell4.CounterPercentage);
            Assert.Equal(9, cell4.Remaining);
            Assert.Equal(10, cell4.OptimisticTotalLimit);
            Assert.Equal(0, cell4.InProgress);
            Assert.Equal("q1=2; q2=2", cell4.Criteria);
            Assert.Equal("q1=2; q2=2", string.Join("; ", cell4.CriteriaWithLabels));
            Assert.Null(cell4.EnabledCalls);
            Assert.Null(cell4.ScheduledCalls);
            Assert.True(cell4.IsDisabled);
            Assert.Equal(0, cell4.DailyAchievedCount);
        }
    }
    
    [Fact]
    public async Task GetQuotaCells_UpdateQuotaCells_BalancingPriorityUpdatedCorrectly()
    {
        var context = await new TestData {
            Surveys =
            [
                SharedSurvey
            ]
        }.CreateAsync(Fixture);

        var projectId = context.Surveys["S1"].ProjectId;
        var quota1Name = "quota_1";
        var quota1Id = context.Surveys["S1"].Data.Quotas.Single(x => x.Name == quota1Name).Id;
        
        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Delete, context, SurveyObjectPermission.SuperviseCati);
        using (Fixture.CreateScope(user))
        {
            var top = 5;
            var skip = 0;
            var filter = $"QuotaName eq '{quota1Name}'";
            var orderBy = "Id";
            
            var resUpdate = await Fixture.QuotasService.UpdateQuotaBalancingParameters(context.Surveys["S1"].ProjectId, new QuotaBalancingConfiguration()
            {
                PromotionPriority = 500,
                PromotionThreshold = 1,
                Quotas =
                [
                    new QuotaBalancingConfiguration.Quota()
                    {
                        QuotaId = quota1Id,
                        QuotaName = quota1Name,
                        IsEnabled = true,
                        QuotaFieldIds = ["1"],
                    }
                ],
                Fields = [new QuotaBalancingConfiguration.Field { FieldId = "1", FieldName = "q1", IsEnabled = true }]
            });
            
            var res = await Fixture.SurveyQuotaCells.GetQuotas(projectId, false, true, false, top, skip, orderBy, filter);
            Assert.Equal(4, res.Data.TotalCount);
            Assert.Equal(4, res.Data.Items.Count());
            Assert.True(res.IsOptimisticQuotaEnabled);
            Assert.True(res.IsBalancingEnabled);
            
            var cells = res.Data.Items.ToArray();
            var cell1 = cells[0];
            var cell2 = cells[1];
            var cell3 = cells[2];
            var cell4 = cells[3];
            
            Assert.Equal(quota1Id, cell1.QuotaId);
            Assert.Equal(quota1Name, cell1.QuotaName);
            Assert.Equal(QuotaLimitPriority.High, cell1.BalancingPriority);
            
            Assert.Equal(quota1Id, cell2.QuotaId);
            Assert.Equal(quota1Name, cell2.QuotaName);
            Assert.Equal(QuotaLimitPriority.High, cell2.BalancingPriority);
            
            Assert.Equal(quota1Id, cell3.QuotaId);
            Assert.Equal(quota1Name, cell3.QuotaName);
            Assert.Equal(QuotaLimitPriority.High, cell3.BalancingPriority);
            
            Assert.Equal(quota1Id, cell4.QuotaId);
            Assert.Equal(quota1Name, cell4.QuotaName);
            Assert.Equal(QuotaLimitPriority.High, cell4.BalancingPriority);

            resUpdate = await Fixture.SurveyQuotaCells.UpdateQuotaBalancingPriority(context.Surveys["S1"].ProjectId,
            [
                new()
                    {
                        QuotaId = quota1Id,
                        CellId = 1,
                        BalancingPriority = QuotaLimitPriority.Disabled
                    },
                    new()
                    {
                        QuotaId = quota1Id,
                        CellId = 2,
                        BalancingPriority = QuotaLimitPriority.Low
                    },
                    new()
                    {
                        QuotaId = quota1Id,
                        CellId = 3,
                        BalancingPriority = QuotaLimitPriority.Medium
                    }
            ]);
            Assert.Equal(HttpStatusCode.NoContent, resUpdate.StatusCode);
            resUpdate = await Fixture.SurveyQuotaCells.UpdateQuotaBalancingPriority(context.Surveys["S1"].ProjectId,
            [
                new()
                    {
                        QuotaId = quota1Id,
                        CellId = 4,
                        BalancingPriority = QuotaLimitPriority.Disabled
                    }
            ]);
            Assert.Equal(HttpStatusCode.NoContent, resUpdate.StatusCode);
            
            res = await Fixture.SurveyQuotaCells.GetQuotas(projectId, false, true, false, top, skip, orderBy, filter);
            Assert.Equal(4, res.Data.TotalCount);
            Assert.Equal(4, res.Data.Items.Count());
            Assert.True(res.IsOptimisticQuotaEnabled);
            Assert.True(res.IsBalancingEnabled);

            cells = res.Data.Items.ToArray();
            cell1 = cells[0];
            cell2 = cells[1];
            cell3 = cells[2];
            cell4 = cells[3];
            
            Assert.Equal(quota1Id, cell1.QuotaId);
            Assert.Equal(quota1Name, cell1.QuotaName);
            Assert.Equal(QuotaLimitPriority.Disabled, cell1.BalancingPriority);
            
            Assert.Equal(quota1Id, cell2.QuotaId);
            Assert.Equal(quota1Name, cell2.QuotaName);
            Assert.Equal(QuotaLimitPriority.Low, cell2.BalancingPriority);
            
            Assert.Equal(quota1Id, cell3.QuotaId);
            Assert.Equal(quota1Name, cell3.QuotaName);
            Assert.Equal(QuotaLimitPriority.Medium, cell3.BalancingPriority);
            
            Assert.Equal(quota1Id, cell4.QuotaId);
            Assert.Equal(quota1Name, cell4.QuotaName);
            Assert.Equal(QuotaLimitPriority.Disabled, cell4.BalancingPriority);
        }
    }
}