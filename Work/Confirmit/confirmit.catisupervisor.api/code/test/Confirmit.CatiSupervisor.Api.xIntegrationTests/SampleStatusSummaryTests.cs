using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SampleStatusSummaryTests : IntegrationTestBase<SampleStatusSummaryFixture>, IClassFixture<SampleStatusSummaryFixture>
{
    public SampleStatusSummaryTests(ITestOutputHelper outputHelper, SampleStatusSummaryFixture fixture) : base(outputHelper, fixture)
    {
    }

    [Fact]
    public async Task GetSampleStatusSummary_CorrectDataExpected()
    {
        var context = await new TestData {
            Surveys =
            [
                new Survey() {
                    Tag = "S1",
                    Open = true,
                    Interviews =
                    [
                        new Interview() { Tag = "S1.I1", RespondentName = "testName1", TelephoneNumber = "1123", ITS = (int)CallOutcome.Completed },
                        new Interview() { Tag = "S1.I2", RespondentName = "testName2", TelephoneNumber = "1123", ITS = (int)CallOutcome.FreshSample, Call = new Call() { State = CallState.Scheduled } },
                        new Interview() { Tag = "S1.I3", RespondentName = "testName2", TelephoneNumber = "1123", ITS = (int)CallOutcome.FreshSample, Call = new Call() { State = CallState.DisabledByUser } },
                        new Interview() { Tag = "S1.I4", RespondentName = "testName2", TelephoneNumber = "1123", ITS = (int)CallOutcome.FreshSample, Call = new Call() { State = CallState.DisabledByFCD } },
                        new Interview() { Tag = "S1.I5", RespondentName = "testName3", TelephoneNumber = "1123", ITS = (int)CallOutcome.FreshSample, Call = new Call() { State = CallState.Scheduled } },
                        new Interview() { Tag = "S1.I6", RespondentName = "testName4", TelephoneNumber = "1123", ITS = (int)CallOutcome.Completed },
                        new Interview() { Tag = "S1.I7", RespondentName = "testName4", TelephoneNumber = "1123", ITS = (int)CallOutcome.Error, Call = new Call() { State = CallState.Scheduled } },
                        new Interview() { Tag = "S1.I8", RespondentName = "testName4", TelephoneNumber = "112356", ITS = (int)CallOutcome.Error, Call = new Call() { State = CallState.DisabledByUser } }
                    ]
                }
            ]
        }.CreateAsync(Fixture);

        await Fixture.DeleteCall(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
        await Fixture.DeleteCall(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I6"].Id);

        var filter1Id = await Fixture.AddFilter(context.Company.Id, new BvFilters() {
            Name = $"Filter1ForSurvey{context.Surveys["S1"].ProjectId}",
            SurveySid = context.Surveys["S1"].SurveyId,
            Description = "test filter 1",
            AndOrOperator = (int)AndOrOperator.And,
            Hidden = 0
        });

        var filter2Id = await Fixture.AddFilter(context.Company.Id, new BvFilters() {
            Name = $"Filter2ForSurvey{context.Surveys["S1"].ProjectId}",
            SurveySid = context.Surveys["S1"].SurveyId,
            Description = "test filter 2",
            AndOrOperator = (int)AndOrOperator.And,
            Hidden = 0
        });

        await Fixture.AddFilterField(context.Company.Id, new BvFilterFields() {
            FilterSid = filter1Id,
            Table = (int)TableTypes.Interview,
            Column = "TransientState",
            Sign = (int)FilterOperator.Equal,
            Value = ((int)CallOutcome.Error).ToString(),
            IsNeedCast = false,
            Type = (int)VariableTypes.Integer
        });

        await Fixture.AddFilterField(context.Company.Id, new BvFilterFields() {
            FilterSid = filter2Id,
            Table = (int)TableTypes.Call,
            Column = "CallState",
            Sign = (int)FilterOperator.Equal,
            Value = ((int)CallState.DisabledByUser).ToString(),
            IsNeedCast = false,
            Type = (int)VariableTypes.Integer
        });

        await Fixture.AddFilterField(context.Company.Id, new BvFilterFields() {
            FilterSid = filter2Id,
            Table = (int)TableTypes.Subfilter,
            Column = "",
            Sign = (int)FilterOperator.Subfilter,
            Value = filter1Id.ToString(),
            IsNeedCast = false,
            Type = (int)VariableTypes.Subfilter
        });

        var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
        await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

        var projectId = context.Surveys["S1"].ProjectId;

        using (Fixture.CreateScope(user))
        {
            var res = await Fixture.SampleStatusSummaryService.GetSampleStatusSummary(projectId, null, false);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            var statusSummary = res.Content.ToList();
            Assert.Equal(3, statusSummary.Count);

            Assert.Equal(13, statusSummary[0].Id);
            Assert.Equal("Completed", statusSummary[0].Name);
            Assert.Equal(2, statusSummary[0].Count);
            Assert.Equal(0, statusSummary[0].ScheduledCalls);
            Assert.Equal(0, statusSummary[0].EnabledCalls);
            Assert.Equal(0, statusSummary[0].DisabledCalls);
            Assert.Equal(0, statusSummary[0].DisabledByQuotaCalls);

            Assert.Equal(16, statusSummary[1].Id);
            Assert.Equal("Fresh sample", statusSummary[1].Name);
            Assert.Equal(4, statusSummary[1].Count);
            Assert.Equal(4, statusSummary[1].ScheduledCalls);
            Assert.Equal(2, statusSummary[1].EnabledCalls);
            Assert.Equal(1, statusSummary[1].DisabledCalls);
            Assert.Equal(1, statusSummary[1].DisabledByQuotaCalls);

            Assert.Equal(30, statusSummary[2].Id);
            Assert.Equal("Error", statusSummary[2].Name);
            Assert.Equal(2, statusSummary[2].Count);
            Assert.Equal(2, statusSummary[2].ScheduledCalls);
            Assert.Equal(1, statusSummary[2].EnabledCalls);
            Assert.Equal(1, statusSummary[2].DisabledCalls);
            Assert.Equal(0, statusSummary[2].DisabledByQuotaCalls);

            res = await Fixture.SampleStatusSummaryService.GetSampleStatusSummary(projectId, null, true);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            statusSummary = res.Content.ToList();
            Assert.Equal(2, statusSummary.Count);
            Assert.Equal(13, statusSummary[0].Id);

            res = await Fixture.SampleStatusSummaryService.GetSampleStatusSummary(projectId, filter1Id, true);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            statusSummary = res.Content.ToList();
            Assert.Single(statusSummary);
            Assert.Equal((int)CallOutcome.Error, statusSummary[0].Id);
            Assert.Equal(2, statusSummary[0].Count);
            
            res = await Fixture.SampleStatusSummaryService.GetSampleStatusSummary(projectId, filter2Id, true);
            Assert.Equal(HttpStatusCode.OK, res.StatusCode);
            statusSummary = res.Content.ToList();
            Assert.Single(statusSummary);
            Assert.Equal((int)CallOutcome.Error, statusSummary[0].Id);
            Assert.Equal(1, statusSummary[0].Count);
        }
    }
}