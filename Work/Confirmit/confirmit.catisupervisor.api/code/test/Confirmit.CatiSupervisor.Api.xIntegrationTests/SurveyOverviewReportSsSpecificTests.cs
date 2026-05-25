using System;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;
using CallHistoryQueries = Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries.CallHistoryQueries;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

[Collection(TestCollections.SystemSettingsSpecificTests)]
public class SurveyOverviewReportSsSpecificTests : IntegrationTestBase<SurveyOverviewReportSsSpecificFixture>, IClassFixture<SurveyOverviewReportSsSpecificFixture>
{
    private readonly UserSurveyPermissionsHelper _userPermissionsHelper;
    private readonly CallHistoryQueries _historyQueries;
    private readonly TimeBreakQueries _breakTimeQueries;

    public SurveyOverviewReportSsSpecificTests(ITestOutputHelper outputHelper, SurveyOverviewReportSsSpecificFixture fixture) : base(outputHelper, fixture)
    {
        _breakTimeQueries = new TimeBreakQueries();
        _userPermissionsHelper = new UserSurveyPermissionsHelper();
        _historyQueries = new CallHistoryQueries();
        new InterviewerQueries();
        new TimeRepresentationAssertion();
    }

    [Fact]
    public async Task SurveyOverviewReport_ActiveBreak_CorrectLogonTimeExpected()
    {
        var context = await new TestData
        {
            SystemSettings =
            {
                { "Console.IncludeOpenEndReviewTimeInInterviewDuration", false }
            },
            Surveys =
            [
                new Survey()
                {
                    Tag = "S1",
                    Name = "TestSurvey1",
                    Interviews =
                    [
                        new Interview() { Tag = "S1.I1", Data = "q1=1,q2=2" },
                        new Interview() { Tag = "S1.I2", Data = "q1=1,q2=2" },
                        new Interview() { Tag = "S1.I3", Data = "q1=3,q2=2" },
                        new Interview() { Tag = "S1.I4", Data = "q1=3,q2=2" }
                    ],
                    Questions =
                    [
                        new SingleQuestion()
                        {
                            Name = "q1", Precodes = "1,2,3"
                        },
                        new SingleQuestion()
                        {
                            Name = "q2", Precodes = "1,2"
                        },
                        new OpenTextQuestion()
                        {
                            Name = "q3", ReplicateDataForMultimode = true
                        }
                    ]
                }
            ],
            Persons =
            [
                new Person()
                {
                    Tag = "P1"
                }
            ]
        }.CreateAsync(Fixture);

        var surveyId1 = context.Surveys["S1"].SurveyId;
        var projectId1 = context.Surveys["S1"].ProjectId;
        var interviewerId1 = context.Persons["P1"].Id;


        var utcNow = DateTime.UtcNow;

        var shiftStartTime = utcNow.AddMinutes(-10);
        var shiftEndTime = shiftStartTime.AddHours(10);

        var interviewStart = shiftStartTime.AddMinutes(5);
        var breakStart = interviewStart.AddMinutes(2);

        await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewerId1, interviewStart, 10, "1234567890",
            CallOutcome.Completed, 10, 5, 1, 2, 3);
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStart, null, surveyId1, 1);

        var user = await Fixture.CreateUserContextWithReportsAndCallCentersPermissions(context);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);

        using (var scope = Fixture.CreateScope(user))
        {
            int top = 10;
            int skip = 0;
            string orderby = null;
            string filter = null;
            var parameters = new SurveyOverviewReportParameters()
            {
                InterviewerIds = [interviewerId1],
                StartTime = shiftStartTime,
                EndTime = shiftEndTime,
                ShiftStartTime = shiftStartTime,
                ShiftEndTime = shiftEndTime
            };

            var apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderby, filter, parameters);
            var report = apiResponse.Content;
            var items = report.Items;
            var survey1 = items.Single(x => x.ProjectId == projectId1);

            var logonTime = survey1.LogOnTimeHours * 3600;
            var logonTimeWithoutBreaks = survey1.LogOnHoursWithoutBreaks * 3600;
            
            Assert.True(logonTime >=3 * 60 + 20);
            Assert.True(logonTime < 4 * 60);
        }
    }
}