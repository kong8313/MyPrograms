using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;
using Call = Confirmit.NetCore.Cati.TestFramework.Data.Call;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using QuotaData = Confirmit.NetCore.Cati.TestFramework.Data.QuotaData;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class QuotaTests : IntegrationTestBase<QuotasFixture>, IClassFixture<QuotasFixture>
    {
        private static readonly SharedSurvey TestSurveyWithQuotas = new()
        {
            Questions =
            [
                new SingleQuestion { Name = "q21", Precodes = "1,2" },
                new SingleQuestion { Name = "q22", Precodes = "1,2" },
                new SingleQuestion { Name = "q23", Precodes = "1,2" },
                new SingleQuestion { Name = "q24", Precodes = "1,2" },
                new SingleQuestion { Name = "q25", Precodes = "1,2" },
                new SingleQuestion { Name = "q26", Precodes = "1,2" },
                new SingleQuestion { Name = "q131", Precodes = "1,2,3,4,5,6,7,8,9,10,11,12,13" },
                new SingleQuestion { Name = "q121", Precodes = "1,2,3,4,5,6,7,8,9,10,11,12" }
            ],
            Quotas =
            [
                new QuotaData { Name = "quota_q21", Fields = ["q21"], IsOptimistic=true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q21=1", Counter=1, Limit=1 },
                        new CellData { Id = 2, Values="q21=2", Counter=0, Limit=1 }
                    ]
                },
                new QuotaData { Name = "quota_q22", Fields = ["q22"], IsOptimistic=true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q22=1", Counter=1, Limit=1 },
                        new CellData { Id = 2, Values="q22=2", Counter=0, Limit=1 }
                    ]
                },
                new QuotaData { Name = "quota_q23", Fields = ["q23"], IsOptimistic=true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q23=1", Counter=1, Limit=1 },
                        new CellData { Id = 2, Values="q23=2", Counter=0, Limit=1 }
                    ]
                },
                new QuotaData { Name = "quota_q24", Fields = ["q24"], IsOptimistic=true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q24=1", Counter=1, Limit=1 },
                        new CellData { Id = 2, Values="q24=2", Counter=0, Limit=1 }
                    ]
                },
                new QuotaData { Name = "quota_q25", Fields = ["q25"], IsOptimistic=true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q25=1", Counter=1, Limit=1 },
                        new CellData { Id = 2, Values="q25=2", Counter=0, Limit=1 }
                    ]
                },
                new QuotaData { Name = "quota_q26", Fields = ["q26"], IsOptimistic=true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q26=1", Counter=1, Limit=1 },
                        new CellData { Id = 2, Values="q26=2", Counter=0, Limit=1 }
                    ]
                },
                new QuotaData { Name="quota_q131", Fields = ["q131"], IsOptimistic=true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q131=1", Counter=1, Limit=1 },
                        new CellData { Id = 2, Values="q131=2", Counter=1, Limit=1 },
                        new CellData { Id = 3, Values="q131=3", Counter=0, Limit=1 },
                        new CellData { Id = 4, Values="q131=4", Counter=0, Limit=1 },
                        new CellData { Id = 5, Values="q131=5", Counter=0, Limit=1 },
                        new CellData { Id = 6, Values="q131=6", Counter=0, Limit=1 },
                        new CellData { Id = 7, Values="q131=7", Counter=0, Limit=1 },
                        new CellData { Id = 8, Values="q131=8", Counter=0, Limit=1 },
                        new CellData { Id = 9, Values="q131=9", Counter=0, Limit=1 },
                        new CellData { Id = 10, Values="q131=10", Counter=0, Limit=1 },
                        new CellData { Id = 11, Values="q131=11", Counter=0, Limit=1 },
                        new CellData { Id = 12, Values="q131=12", Counter=1, Limit=1 },
                        new CellData { Id = 13, Values="q131=13", Counter=1, Limit=1 }
                    ]
                },
                new QuotaData { Name="quota_q121", Fields = ["q121"], IsOptimistic = true,
                    Cells =
                    [
                        new CellData { Id = 1, Values="q121=1", Counter=0, Limit=1 },
                        new CellData { Id = 2, Values="q121=2", Counter=1, Limit=1 },
                        new CellData { Id = 3, Values="q121=3", Counter=1, Limit=1 },
                        new CellData { Id = 4, Values="q121=4", Counter=0, Limit=1 },
                        new CellData { Id = 5, Values="q121=5", Counter=1, Limit=1 },
                        new CellData { Id = 6, Values="q121=6", Counter=1, Limit=1 },
                        new CellData { Id = 7, Values="q121=7", Counter=0, Limit=1 },
                        new CellData { Id = 8, Values="q121=8", Counter=1, Limit=1 },
                        new CellData { Id = 9, Values="q121=9", Counter=1, Limit=1 },
                        new CellData { Id = 10, Values="q121=10", Counter=0, Limit=1 },
                        new CellData { Id = 11, Values="q121=11", Counter=0, Limit=1 },
                        new CellData { Id = 12, Values="q121=12", Counter=0, Limit=1 }
                    ]
                }
            ]
        };
        
        public QuotaTests(QuotasFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task CloseOptimisticCell_NewFcdBehavior_CellIsClosed()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyWithQuotas)
                    {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", Data = "q22=1", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I2", Data = "q22=2", Call = new Call() },
                            new Interview { Tag = "S1.I3", Data = "q22=", Call = new Call() }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var quota = survey.Data.GetQuota("quota_q22");

            await Fixture.OpenOtherQuotas(context.Company.Id, survey.SurveyId, quota.Id);
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, optimisticallyClosedCellsIds:
                [2]);

            var callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            var callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            var callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            Assert.Equal(CallState.DisabledByFCD, callStateI1);
            Assert.Equal(CallState.DisabledByFCD, callStateI2);
            Assert.Equal(CallState.DisabledByFCD, callStateI3);
        }

        [Fact]
        public async Task CloseOptimisticallyAndThenClosePessimisticallyCell_NewFcdBehavior_CellIsClosed()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyWithQuotas) 
                    { 
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", Data = "q23=1", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I2", Data = "q23=2", Call = new Call() },
                            new Interview { Tag = "S1.I3", Data = "q23=", Call = new Call() }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var quota = survey.Data.GetQuota("quota_q23");

            await Fixture.OpenOtherQuotas(context.Company.Id, survey.SurveyId, quota.Id);
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, optimisticallyClosedCellsIds:
                [2]);
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, pessimisticallyClosedCellsIds:
                [2]);

            var callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            var callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            var callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            Assert.Equal(CallState.DisabledByFCD, callStateI1);
            Assert.Equal(CallState.DisabledByFCD, callStateI2);
            Assert.Equal(CallState.DisabledByFCD, callStateI3);
        }

        [Fact]
        public async Task ClosePessimisticallyCellWithNullOptimisticParameter_NewFcdBehavior_CellIsClosed()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyWithQuotas)
                    {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", Data = "q24=1", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I2", Data = "q24=2", Call = new Call() },
                            new Interview { Tag = "S1.I3", Data = "q24=", Call = new Call() }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);
            
            var survey = context.Surveys["S1"];
            var quota = survey.Data.GetQuota("quota_q24");

            await Fixture.OpenOtherQuotas(context.Company.Id, survey.SurveyId, quota.Id);
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, pessimisticallyClosedCellsIds:
                [2]);

            var callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            var callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            var callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            Assert.Equal(CallState.DisabledByFCD, callStateI1);
            Assert.Equal(CallState.DisabledByFCD, callStateI2);
            Assert.Equal(CallState.DisabledByFCD, callStateI3);            
        }

        [Fact]
        public async Task DoubleCloseOptimisticallyCell_NewFcdBehavior_CellIsClosed()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyWithQuotas)
                    { 
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", Data = "q25=1", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I2", Data = "q25=2", Call = new Call() },
                            new Interview { Tag = "S1.I3", Data = "q25=", Call = new Call() }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var quota = survey.Data.GetQuota("quota_q25");

            await Fixture.OpenOtherQuotas(context.Company.Id, survey.SurveyId, quota.Id);
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, optimisticallyClosedCellsIds:
                [2]);
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, optimisticallyClosedCellsIds:
                [2]);

            var callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            var callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            var callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            Assert.Equal(CallState.DisabledByFCD, callStateI1);
            Assert.Equal(CallState.DisabledByFCD, callStateI2);
            Assert.Equal(CallState.DisabledByFCD, callStateI3);            
        }

        [Fact]
        public async Task CloseOptimisticallyAndThenReopenCell_NewFcdBehavior_CellIsOpened()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyWithQuotas)
                    {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", Data = "q26=1", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I2", Data = "q26=2", Call = new Call() },
                            new Interview { Tag = "S1.I3", Data = "q26=", Call = new Call() }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var quota = survey.Data.GetQuota("quota_q26");

            await Fixture.OpenOtherQuotas(context.Company.Id, survey.SurveyId, quota.Id);
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, optimisticallyClosedCellsIds:
                [2]);

            var callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            var callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            var callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            Assert.Equal(CallState.DisabledByFCD, callStateI1);
            Assert.Equal(CallState.DisabledByFCD, callStateI2);
            Assert.Equal(CallState.DisabledByFCD, callStateI3);

            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id, pessimisticallyOpenedCellsIds:
                [2]);

            callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            Assert.Equal(CallState.DisabledByFCD, callStateI1);
            Assert.Equal(CallState.Scheduled, callStateI2);
            Assert.Equal(CallState.Scheduled, callStateI3);
        }
        
        [Fact]
        public async Task ChangeDifferentCellsStates_NewFcdBehavior_CellAreChangedInSeparatedOperationsCorrectly()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyWithQuotas)
                    { 
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", Data = "q131=1", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I2", Data = "q131=2", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I3", Data = "q131=3", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I4", Data = "q131=4", Call = new Call() },
                            new Interview { Tag = "S1.I5", Data = "q131=5", Call = new Call() },
                            new Interview { Tag = "S1.I6", Data = "q131=6", Call = new Call() },
                            new Interview { Tag = "S1.I7", Data = "q131=7", Call = new Call() },
                            new Interview { Tag = "S1.I8", Data = "q131=8", Call = new Call() },
                            new Interview { Tag = "S1.I9", Data = "q131=9", Call = new Call() },
                            new Interview { Tag = "S1.I10", Data = "q131=10", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I11", Data = "q131=11", Call = new Call() },
                            new Interview { Tag = "S1.I12", Data = "q131=12", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I13", Data = "q131=13", Call = new Call() }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var quota = survey.Data.GetQuota("quota_q131");
            
            await Fixture.WaitAllAsyncOperationsAreExecuted(context.Company.Id);
            await Fixture.UpdateCallStates(context.Company.Id, survey.SurveyId, survey.Data.Interviews);
            await Fixture.OpenOtherQuotas(context.Company.Id, survey.SurveyId, quota.Id);
            
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id,
                pessimisticallyOpenedCellsIds: [1], pessimisticallyClosedCellsIds: [2],
                optimisticallyClosedCellsIds: [3], optimisticallyOpenedCellsIds: [10]);

            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id,
                pessimisticallyOpenedCellsIds: [4], pessimisticallyClosedCellsIds: [5, 8],
                optimisticallyClosedCellsIds: [6], optimisticallyOpenedCellsIds: [11]);
            
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id,
                pessimisticallyOpenedCellsIds: [7], 
                optimisticallyClosedCellsIds: [9], optimisticallyOpenedCellsIds: [12, 13]);
            
            var callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            var callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            var callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            var callStateI4 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I4"].Id);
            var callStateI5 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I5"].Id);
            var callStateI6 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I6"].Id);
            var callStateI7 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I7"].Id);
            var callStateI8 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I8"].Id);
            var callStateI9 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I9"].Id);
            var callStateI10 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I10"].Id);
            var callStateI11 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I11"].Id);
            var callStateI12 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I12"].Id);
            var callStateI13 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I13"].Id);
            Assert.Equal(CallState.Scheduled, callStateI1);
            Assert.Equal(CallState.DisabledByFCD, callStateI2);
            Assert.Equal(CallState.DisabledByFCD, callStateI3);
            Assert.Equal(CallState.Scheduled, callStateI4);
            Assert.Equal(CallState.DisabledByFCD, callStateI5);
            Assert.Equal(CallState.DisabledByFCD, callStateI6);
            Assert.Equal(CallState.Scheduled, callStateI7);
            Assert.Equal(CallState.DisabledByFCD, callStateI8);
            Assert.Equal(CallState.DisabledByFCD, callStateI9);
            Assert.Equal(CallState.DisabledByFCD, callStateI10);
            Assert.Equal(CallState.Scheduled, callStateI11);
            Assert.Equal(CallState.DisabledByFCD, callStateI12);
            Assert.Equal(CallState.Scheduled, callStateI13);
        }

        [Fact]
        public async Task ChangeDifferentCellsStates_NewFcdBehavior_CellAreChangedInSingleOperationCorrectly()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(TestSurveyWithQuotas)
                    { 
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", Data = "q121=1", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I2", Data = "q121=2", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I3", Data = "q121=3", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I4", Data = "q121=4", Call = new Call() },
                            new Interview { Tag = "S1.I5", Data = "q121=5", Call = new Call() },
                            new Interview { Tag = "S1.I6", Data = "q121=6", Call = new Call() },
                            new Interview { Tag = "S1.I7", Data = "q121=7", Call = new Call() },
                            new Interview { Tag = "S1.I8", Data = "q121=8", Call = new Call() },
                            new Interview { Tag = "S1.I9", Data = "q121=9", Call = new Call() },
                            new Interview { Tag = "S1.I10", Data = "q121=10", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I11", Data = "q121=11", Call = new Call { State = CallState.DisabledByFCD } },
                            new Interview { Tag = "S1.I12", Data = "q121=12", Call = new Call { State = CallState.DisabledByFCD } }
                        ]
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var quota = survey.Data.GetQuota("quota_q121");
            
            await Fixture.WaitAllAsyncOperationsAreExecuted(context.Company.Id);
            await Fixture.UpdateCallStates(context.Company.Id, survey.SurveyId, survey.Data.Interviews);
            await Fixture.OpenOtherQuotas(context.Company.Id, survey.SurveyId, quota.Id);
            
            await Fixture.ChangeQuotaCellsStates(context.Company.Id, survey.Data.ProjectId, quota.Id,
                pessimisticallyOpenedCellsIds: [1, 4, 7], pessimisticallyClosedCellsIds: [2, 5, 8],
                optimisticallyClosedCellsIds: [3, 6, 9], optimisticallyOpenedCellsIds: [10, 11, 12]);

            var callStateI1 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I1"].Id);
            var callStateI2 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I2"].Id);
            var callStateI3 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I3"].Id);
            var callStateI4 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I4"].Id);
            var callStateI5 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I5"].Id);
            var callStateI6 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I6"].Id);
            var callStateI7 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I7"].Id);
            var callStateI8 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I8"].Id);
            var callStateI9 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I9"].Id);
            var callStateI10 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I10"].Id);
            var callStateI11 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I11"].Id);
            var callStateI12 = await Fixture.GetCallState(context.Company.Id, survey.SurveyId, context.Interviews["S1.I12"].Id);            
            Assert.Equal(CallState.Scheduled, callStateI1);
            Assert.Equal(CallState.DisabledByFCD, callStateI2);
            Assert.Equal(CallState.DisabledByFCD, callStateI3);
            Assert.Equal(CallState.Scheduled, callStateI4);
            Assert.Equal(CallState.DisabledByFCD, callStateI5);
            Assert.Equal(CallState.DisabledByFCD, callStateI6);
            Assert.Equal(CallState.Scheduled, callStateI7);
            Assert.Equal(CallState.DisabledByFCD, callStateI8);
            Assert.Equal(CallState.DisabledByFCD, callStateI9);
            Assert.Equal(CallState.Scheduled, callStateI10);
            Assert.Equal(CallState.Scheduled, callStateI11);
            Assert.Equal(CallState.Scheduled, callStateI12);
        }
    }
}
