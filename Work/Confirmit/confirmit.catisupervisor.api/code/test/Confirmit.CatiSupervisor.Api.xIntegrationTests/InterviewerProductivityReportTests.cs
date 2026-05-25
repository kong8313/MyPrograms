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

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class InterviewerProductivityReportTests : IntegrationTestBase<InterviewerProductivityReportFixture>, IClassFixture<InterviewerProductivityReportFixture>
{
    private readonly UserSurveyPermissionsHelper _userPermissionsHelper;
    private readonly CallHistoryQueries _callHistoryQueries;
    private readonly TimeBreakQueries _breakTimeQueries;
    private readonly InterviewerQueries _interviewerQueries;
    private readonly TimeRepresentationAssertion _timeRepresentationAssertion;

    private SharedSurvey survey1 = new SharedSurvey();
    private SharedSurvey survey2 = new SharedSurvey();

    public InterviewerProductivityReportTests(ITestOutputHelper outputHelper, InterviewerProductivityReportFixture fixture) : base(outputHelper, fixture)
    {
        _userPermissionsHelper = new UserSurveyPermissionsHelper();
        _callHistoryQueries = new CallHistoryQueries();
        _breakTimeQueries = new TimeBreakQueries();
        _interviewerQueries = new InterviewerQueries();
        _timeRepresentationAssertion = new TimeRepresentationAssertion();
    }
    
    [Fact]
    public async Task InterviewerProductivityReport_NoCallCentersPermission_FilteringByCallCenterDoesNotWork()
    {
        var context = await new TestData {
            Surveys = [
                new Survey(survey1) {
                    Tag = "S1",
                    Name = "TestSurvey1",
                    Interviews = [
                        new Interview() { Tag = "S1.I1" },
                        new Interview() { Tag = "S1.I2" },
                        new Interview() { Tag = "S1.I3" },
                        new Interview() { Tag = "S1.I4" }
                    ]
                },
                new Survey(survey2) {
                    Tag = "S2",
                    Name = "TestSurvey2",
                    Interviews = [
                        new Interview() { Tag = "S2.I1" },
                        new Interview() { Tag = "S2.I2" },
                        new Interview() { Tag = "S2.I3" },
                        new Interview() { Tag = "S2.I4" },
                        new Interview() { Tag = "S2.I5" }
                    ]
                }
            ],
            Persons = [
                new Person() {
                    Tag = "P1",
                },
                new Person() {
                    Tag = "P2",
                }
            ],
            CallCenters = new[] {
                CallCenter.Default,
                new CallCenter() {
                    Tag = "CC2",
                    Name = "CallCenter2"
                }
            }
        }.CreateAsync(Fixture);

        var surveyId1 = context.Surveys["S1"].SurveyId;
        var surveyId2 = context.Surveys["S2"].SurveyId;
        var interviewerId1 = context.Persons["P1"].Id;
        var interviewerId2 = context.Persons["P2"].Id;
        var interviewerIds = new int[] { interviewerId1, interviewerId2 };

        var user = await Fixture.CreateUserContextWithReportsPermission(context);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user.UserName);

        int defaultCallCenterId = context.CallCenter["CC.Default"].Id;
        int callCenter2Id = context.CallCenter["CC2"].Id;
        await _interviewerQueries.UpdateInterviewerCallCenter(context.Company.Id, interviewerId2, callCenter2Id);

        var start1 = DateTime.UtcNow;

        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewerId1, start1, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3, callCenterId: defaultCallCenterId);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I2"].Id, interviewerId1, start1, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3, callCenterId: defaultCallCenterId);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I3"].Id, interviewerId2, start1, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3, callCenterId: callCenter2Id);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S2.I1"].Id, interviewerId2, start1, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3, callCenterId: callCenter2Id);
        using (var scope = Fixture.CreateScope(user))
        {
            int top = 10;
            int skip = 0;
            string orderby = null;
            string filter = null;
            var apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds
            });
            var report = apiResponse.Content;
            var items = report.Items.Select(x => x.Data);
            var interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            var interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            Assert.Equal(2, Convert.ToInt32(interviewer1["DialingsCount"]));
            Assert.Equal(2, Convert.ToInt32(interviewer1["Completes"]));
            Assert.Null(interviewer2);

            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                CallCenterIds = [defaultCallCenterId, callCenter2Id]
            });
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            Assert.Equal(2, Convert.ToInt32(interviewer1["DialingsCount"]));
            Assert.Equal(2, Convert.ToInt32(interviewer1["Completes"]));
            Assert.Null(interviewer2);

            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                CallCenterIds = [callCenter2Id]
            });
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            Assert.Null(interviewer1);
            Assert.Null(interviewer2);

            var activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                CallCenterIds = [defaultCallCenterId]
            });
            Assert.Single(activeSurveys);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                CallCenterIds = [defaultCallCenterId, callCenter2Id]
            });
            Assert.Single(activeSurveys);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                CallCenterIds = []
            });
            Assert.Single(activeSurveys);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                CallCenterIds = null
            });
            Assert.Single(activeSurveys);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                CallCenterIds = [callCenter2Id]
            });
            Assert.Empty(activeSurveys);
        }
    }
}
