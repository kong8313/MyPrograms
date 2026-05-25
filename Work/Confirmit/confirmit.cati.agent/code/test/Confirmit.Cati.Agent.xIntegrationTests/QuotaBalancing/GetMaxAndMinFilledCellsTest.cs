using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Models;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.SurveyDesign.Model.Quotas;
using Xunit;
using Xunit.Abstractions;

namespace Confirmit.Cati.Agent.xIntegrationTests.QuotaBalancing;

public class GetMaxAndMinFilledCellsTest : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    private readonly GetMaxAndMinFilledCellsQueries _getMaxAndMinFilledCellsQueries;

    private static readonly SharedSurvey QuotaBalancingSharedSurvey = new()
    {
        Questions = new[] 
        { 
            new SingleQuestion { Name = "q1", Precodes = "1,2,3,4" },
            new SingleQuestion { Name = "q2", Precodes = "1,2" },
            new SingleQuestion { Name = "q3", Precodes = "1,2,3" },
            new SingleQuestion { Name = "q4", Precodes = "1,2" }
        },
        Quotas = new[] 
        {
            new QuotaData { Name = "quota1", Fields = new[] { "q1" },
                Cells = new[] {
                    new CellData { Id = 1, Values="q1=1", Counter=0, Limit=0, Priority = QuotaLimitPriority.Disabled },
                    new CellData { Id = 2, Values="q1=2", Counter=0, Limit=0, Priority = QuotaLimitPriority.Disabled },
                    new CellData { Id = 3, Values="q1=3", Counter=0, Limit=0, Priority = QuotaLimitPriority.Disabled },
                    new CellData { Id = 4, Values="q1=4", Counter=0, Limit=0, Priority = QuotaLimitPriority.Disabled }
                }
            },
            new QuotaData { Name="quota2", Fields = new[] {"q2"},
                Cells = new[] {
                    new CellData { Id = 1, Values="q2=1", Counter=0, Limit=0 },
                    new CellData { Id = 2, Values="q2=2", Counter=0, Limit=0 }
                }
            },
            new QuotaData { Name="quota3", Fields = new[] {"q3"},
                Cells = new[] {
                    new CellData { Id = 1, Values="q3=1", Counter=0, Limit=0 },
                    new CellData { Id = 2, Values="q3=2", Counter=0, Limit=0 },
                    new CellData { Id = 3, Values="q3=3", Counter=0, Limit=0 }
                }
            },
            new QuotaData { Name="quota4", Fields = new[] {"q2", "q4"},
                Cells = new[] {
                    new CellData { Id = 1, Values="q2=1,q4=1", Counter=0, Limit=0 },
                    new CellData { Id = 2, Values="q2=1,q4=2", Counter=0, Limit=0 },
                    new CellData { Id = 3, Values="q2=2,q4=1", Counter=0, Limit=0 },
                    new CellData { Id = 3, Values="q2=2,q4=2", Counter=0, Limit=0 }
                }
            }
        }
    };
   
    public GetMaxAndMinFilledCellsTest(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
    {
        _sqlConnectionProvider = new SqlConnectionProvider();
        _getMaxAndMinFilledCellsQueries = new GetMaxAndMinFilledCellsQueries();
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_HighPriorityCellIsImbalanced_HighPriorityCellsIsSelectedToPromote()
    {
        var quotaName = "quota1";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q1=1", Counter=50, Limit=100, Priority=QuotaLimitPriority.Disabled },
            new CellData { Id = 2, Values="q1=2", Counter=0, Limit=100, Priority=QuotaLimitPriority.Low },
            new CellData { Id = 3, Values="q1=3", Counter=0, Limit=100, Priority=QuotaLimitPriority.Medium },
            new CellData { Id = 4, Values="q1=4", Counter=0, Limit=100, Priority=QuotaLimitPriority.High }
        };

        var context = await testData.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 1, 1.0f, 10);
        Assert.Equal(ConnectionState.Open, surveyConnectionInfo.Connection.State);
        
        var expectedCells = new List<PromotedCellEntity>
        { 
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 4, Priority = 3, CallsCountNeededToPromote = 15 }
        };

        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }


    [Fact]
    public async Task GetMaxAndMinFilledCells_MediumPriorityCellIsImbalanced_MediumPriorityCellsIsSelectedToPromote()
    {
        var quotaName = "quota1";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q1=1", Counter=50, Limit=100, Priority=QuotaLimitPriority.Disabled },
            new CellData { Id = 2, Values="q1=2", Counter=0, Limit=100, Priority=QuotaLimitPriority.Low },
            new CellData { Id = 3, Values="q1=3", Counter=0, Limit=100, Priority=QuotaLimitPriority.Medium },
            new CellData { Id = 4, Values="q1=4", Counter=0, Limit=100, Priority=QuotaLimitPriority.Low }
        };
        
        var context = await testData.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 1, 1.0f, 10);

        var expectedCells = new List<PromotedCellEntity>
        {
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 3, Priority = 2, CallsCountNeededToPromote = 10 }
        };

        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_LowPriorityCellIsImbalanced_LowPriorityCellsIsSelectedToPromote()
    {
        var quotaName = "quota1";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q1=1", Counter=50, Limit=100, Priority=QuotaLimitPriority.Disabled},
            new CellData { Id = 2, Values="q1=2", Counter=0, Limit=100, Priority=QuotaLimitPriority.Low},
            new CellData { Id = 3, Values="q1=3", Counter=91, Limit=100, Priority=QuotaLimitPriority.Medium},
            new CellData { Id = 4, Values="q1=4", Counter=75, Limit=100, Priority=QuotaLimitPriority.Low}
        };

        var context = await testData.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 1, 1.0f, 10);

        var expectedCells = new List<PromotedCellEntity>
        {
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 2, Priority = 1, CallsCountNeededToPromote = 6.6 } 
        };
        
        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_LowAndMediumPriorityCellIsImbalancedAndLowIsMuchMoreImbalanced_ButMediumPriorityCellsIsSelectedToPromote()
    {
        var quotaName = "quota1";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q1=1", Counter=50, Limit=100, Priority=QuotaLimitPriority.Disabled},
            new CellData { Id = 2, Values="q1=2", Counter=0, Limit=100, Priority=QuotaLimitPriority.Low},
            new CellData { Id = 3, Values="q1=3", Counter=50, Limit=100, Priority=QuotaLimitPriority.Medium},
            new CellData { Id = 4, Values="q1=4", Counter=75, Limit=100, Priority=QuotaLimitPriority.Low}
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 1, 1.0f, 10);

        var expectedCells = new List<PromotedCellEntity>
        {
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 3, Priority = 2, CallsCountNeededToPromote = 10 }
        };

        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_LowCellHasMaxCounter_ProportionToPromoteAreCorrect()
    {
        var quotaName = "quota1";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values = "q1=1", Counter = 10, Limit = 100, Priority = QuotaLimitPriority.Disabled },
            new CellData { Id = 2, Values = "q1=2", Counter = 20, Limit = 100, Priority = QuotaLimitPriority.Low },
            new CellData { Id = 3, Values = "q1=3", Counter = 0, Limit = 100, Priority = QuotaLimitPriority.Medium },
            new CellData { Id = 4, Values = "q1=4", Counter = 0, Limit = 100, Priority = QuotaLimitPriority.High }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 5, 1.0f, 10);

        var expectedCells = new List<PromotedCellEntity>
        {
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 4, Priority = 3, CallsCountNeededToPromote = 15 },
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 3, Priority = 2, CallsCountNeededToPromote = 10 }
        };

        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_DisabledCellHasMaxCounter_ProportionToPromoteAreCorrect()
    {
        var quotaName = "quota1";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q1=1", Counter=20, Limit=100, Priority=QuotaLimitPriority.Disabled },
            new CellData { Id = 2, Values="q1=2", Counter=10, Limit=100, Priority=QuotaLimitPriority.Low },
            new CellData { Id = 3, Values="q1=3", Counter=15, Limit=100, Priority=QuotaLimitPriority.Medium },
            new CellData { Id = 4, Values="q1=4", Counter=22, Limit=100, Priority=QuotaLimitPriority.High }
        };

        var context = await testData.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 5, 1.0f, 10);

        var expectedCells = new List<PromotedCellEntity>
        {
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 4, Priority = 3, CallsCountNeededToPromote = 15 },
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 3, Priority = 2, CallsCountNeededToPromote = 10 },
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 2, Priority = 1, CallsCountNeededToPromote = 6.6 }
        };
       
        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_DisabledCellAreBalanced_NothingToPromote()
    {
        var quotaName = "quota1";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q1=1", Counter=10, Limit=100, Priority=QuotaLimitPriority.Disabled },
            new CellData { Id = 2, Values="q1=2", Counter=10, Limit=100, Priority=QuotaLimitPriority.Low },
            new CellData { Id = 3, Values="q1=3", Counter=15, Limit=100, Priority=QuotaLimitPriority.Medium },
            new CellData { Id = 4, Values="q1=4", Counter=22, Limit=100, Priority=QuotaLimitPriority.High }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 5, 1.0f, 10);

        Assert.False(cells.Any());
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_FilledCellAndWith0Limit_NoCellsReturned()
    {
        var quotaName = "quota2";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q2=1", Counter=10, Limit=0 },
            new CellData { Id = 2, Values="q2=2", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 10, 1.0f, 1);

        Assert.False(cells.Any());
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_FilledCellAndCellWithCounterGreaterThanLimit_NoCellsReturned()
    {
        var quotaName = "quota2";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q2=1", Counter=10, Limit=5 },
            new CellData { Id = 2, Values="q2=2", Counter=20, Limit=20 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 5, 1.0f, 1);

        Assert.False(cells.Any());
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_2FilledCells_NoCallsReturned()
    {
        var quotaName = "quota2";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q2=1", Counter=9, Limit=10 },
            new CellData { Id = 2, Values="q2=2", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);
        
        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 5, 1.0f, 11);

        Assert.False(cells.Any());
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_OccupancyDifferenceGreaterThanThreshold_CellIsReturned()
    {
        var quotaName = "quota2";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q2=1", Counter=5, Limit=10 },
            new CellData { Id = 2, Values="q2=2", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);
        

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 5, 1.0f, 10);

        var expectedCells = new List<PromotedCellEntity>
        {
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 1, Priority = 2, CallsCountNeededToPromote = 1 }
        };

        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_SeveralCells_ReturnedMinCell()
    {
        var quotaName = "quota3";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q3=1", Counter=5, Limit=10 },
            new CellData { Id = 2, Values="q3=2", Counter=6, Limit=10 },
            new CellData { Id = 3, Values="q3=3", Counter=10, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 2, 1.0f, 10);

        var expectedCells = new List<PromotedCellEntity>
        {
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 1, Priority = 2, CallsCountNeededToPromote = 1 },
            new() { QuotaId = quota.Id, QuotaName = quotaName, CellId = 2, Priority = 2, CallsCountNeededToPromote = 1 }
        };

        Assert.True(AreCellsTheSame(expectedCells, cells.ToList(), out var message), message);
    }

    [Fact]
    public async Task GetMaxAndMinFilledCells_SeveralCells_Returned2RandomCells()
    {
        var quotaName = "quota4";
        var testData = new TestData
        {
            Surveys = new[] { new Survey(QuotaBalancingSharedSurvey) { Tag = "S1" } }
        };

        var quota = testData.Surveys[0].GetQuota(quotaName);
        quota.Cells = new[]
        {
            new CellData { Id = 1, Values="q2=1,q4=1", Counter=6, Limit=10 },
            new CellData { Id = 2, Values="q2=1,q4=2", Counter=7, Limit=10 },
            new CellData { Id = 3, Values="q2=2,q4=1", Counter=5, Limit=10 },
            new CellData { Id = 4, Values="q2=2,q4=2", Counter=3, Limit=10 }
        };

        var context = await testData.CreateAsync(Fixture);

        var survey = context.Surveys["S1"];
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(survey.ProjectId);

        var cells = _getMaxAndMinFilledCellsQueries.ExecuteEntityList(
            quota.Id, quotaName, surveyConnectionInfo, 2, 1.0f, 10).ToList();

        Assert.Equal(2, cells.Count);
        
        var rightCells = new[] { 1, 3, 4 };
        Assert.Contains(cells[0].CellId, rightCells);
        Assert.Contains(cells[1].CellId, rightCells);
        
    }

    private bool AreCellsTheSame(List<PromotedCellEntity> expectedCells, List<PromotedCellEntity> actualCells, out string message)
    {
        if (expectedCells.Count != actualCells.Count)
        {
            message = "Cell arrays have different count";
            return false;
        }

        for (int i=0; i < expectedCells.Count; i++)
        {
            var cellId = expectedCells[i].CellId;
            var actualCell = actualCells.FirstOrDefault(x=>x.CellId == cellId);

            if (actualCell == null)
            {
                message = $"No cell with id {cellId}";
                return false;
            }

            if (expectedCells[i].QuotaId != actualCells[i].QuotaId)
            {
                message = $"Cells with cellId {cellId} have different quotaId";
                return false;
            }

            if (expectedCells[i].QuotaName != actualCells[i].QuotaName)
            {
                message = $"Cells with cellId {cellId} have different QuotaName";
                return false;
            }

            if (expectedCells[i].Priority != actualCells[i].Priority)
            {
                message = $"Cells with cellId {cellId} have different Priority";
                return false;
            }

            if (Math.Abs(expectedCells[i].CallsCountNeededToPromote - actualCells[i].CallsCountNeededToPromote) > 0.0001)
            {
                message = $"Cells with cellId {cellId} have different CallsCountNeededToPromote";
                return false;
            }
        }

        message = string.Empty;
        return true;
    }
}