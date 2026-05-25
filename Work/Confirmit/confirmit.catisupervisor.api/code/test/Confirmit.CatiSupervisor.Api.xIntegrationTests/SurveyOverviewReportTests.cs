using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Xunit;
using CallHistoryQueries = Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries.CallHistoryQueries;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SurveyOverviewReportTests : IntegrationTestBase<SurveyOverviewReportFixture>, IClassFixture<SurveyOverviewReportFixture>
{
    private readonly UserSurveyPermissionsHelper _userPermissionsHelper;
    private readonly CallHistoryQueries _historyQueries;
    private readonly TimeBreakQueries _breakTimeQueries;
    private readonly InterviewerQueries _interviewerQueries;
    private readonly TimeRepresentationAssertion _timeRepresentationAssertion;
    
    public SurveyOverviewReportTests(ITestOutputHelper outputHelper, SurveyOverviewReportFixture fixture) : base(outputHelper, fixture)
    {
        _breakTimeQueries = new TimeBreakQueries();
        _userPermissionsHelper = new UserSurveyPermissionsHelper();
        _historyQueries = new CallHistoryQueries();
        _interviewerQueries = new InterviewerQueries();
        _timeRepresentationAssertion = new TimeRepresentationAssertion();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task SurveyOverviewReport_CorrectDataExpected(bool allInterviewers)
    {
        var context = await new TestData {
            Surveys = [
                new Survey() {
                    Tag = "S1",
                    Name = "TestSurvey1",
                    Interviews = [
                        new Interview() { Tag = "S1.I1", Data = "q1=1,q2=2" },
                        new Interview() { Tag = "S1.I2", Data = "q1=1,q2=2" },
                        new Interview() { Tag = "S1.I3", Data = "q1=3,q2=2" },
                        new Interview() { Tag = "S1.I4", Data = "q1=3,q2=2" }
                    ],
                    Questions = [
                        new SingleQuestion() {
                            Name = "q1", Precodes = "1,2,3"
                        },
                        new SingleQuestion() {
                            Name = "q2", Precodes = "1,2"
                        },
                        new OpenTextQuestion() {
                            Name = "q3", ReplicateDataForMultimode = true
                        }
                    ]
                },
                new Survey() {
                    Tag = "S2",
                    Name = "TestSurvey2",
                    Interviews = [
                        new Interview() { Tag = "S2.I1" },
                        new Interview() { Tag = "S2.I2" },
                        new Interview() { Tag = "S2.I3" },
                        new Interview() { Tag = "S2.I4" }
                    ]
                }
            ],
            Persons = [
                new Person() {
                    Tag = "P1",
                    MemberOfGroups = "PG1"
                },
                new Person() {
                    Tag = "P2",
                    MemberOfGroups = "PG2"
                },
                new Person() {
                    Tag = "P3"
                }
            ],
            PersonGroups = [
                new PersonGroup {
                    Tag = "PG1",
                    Name = "TestGroup_" + Guid.NewGuid()
                },
                new PersonGroup {
                    Tag = "PG2",
                    Name = "TestGroup_" + Guid.NewGuid()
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
        var projectId1 = context.Surveys["S1"].ProjectId;
        var projectId2 = context.Surveys["S2"].ProjectId;
        var interviewerId1 = context.Persons["P1"].Id;
        var interviewerId2 = context.Persons["P2"].Id;
        var interviewerId3 = context.Persons["P3"].Id;
        var groupId1 = context.PersonGroups["PG1"].Id;
        var groupId2 = context.PersonGroups["PG2"].Id;

        int defaultCallCenterId = context.CallCenter["CC.Default"].Id;
        int callCenter2Id = context.CallCenter["CC2"].Id;
        var projectIds = new[] { projectId1, projectId2 };
        var personIds = new[] { interviewerId1, interviewerId2, interviewerId3 };
        await _interviewerQueries.UpdateInterviewerCallCenter(context.Company.Id, interviewerId3, callCenter2Id);
        
        var user = await Fixture.CreateUserContextWithReportsAndCallCentersPermissions(context);
        using (var scope = Fixture.CreateScope(user))
        {
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user.UserName);

            var start1 = DateTime.UtcNow;
            var start2 = start1.AddMinutes(20);
            var start3 = start1.AddMinutes(40);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewerId1, start1, 10, "1234567890", CallOutcome.Completed, 10);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Completed, 5);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10);

            await _historyQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I1"].Id, interviewerId1, start2, 10, "1234567890", CallOutcome.Completed, 10);
            await _historyQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Busy, 10);
            await _historyQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10);

            await _historyQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I4"].Id, 0, start3, 20, "12345678901", CallOutcome.Completed, 10, callCenterId: 0); //dialer

            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I4"].Id, interviewerId3, start3, 10, "1234567890", CallOutcome.Completed, 10,  callCenterId: callCenter2Id);

            
            var breakStartTime1 = start2.AddMinutes(10);
            var breakDurationSeconds = 60 * 5;
            await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime1, breakDurationSeconds, surveyId1, 1);

            var timezoneService = scope.GetService<ITimezoneService>();
            var timezoneId = await timezoneService.GetDefaultCallCenterTimezoneId(context.Company.Id);
            start1 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start1);
            start2 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start2);
            start3 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start3);

            int top = 10;
            int skip = 0;
            string orderBy = "name";
            string filter = null;

            var startTimeForAllRecords = start1;
            var endTimeForAllRecords = start1.AddHours(1);

            var apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords
            });
            var report = apiResponse.Content;

            Assert.Equal(2, report.Items.Count());
            var reportItem1 = report.Items.ToList()[0];
            Assert.Equal(context.Surveys["S1"].SurveyId, reportItem1.Id);
            Assert.Equal(context.Surveys["S1"].ProjectId, reportItem1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, reportItem1.Name);
            Assert.Equal(4, reportItem1.InterviewsCount);
            Assert.Equal(3, reportItem1.CompletesCount);
            var waitingTimeSeconds = 25.0 + 10;
            var durationSeconds = 35.0 + 10;
            var logonTimeHours = (waitingTimeSeconds + durationSeconds + breakDurationSeconds) / 3600;
            var logonTimeWithoutBreaks1 = (waitingTimeSeconds + durationSeconds) / 3600;
            Assert.Equal(logonTimeHours, reportItem1.LogOnTimeHours, 0.000001);
            Assert.Equal(4 / logonTimeWithoutBreaks1, reportItem1.InterviewsPerHour, 0.000001);
            Assert.Equal(3 / logonTimeWithoutBreaks1, reportItem1.CompletesPerHour, 0.000001);
            Assert.Equal(4.0 / 3, reportItem1.InterviewsPerCompletes, 0.000001);
            Assert.Equal((25 / 3) / 60.0, reportItem1.AvgCompletedInterviewsDurationMin, 0.000001); //bvSpSurveyOverviewReport does division rounded down
            Assert.Equal(waitingTimeSeconds / 3600, reportItem1.WaitingTimeHours, 0.000001);

            var reportItem2 = report.Items.ToList()[1];
            Assert.Equal(context.Surveys["S2"].SurveyId, reportItem2.Id);
            Assert.Equal(context.Surveys["S2"].ProjectId, reportItem2.ProjectId);
            Assert.Equal(context.Surveys["S2"].Data.Name, reportItem2.Name);
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(1, reportItem2.CompletesCount);
            var waitingTimeSeconds2 = 30.0;
            var durationSeconds2 = 35.0;
            var logonTimeHours2 = (waitingTimeSeconds2 + durationSeconds2) / 3600;
            var logonTimeWithoutBreaks2 = (waitingTimeSeconds2 + durationSeconds2) / 3600;
            Assert.Equal(logonTimeHours2, reportItem2.LogOnTimeHours, 0.000001);
            Assert.Equal(3 / logonTimeHours2, reportItem2.InterviewsPerHour, 0.000001);
            Assert.Equal(1 / logonTimeHours2, reportItem2.CompletesPerHour, 0.000001);
            Assert.Equal(3.0, reportItem2.InterviewsPerCompletes, 0.000001);
            Assert.Equal(10 / 60.0, reportItem2.AvgCompletedInterviewsDurationMin, 0.000001); //bvSpSurveyOverviewReport does division rounded down
            Assert.Equal(waitingTimeSeconds2 / 3600, reportItem2.WaitingTimeHours, 0.000001);

            var logonTimeWithoutbreaksTotal = logonTimeWithoutBreaks1 + logonTimeWithoutBreaks2;
            Assert.Equal(2, report.TotalCount);
            Assert.Equal(reportItem1.InterviewsCount + reportItem2.InterviewsCount, report.InterviewsCountTotal);
            Assert.Equal(reportItem1.CompletesCount + reportItem2.CompletesCount, report.CompletesCountTotal);
            Assert.Equal(reportItem1.LogOnTimeHours + reportItem2.LogOnTimeHours, report.LogOnTimeHoursTotal);
            Assert.Equal(reportItem1.WaitingTimeHours + reportItem2.WaitingTimeHours, report.WaitingTimeHoursTotal);
            Assert.Equal(report.CompletesCountTotal / logonTimeWithoutbreaksTotal, report.CompletesPerHourTotal, 0.000001);
            Assert.Equal(report.InterviewsCountTotal / logonTimeWithoutbreaksTotal, report.InterviewsPerHourTotal, 0.000001);
            Assert.Equal((double)report.InterviewsCountTotal / report.CompletesCountTotal, report.InterviewsPerCompletesTotal, 0.000001);
            var avg = (reportItem1.AvgCompletedInterviewsDurationMin * reportItem1.CompletesCount + reportItem2.AvgCompletedInterviewsDurationMin * reportItem2.CompletesCount) / (reportItem1.CompletesCount + reportItem2.CompletesCount);
            Assert.Equal(avg, report.AvgCompletedInterviewsDurationMinTotal);

            //check ignoring empty values
            var startTime = start1;
            var endTime = start1.AddMinutes(1);
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTime,
                EndTime = endTime,
                IncludeZeroValues = false
            });
            report = apiResponse.Content;

            Assert.Single(report.Items); //ignores empty values
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(context.Surveys["S1"].SurveyId, reportItem1.Id);
            Assert.Equal(1, reportItem1.InterviewsCount);
            Assert.Equal(1, reportItem1.CompletesCount);
            waitingTimeSeconds = 10.0;
            durationSeconds = 10.0;
            logonTimeHours = (waitingTimeSeconds + durationSeconds) / 3600;
            Assert.Equal(logonTimeHours, reportItem1.LogOnTimeHours, 0.000001);
            Assert.Equal(1 / logonTimeHours, reportItem1.InterviewsPerHour, 0.000001);
            Assert.Equal(1 / logonTimeHours, reportItem1.CompletesPerHour, 0.000001);
            Assert.Equal(1, reportItem1.InterviewsPerCompletes, 0.000001);
            Assert.Equal(10 / 60.0, reportItem1.AvgCompletedInterviewsDurationMin, 0.000001); //bvSpSurveyOverviewReport does division rounded down
            Assert.Equal(waitingTimeSeconds / 3600, reportItem1.WaitingTimeHours, 0.000001);

            //check including empty values
            startTime = start1;
            endTime = start1.AddMinutes(1);
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTime,
                EndTime = endTime,
                IncludeZeroValues = true
            });
            report = apiResponse.Content;

            Assert.Equal(2, report.Items.Count());
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(context.Surveys["S1"].SurveyId, reportItem1.Id);

            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(context.Surveys["S2"].SurveyId, reportItem2.Id);
            Assert.Equal(0, reportItem2.InterviewsCount);
            Assert.Equal(0, reportItem2.CompletesCount);
            Assert.Equal(0, reportItem2.LogOnTimeHours, 0.000001);
            Assert.Equal(0, reportItem2.InterviewsPerHour, 0.000001);
            Assert.Equal(0, reportItem2.CompletesPerHour, 0.000001);
            Assert.Equal(0, reportItem2.InterviewsPerCompletes, 0.000001);
            Assert.Equal(0, reportItem2.AvgCompletedInterviewsDurationMin, 0.000001);
            Assert.Equal(0, reportItem2.WaitingTimeHours, 0.000001);

            //check ShowDialerAttempts
            startTime = start3;
            endTime = start3.AddMinutes(1);
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = [projectId2],
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTime,
                EndTime = endTime,
                ShowDialerAttempts = true
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(2, reportItem1.InterviewsCount);
            Assert.Equal(1, reportItem1.CompletesCount);
            
            //check filtering by callcenter
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                CallCenterIds = [defaultCallCenterId]
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(3, reportItem1.InterviewsCount);
            Assert.Equal(2, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(1, reportItem2.CompletesCount);

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                IncludeZeroValues = true,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                CallCenterIds = [callCenter2Id]
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(1, reportItem1.InterviewsCount);
            Assert.Equal(1, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(0, reportItem2.InterviewsCount);
            Assert.Equal(0, reportItem2.CompletesCount);

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                CallCenterIds = [defaultCallCenterId, callCenter2Id]
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(4, reportItem1.InterviewsCount);
            Assert.Equal(3, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(1, reportItem2.CompletesCount);
            
            if (!allInterviewers)
            {
                //check filter by group id
                apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                    SurveyIds = projectIds,
                    GroupIds = [groupId2],
                    StartTime = startTimeForAllRecords,
                    EndTime = endTimeForAllRecords
                });
                report = apiResponse.Content;
                Assert.Equal(2, report.Items.Count());
                reportItem1 = report.Items.ToList()[0];
                Assert.Equal(1, reportItem1.InterviewsCount);
                Assert.Equal(0, reportItem1.CompletesCount);
                reportItem2 = report.Items.ToList()[1];
                Assert.Equal(1, reportItem2.InterviewsCount);
                Assert.Equal(0, reportItem2.CompletesCount);
            }

            //check processing status code
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                StatusCodes = [(int)CallOutcome.Busy, (int)CallOutcome.Completed]
            });
            report = apiResponse.Content;
            Assert.Equal(2, report.Items.Count());
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(4, reportItem1.InterviewsCount);
            Assert.Equal(4, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(3, reportItem2.CompletesCount);

            //check filtering by shift time
            var startShiftTime = start1;
            var endShiftTime = start1.AddMinutes(10);
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                StartTime = startTimeForAllRecords,
                InterviewerIds = allInterviewers ? null: personIds,
                EndTime = endTimeForAllRecords,
                ShiftStartTime = startShiftTime,
                ShiftEndTime = endShiftTime,
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(1, reportItem1.InterviewsCount);
            Assert.Equal(1, reportItem1.CompletesCount);

            //check filtering by survey variables
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = [projectId1],
                InterviewerIds = allInterviewers ? null: personIds,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "1" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(2, reportItem1.InterviewsCount);
            Assert.Equal(2, reportItem1.CompletesCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = [projectId1],
                InterviewerIds = allInterviewers ? null: personIds,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(2, reportItem1.InterviewsCount);
            Assert.Equal(1, reportItem1.CompletesCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                InterviewerIds = allInterviewers ? null: personIds,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
            Assert.Equal(HttpStatusCode.BadRequest, apiResponse.StatusCode);
            Assert.Equal("\"survey variables filter is available only for one survey\"", apiResponse.Error.Content);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = [projectId1, projectId2],
                InterviewerIds = allInterviewers ? null: personIds,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
            Assert.Equal(HttpStatusCode.BadRequest, apiResponse.StatusCode);
            Assert.Equal("\"survey variables filter is available only for one survey\"", apiResponse.Error.Content);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = [projectId1],
                InterviewerIds = allInterviewers ? null: personIds,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q10", Value = "3" },
                    new SurveyVariable() { Name = "q3", Value = "abc'--" }
                ]
            });
            Assert.Equal(HttpStatusCode.BadRequest, apiResponse.StatusCode);
            Assert.Equal("\"survey variable 'q10' is not available for filtering\"", apiResponse.Error.Content);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = [projectId1],
                InterviewerIds = allInterviewers ? null: personIds,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q3", Value = "abc'" }
                ]
            });
            Assert.Equal(HttpStatusCode.OK, apiResponse.StatusCode);
            
            
            //check odata paging
            top = 1;
            skip = 1;
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            Assert.Equal(surveyId2, report.Items.ToList()[0].Id);

            //check file endpoint 
            await BuildExcelReport_CorrectDataExpected(context, allInterviewers, TimeRepresentationType.Decimal);
            await BuildExcelReport_CorrectDataExpected(context, allInterviewers, TimeRepresentationType.DateTimeString);
        }
        
        //test callcenters filtering does not work for user without supervise callcenter permission
        var user2 = await Fixture.CreateUserContextWithReportsPermission(context);
        using (var scope = Fixture.CreateScope(user2))
        {
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user2.UserName);
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user2.UserName);
            int top = 10;
            int skip = 0;
            string orderBy = "name";
            string filter = null;
            var apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                CallCenterIds = [defaultCallCenterId]
            });
            var report = apiResponse.Content;
            var reportItem1 = report.Items.ToList()[0];
            Assert.Equal(3, reportItem1.InterviewsCount);
            Assert.Equal(2, reportItem1.CompletesCount);
            var reportItem2 = report.Items.ToList()[1];
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(1, reportItem2.CompletesCount);

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                IncludeZeroValues = true,
                CallCenterIds = [callCenter2Id]
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(0, reportItem1.InterviewsCount);
            Assert.Equal(0, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(0, reportItem2.InterviewsCount);
            Assert.Equal(0, reportItem2.CompletesCount);

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                CallCenterIds = [defaultCallCenterId, callCenter2Id]
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(3, reportItem1.InterviewsCount);
            Assert.Equal(2, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(1, reportItem2.CompletesCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                CallCenterIds = null
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(3, reportItem1.InterviewsCount);
            Assert.Equal(2, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(1, reportItem2.CompletesCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyOverviewReportParameters() {
                SurveyIds = projectIds,
                InterviewerIds = allInterviewers ? null: personIds,
                CallCenterIds = []
            });
            report = apiResponse.Content;
            reportItem1 = report.Items.ToList()[0];
            Assert.Equal(3, reportItem1.InterviewsCount);
            Assert.Equal(2, reportItem1.CompletesCount);
            reportItem2 = report.Items.ToList()[1];
            Assert.Equal(3, reportItem2.InterviewsCount);
            Assert.Equal(1, reportItem2.CompletesCount);
        }
    }

    private async Task BuildExcelReport_CorrectDataExpected(TestContext context, bool allInterviewers, TimeRepresentationType timeRepresentationType)
    {
        var personIds = new[] { context.Persons["P1"].Id, context.Persons["P2"].Id, context.Persons["P3"].Id };

        var response = await Fixture.ReportService.BuildExcelReport(new SurveyOverviewExcelReportParameters() {
            InterviewerIds = allInterviewers ? null : personIds,
            TimeRepresentationType = timeRepresentationType
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var fileStream = await response.Content.ReadAsStreamAsync();
        var cells = ExcelFileReader.Read(fileStream);
        
        var surveyDataRowIndex = 11;
        int survey1DataRow, survey2DataRow;
        if (cells[surveyDataRowIndex][0] == context.Surveys["S1"].ProjectId)
        {
            survey1DataRow = surveyDataRowIndex;
            survey2DataRow = surveyDataRowIndex + 1;
        }
        else
        {
            survey2DataRow = surveyDataRowIndex;
            survey1DataRow = surveyDataRowIndex + 1;
        }

        var totalSurveysDataRow = surveyDataRowIndex - 1;
        var totalSurveysCount = cells[totalSurveysDataRow][1];
        var totalLogonTime = cells[totalSurveysDataRow][2];
        var waitingTimeTotal = cells[totalSurveysDataRow][3];
        var attemptsCountTotal = cells[totalSurveysDataRow][4];
        var attemptsPerLogonHour = cells[totalSurveysDataRow][5];
        var completesTotal = cells[totalSurveysDataRow][6];
        var completesPerLogOnHour = cells[totalSurveysDataRow][7];
        var attemptsPerComplete = cells[totalSurveysDataRow][8];
        var avgCompleteLength = cells[totalSurveysDataRow][9];

        Assert.Equal(2.ToString(), totalSurveysCount);
        _timeRepresentationAssertion.AssertHoursEqual(445, totalLogonTime, timeRepresentationType);
        _timeRepresentationAssertion.AssertHoursEqual(65, waitingTimeTotal, timeRepresentationType);
        _timeRepresentationAssertion.AssertMinutesEqual(8, avgCompleteLength, timeRepresentationType);
        Assert.Equal(7.ToString(), attemptsCountTotal);
        Assert.Equal(173.79, Convert.ToDouble(attemptsPerLogonHour), 0.01);
        Assert.Equal(4.ToString(), completesTotal);
        Assert.Equal(99.31, Convert.ToDouble(completesPerLogOnHour), 0.01);
        Assert.Equal(1.75, Convert.ToDouble(attemptsPerComplete), 0.01);

        Assert.Equal(context.Surveys["S1"].ProjectId, cells[survey1DataRow][0]);
        Assert.Equal(context.Surveys["S1"].Data.Name, cells[survey1DataRow][1]);
        _timeRepresentationAssertion.AssertHoursEqual(380, cells[survey1DataRow][2], timeRepresentationType);
        _timeRepresentationAssertion.AssertHoursEqual(35, cells[survey1DataRow][3], timeRepresentationType);
        Assert.Equal(4.ToString(), cells[survey1DataRow][4]);
        Assert.Equal(180.ToString(), cells[survey1DataRow][5]);
        Assert.Equal(3.ToString(), cells[survey1DataRow][6]);
        Assert.Equal(135.ToString(), cells[survey1DataRow][7]);
        Assert.Equal(1.33, Convert.ToDouble(cells[survey1DataRow][8]), 0.01);
        _timeRepresentationAssertion.AssertMinutesEqual(8, cells[survey1DataRow][9], timeRepresentationType);

        Assert.Equal(context.Surveys["S2"].ProjectId, cells[survey2DataRow][0]);
        Assert.Equal(context.Surveys["S2"].Data.Name, cells[survey2DataRow][1]);
        _timeRepresentationAssertion.AssertHoursEqual(65, cells[survey2DataRow][2], timeRepresentationType);
        _timeRepresentationAssertion.AssertHoursEqual(30, cells[survey2DataRow][3], timeRepresentationType);
        Assert.Equal(3.ToString(), cells[survey2DataRow][4]);
        Assert.Equal(166.15, Convert.ToDouble(cells[survey2DataRow][5]), 0.01);
        Assert.Equal(1.ToString(), cells[survey2DataRow][6]);
        Assert.Equal(55.38, Convert.ToDouble(cells[survey2DataRow][7]), 0.01);
        Assert.Equal(3, Convert.ToDouble(cells[survey2DataRow][8]), 0.01);
        _timeRepresentationAssertion.AssertMinutesEqual(10, cells[survey2DataRow][9], timeRepresentationType);
    }
}