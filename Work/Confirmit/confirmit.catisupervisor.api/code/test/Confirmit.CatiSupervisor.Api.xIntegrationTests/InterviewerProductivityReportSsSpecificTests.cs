using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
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
using Newtonsoft.Json;
using Xunit;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

[Collection(TestCollections.SystemSettingsSpecificTests)]
public class InterviewerProductivityReportSsSpecificTests : IntegrationTestBase<InterviewerProductivityReportSsSpecificFixture>, IClassFixture<InterviewerProductivityReportSsSpecificFixture>
{
    private readonly UserSurveyPermissionsHelper _userPermissionsHelper;
    private readonly CallHistoryQueries _callHistoryQueries;
    private readonly TimeBreakQueries _breakTimeQueries;
    private readonly InterviewerQueries _interviewerQueries;
    private readonly TimeRepresentationAssertion _timeRepresentationAssertion;

    private SharedSurvey survey1 = new SharedSurvey();
    private SharedSurvey survey2 = new SharedSurvey();

    public InterviewerProductivityReportSsSpecificTests(ITestOutputHelper outputHelper, InterviewerProductivityReportSsSpecificFixture fixture) : base(outputHelper, fixture)
    {
        _userPermissionsHelper = new UserSurveyPermissionsHelper();
        _callHistoryQueries = new CallHistoryQueries();
        _breakTimeQueries = new TimeBreakQueries();
        _interviewerQueries = new InterviewerQueries();
        _timeRepresentationAssertion = new TimeRepresentationAssertion();
    }

    [Fact]
    public async Task InterviewerProductivityReport_FilteringByDialType_CorrectDataExpected()
    {
        var context = await new TestData {
            SystemSettings = {  
                { "Console.IncludeOpenEndReviewTimeInInterviewDuration", false }  
            }, 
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
                },
                new Person() {
                    Tag = "P3",
                },
                new Person() {
                    Tag = "P4",
                }
            ],
        }.CreateAsync(Fixture);

        var surveyId1 = context.Surveys["S1"].SurveyId;
        var surveyId2 = context.Surveys["S2"].SurveyId;
        var projectId1 = context.Surveys["S1"].ProjectId;
        var projectId2 = context.Surveys["S2"].ProjectId;
        var interviewerId1 = context.Persons["P1"].Id;
        var interviewerId2 = context.Persons["P2"].Id;
        var interviewerId3 = context.Persons["P3"].Id;
        var interviewerId4 = context.Persons["P4"].Id;
        var surveyIds = new string[] { projectId1, projectId2 };
        var interviewerIds = new int[] { interviewerId1, interviewerId2 };
        var interviewerIdsForActiveSurveys = new int[] { interviewerId3, interviewerId4 };

        var user = await Fixture.CreateUserContextWithReportsAndCallCentersPermissions(context);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user.UserName);

        var start1 = DateTime.UtcNow;
        var start2 = start1.AddMinutes(20);
        var start3 = start1.AddMinutes(40);

        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewerId1, start1, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3, dialTypeId: "1");
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Completed, 5, 5, 1, 2, 3, dialTypeId: "0");
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I1"].Id, interviewerId1, start2, 10, "1234567890", CallOutcome.Completed, 10, 10, 1, 2, 3, dialTypeId: "0");
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Busy, 10, 10, 1, 2, 3, dialTypeId: "1");

        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10, 10, 5, 10, 15, dialTypeId: "1");
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10, 5, 5, 10, 15, dialTypeId: "0");

        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I4"].Id, 0, start3, 20, "12345678901", CallOutcome.Completed, 10, 0, 0, 0, 0); //dialer


        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I4"].Id, interviewerId3, start1, 20, "12345678901", CallOutcome.Completed, 10, 0, 0, 0, 0, dialTypeId: "0");
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I5"].Id, interviewerId4, start1, 20, "12345678901", CallOutcome.Completed, 10, 0, 0, 0, 0, dialTypeId: "1");

        var breakStartTime1 = start1.AddMinutes(2);
        var breakStartTime2 = breakStartTime1.AddMinutes(9);
        var paidBreakDurationSeconds = 9 * 60;
        var unPaidBreakDurationSeconds = 5 * 60;
        var unpaidBreakTypeId = await _breakTimeQueries.AddUnpaidBreakType(context.Company.Id);
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime1, paidBreakDurationSeconds, surveyId1, 1, "0");
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime2, unPaidBreakDurationSeconds, surveyId1, unpaidBreakTypeId, "0");
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime1, paidBreakDurationSeconds, surveyId1, 1, "1");
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime2, unPaidBreakDurationSeconds, surveyId1, unpaidBreakTypeId, "1");


        var login1 = start1;
        var logout1 = start3.AddMinutes(1);
        var login2 = start2;
        var logout2 = start3.AddMinutes(1);
        var login3 = start3;
        var logout3 = start3.AddMinutes(15);
        await Fixture.AddInterviewerLoginHistoryRecord(context.Company.Id, interviewerId1, login1, logout1, "0");
        await Fixture.AddInterviewerLoginHistoryRecord(context.Company.Id, interviewerId2, login2, logout2, "1");
        await Fixture.AddInterviewerLoginHistoryRecord(context.Company.Id, interviewerId2, login3, logout3, "0");


        var interviewingTIme1 = 15;
        var interviewingTIme2 = 20;
        var paidBreakDuration1 = paidBreakDurationSeconds;
        var unPaidBreakDuration1 = unPaidBreakDurationSeconds;
        var waitingTIme1 = 15;
        var waitingTIme2 = 10;
        var reviewTime1 = 15;
        var reviewTime2 = 5;
        var completes1 = 2;
        var completes2 = 0;
        var interviews1 = 2;
        var interviews2 = 1;
        var completedDuration1 = 15;
        var logonTIme1 = interviewingTIme1 + waitingTIme1 + reviewTime1 + paidBreakDuration1 + unPaidBreakDuration1;
        var workingTime1 = interviewingTIme1 + waitingTIme1 + reviewTime1;
        var logonTIme2 = interviewingTIme2 + waitingTIme2 + reviewTime2;

        var timeRepresentationType = TimeRepresentationType.Decimal;

        using (var scope = Fixture.CreateScope(user))
        {
            //test counting logon time without surveys specification 
            int top = 10;
            int skip = 0;
            string orderby = null;
            string filter = null;
            var apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                DialTypeIds = [0]
            });
            var report = apiResponse.Content;
            var items = report.Items.Select(x => x.Data);
            var interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            var interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            //test general data counting with filter by dialtype id
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds,
                DialTypeIds = [0]
            });
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            var dialer = items.Single(x => Convert.ToInt32(x["PersonId"]) == 0);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);
            Assert.Equal("Dialer", (string)dialer["PersonName"]);

            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme1, interviewer1["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakDuration1, interviewer1["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(unPaidBreakDuration1, interviewer1["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime1, interviewer1["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews1, Convert.ToInt32(interviewer1["DialingsCount"]));
            Assert.Equal(completes1, Convert.ToInt32(interviewer1["Completes"]));
            Assert.Equal((double)interviews1 * 3600 / workingTime1, (double)interviewer1["DialingsPerLogOnHours"], 0.00001);
            Assert.Equal((double)completes1 * 3600 / workingTime1, (double)interviewer1["CompletesPerLogOnHours"], 0.00001);
            Assert.Equal(interviews1 * 1.0 / completes1, (double)interviewer1["DialingsPerComplete"], 0.00001);
            _timeRepresentationAssertion.AssertMinutesEqual((completedDuration1 / completes1), interviewer1["AverageDuration"], timeRepresentationType);

            Assert.Equal(context.Persons["P2"].Data.Name, (string)interviewer2["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme2, interviewer2["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme2, interviewer2["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(0, interviewer2["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(0, interviewer2["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime2, interviewer2["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews2, Convert.ToInt32(interviewer2["DialingsCount"]));
            Assert.Equal(completes2, Convert.ToInt32(interviewer2["Completes"]));
            Assert.Equal((double)interviews2 * 3600 / logonTIme2, (double)interviewer2["DialingsPerLogOnHours"], 0.00001);
            Assert.Equal((double)completes2 * 3600 / logonTIme2, (double)interviewer2["CompletesPerLogOnHours"], 0.00001);
            Assert.Equal(0, (double)interviewer2["DialingsPerComplete"], 0.00001);
            _timeRepresentationAssertion.AssertMinutesEqual(0, interviewer2["AverageDuration"], timeRepresentationType);

            //test counting total values
            var totalValues = report.TotalValues;


            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1 + logonTIme2, totalValues["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme1 + waitingTIme2, totalValues["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakDuration1, totalValues["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(unPaidBreakDuration1, totalValues["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime1 + reviewTime2, totalValues["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews1 + interviews2, Convert.ToInt32(totalValues["DialingsCount"]));
            Assert.Equal(completes1 + completes2, Convert.ToInt32(totalValues["Completes"]));
            Assert.Equal((double)(interviews1 + interviews2) * 3600 / (workingTime1 + logonTIme2), double.Parse(totalValues["DialingsPerLogOnHours"]), 0.001);
            Assert.Equal((double)(completes1 + completes2) * 3600 / (workingTime1 + logonTIme2), double.Parse(totalValues["CompletesPerLogOnHours"]), 0.001);
            Assert.Equal((double)(interviews1 + interviews2) / (completes1 + completes2), double.Parse(totalValues["DialingsPerComplete"]), 0.001);

            paidBreakDurationSeconds = 2 * 9 * 60;
            unPaidBreakDurationSeconds = 2 * 5 * 60;
            // Check that filtering by 2 dial types = all values returned
            interviewingTIme1 = 30;
            paidBreakDuration1 = paidBreakDurationSeconds;
            unPaidBreakDuration1 = unPaidBreakDurationSeconds;
            waitingTIme1 = 35;
            reviewTime1 = 30;
            completes1 = 3;
            interviews1 = 4;
            completedDuration1 = 25;
            logonTIme1 = interviewingTIme1 + waitingTIme1 + reviewTime1 + paidBreakDuration1 + unPaidBreakDuration1;
            workingTime1 = interviewingTIme1 + waitingTIme1 + reviewTime1;
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds,
                DialTypeIds = [0, 1]
            });
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);

            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme1, interviewer1["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakDuration1, interviewer1["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(unPaidBreakDuration1, interviewer1["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime1, interviewer1["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews1, Convert.ToInt32(interviewer1["DialingsCount"]));
            Assert.Equal(completes1, Convert.ToInt32(interviewer1["Completes"]));
            Assert.Equal((double)interviews1 * 3600 / workingTime1, (double)interviewer1["DialingsPerLogOnHours"], 0.00001);
            Assert.Equal((double)completes1 * 3600 / workingTime1, (double)interviewer1["CompletesPerLogOnHours"], 0.00001);
            Assert.Equal((double)interviews1 / completes1, (double)interviewer1["DialingsPerComplete"], 0.00001);
            _timeRepresentationAssertion.AssertMinutesEqual((completedDuration1 / completes1), interviewer1["AverageDuration"], timeRepresentationType);

            //Check filtering works without survey specified
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                DialTypeIds = [1],
                InterviewerIds = interviewerIds,
            });

            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            _timeRepresentationAssertion.AssertHoursEqual(logout2 - login2, interviewer2["LogOnHours"], timeRepresentationType);

            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                DialTypeIds = [0],
                InterviewerIds = interviewerIds,
            });

            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            _timeRepresentationAssertion.AssertHoursEqual(logout3 - login3, interviewer2["LogOnHours"], timeRepresentationType);


            //check active surveys endpoint 
            var activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIdsForActiveSurveys
            });

            Assert.Equal(2, activeSurveys.Count());
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId2));

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                DialTypeIds = [0, 1],
                InterviewerIds = interviewerIdsForActiveSurveys
            });

            Assert.Equal(2, activeSurveys.Count());
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId2));

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                DialTypeIds = [0],
                InterviewerIds = interviewerIdsForActiveSurveys
            });

            Assert.Single(activeSurveys);
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));
            Assert.Null(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId2));

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                DialTypeIds = [1],
                InterviewerIds = interviewerIdsForActiveSurveys
            });

            Assert.Single(activeSurveys);
            Assert.Null(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId2));
        }
    }

    [Fact]
    public async Task InterviewerProductivityReport_ActiveBreak_CorrectLogonTimeExpected()
    {
        var context = await new TestData
        {
            SystemSettings =
            {
                { "Console.IncludeOpenEndReviewTimeInInterviewDuration", false }
            },
            Surveys =
            [
                new Survey(survey1)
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

        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewerId1, interviewStart, 10, "1234567890",
            CallOutcome.Completed, 10, 5, 1, 2, 3);
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStart, null, 0, 1);

        var user = await Fixture.CreateUserContextWithReportsAndCallCentersPermissions(context);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);


        using (var scope = Fixture.CreateScope(user))
        {
            int top = 10;
            int skip = 0;
            string orderby = null;
            string filter = null;
            var parameters = new InterviewerProductivityReportParameters()
            {
                TemplateId = 1,
                InterviewerIds = [interviewerId1],
                StartTime = shiftStartTime,
                EndTime = shiftEndTime,
                ShiftStartTime = shiftStartTime,
                ShiftEndTime = shiftEndTime
            };

            var apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            var report = apiResponse.Content;
            var items = report.Items.Select(x => x.Data);
            var interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);


            var logonTime = double.Parse(interviewer1["LogOnHours"].ToString()) * 3600;
            var breakTime = double.Parse(interviewer1["BreakHoursPaid"].ToString()) * 3600;


            Assert.True(logonTime >=3 * 60 + 20);
            Assert.True(logonTime < 4 * 60 + 20);
            Assert.True(breakTime >=3 * 60);
            Assert.True(breakTime < 4 * 60);
        }
    }

    [Fact]
    public async Task InterviewerProductivityReport_IncludeOpenEndReviewTimeInInterviewDurationDisabled_CorrectDataExpected()
    {
        var context = await new TestData {
            SystemSettings = {
                { "Console.IncludeOpenEndReviewTimeInInterviewDuration", false }
            },
            Surveys = [
                new Survey(survey1) {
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
                new Survey(survey2) {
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
                    Tag = "P3",
                    MemberOfGroups = "PG3"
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
                },
                new PersonGroup {
                    Tag = "PG3",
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
        var groupId3 = context.PersonGroups["PG3"].Id;
        var surveyIds = new string[] { projectId1, projectId2 };
        var interviewerIds = new int[] { interviewerId1, interviewerId2 };


        int defaultCallCenterId = context.CallCenter["CC.Default"].Id;
        int callCenter2Id = context.CallCenter["CC2"].Id;
        await _interviewerQueries.UpdateInterviewerCallCenter(context.Company.Id, interviewerId3, callCenter2Id);

        var user = await Fixture.CreateUserContextWithReportsAndCallCentersPermissions(context);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user.UserName);

        var start1 = DateTime.UtcNow;
        var start2 = start1.AddMinutes(20);
        var start3 = start1.AddMinutes(40);

        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewerId1, start1, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Completed, 5, 5, 1, 2, 3);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10, 10, 5, 10, 15);

        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I1"].Id, interviewerId1, start2, 10, "1234567890", CallOutcome.Completed, 10, 10, 1, 2, 3);
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Busy, 10, 10, 1, 2, 3);
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10, 5, 5, 10, 15);

        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I4"].Id, 0, start3, 20, "12345678901", CallOutcome.Completed, 10, 0, 0, 0, 0, callCenterId: 0); //dialer

        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I4"].Id, interviewerId3, start3, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3, callCenterId: callCenter2Id);

        var breakStartTime1 = start1.AddMinutes(2);
        var breakStartTime2 = breakStartTime1.AddMinutes(9);
        var paidBreakDurationWithoutSurvey = 3 * 60;
        var paidBreakDurationSeconds = 9 * 60;
        var paidBreakTimeForAllSurveys = paidBreakDurationWithoutSurvey + paidBreakDurationSeconds;
        var unpaidBreakDurationSeconds = 5 * 60;
        var unpaidBreakDurationWithoutSurvey = 4 * 50;
        var unpaidBreakTimeForAllSurveys = unpaidBreakDurationSeconds + unpaidBreakDurationWithoutSurvey;
        var unpaidBreakTypeId = await _breakTimeQueries.AddUnpaidBreakType(context.Company.Id);
        var dialerLogonSeconds = 30;
        var dialerWaitingTime = 10;
        var dialerInterviews = 1;
        var dialerCompletes = 1;

        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime1, paidBreakDurationWithoutSurvey, 0, 1);
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime1, paidBreakDurationSeconds, surveyId1, 1);
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime2, unpaidBreakDurationSeconds, surveyId1, unpaidBreakTypeId);
        await _breakTimeQueries.AddTimeBreaksHistory(context.Company.Id, interviewerId1, breakStartTime2, unpaidBreakDurationWithoutSurvey, 0, unpaidBreakTypeId);

        var login1 = start1;
        var logout1 = start3.AddMinutes(1);
        var login2 = start2;
        var logout2 = start3.AddMinutes(1);
        await Fixture.AddInterviewerLoginHistoryRecord(context.Company.Id, interviewerId1, login1, logout1);
        await Fixture.AddInterviewerLoginHistoryRecord(context.Company.Id, interviewerId2, login2, logout2);


        var interviewingTIme1 = 30;
        var interviewingTIme2 = 40;
        var interviewingTIme3 = 10;
        var paidBreakDuration1 = paidBreakDurationSeconds;
        var unPaidBreakDuration1 = unpaidBreakDurationSeconds;
        var waitingTIme1 = 35;
        var waitingTIme2 = 20;
        var waitingTIme3 = 10;
        var reviewTime1 = 30;
        var reviewTime2 = 15;
        var reviewTime3 = 5;
        var completes1 = 3;
        var completes2 = 0;
        var completes3 = 1;
        var interviews1 = 4;
        var interviews2 = 2;
        var interviews3 = 1;
        var completedDuration1 = 25;
        var logonTIme1 = interviewingTIme1 + waitingTIme1 + reviewTime1 + paidBreakDuration1 + unPaidBreakDuration1;

        var interviewingTime1s1 = 15;
        var waitingTIme1s1 = 15;
        var openEndReviewTIme1s1 = 10;
        var logonTime1Ins1 = interviewingTime1s1 + waitingTIme1s1 + openEndReviewTIme1s1 + paidBreakDuration1 + unPaidBreakDuration1; //logon time for interviewer 1 in survey 1

        var workingTime1 = interviewingTIme1 + waitingTIme1 + reviewTime1;
        var logonTIme2 = interviewingTIme2 + waitingTIme2 + reviewTime2;
        var logonTIme3 = interviewingTIme3 + waitingTIme3 + reviewTime3;

        using (var scope = Fixture.CreateScope(user))
        {
            var timezoneService = scope.GetService<ITimezoneService>();
            var timezoneId = await timezoneService.GetDefaultCallCenterTimezoneId(context.Company.Id);
            start1 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start1);
            start2 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start2);
            start3 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start3);
            login1 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, login1);
            logout1 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, logout1);
            login2 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, login2);
            logout2 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, logout2);

            //test counting logon time without surveys specification 
            int top = 10;
            int skip = 0;
            var startTime = start1.AddMinutes(-5);
            var endTime = logout2.AddMinutes(5);
            string orderby = null;
            string filter = null;
            var parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                StartTime = startTime,
                EndTime = endTime
            };
            var apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            var report = apiResponse.Content;
            var items = report.Items.Select(x => x.Data);
            var interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            var interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            var timeRepresentationType = TimeRepresentationType.Decimal;

            _timeRepresentationAssertion.AssertHoursEqual(logout1 - login1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(logout2 - login2, interviewer2["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakTimeForAllSurveys, (string)interviewer1["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(unpaidBreakTimeForAllSurveys, (string)interviewer1["BreakHoursUnpaid"], timeRepresentationType);

            var activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());
            var s1 = activeSurveys.First(x => x.ProjectId == projectId1);
            Assert.Equal(s1.Name, context.Surveys["S1"].Data.Name);
            var s2 = activeSurveys.First(x => x.ProjectId == projectId2);
            Assert.Equal(s2.Name, context.Surveys["S2"].Data.Name);

            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                SurveyIds = [],
                StartTime = startTime,
                EndTime = endTime
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            _timeRepresentationAssertion.AssertHoursEqual(logout1 - login1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(logout2 - login2, interviewer2["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakTimeForAllSurveys, interviewer1["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(unpaidBreakTimeForAllSurveys, interviewer1["BreakHoursUnpaid"], timeRepresentationType);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());

            var beforeLogout = logout1.AddMinutes(-10);
            var afterLogin = login1.AddMinutes(10);
            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = interviewerIds,
                EndTime = beforeLogout,
                StartTime = afterLogin
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);

            _timeRepresentationAssertion.AssertHoursEqual(beforeLogout - afterLogin, interviewer1["LogOnHours"], timeRepresentationType);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());


            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds
            };

            //test general data counting
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            var dialer = items.Single(x => Convert.ToInt32(x["PersonId"]) == 0);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);
            Assert.Equal("Dialer", (string)dialer["PersonName"]);

            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme1, interviewer1["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakDuration1, interviewer1["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(unPaidBreakDuration1, interviewer1["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime1, interviewer1["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews1, Convert.ToInt32(interviewer1["DialingsCount"]));
            Assert.Equal(completes1, Convert.ToInt32(interviewer1["Completes"]));
            Assert.Equal((double)interviews1 * 3600 / workingTime1, (double)interviewer1["DialingsPerLogOnHours"], 0.00001);
            Assert.Equal((double)completes1 * 3600 / workingTime1, (double)interviewer1["CompletesPerLogOnHours"], 0.00001);
            Assert.Equal((double)interviews1 / completes1, (double)interviewer1["DialingsPerComplete"], 0.00001);
            _timeRepresentationAssertion.AssertMinutesEqual(completedDuration1 / completes1, interviewer1["AverageDuration"], timeRepresentationType);

            Assert.Equal(context.Persons["P2"].Data.Name, (string)interviewer2["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme2, interviewer2["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme2, interviewer2["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(0, interviewer2["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(0, interviewer2["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime2, interviewer2["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews2, Convert.ToInt32(interviewer2["DialingsCount"]));
            Assert.Equal(completes2, Convert.ToInt32(interviewer2["Completes"]));
            Assert.Equal((double)interviews2 * 3600 / logonTIme2, (double)interviewer2["DialingsPerLogOnHours"], 0.00001);
            Assert.Equal((double)completes2 * 3600 / logonTIme2, (double)interviewer2["CompletesPerLogOnHours"], 0.00001);
            Assert.Equal(0, (double)interviewer2["DialingsPerComplete"], 0.00001);
            _timeRepresentationAssertion.AssertMinutesEqual(0, interviewer2["AverageDuration"], timeRepresentationType);


            //test counting total values
            var totalValues = report.TotalValues;


            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1 + logonTIme2 + logonTIme3 + dialerLogonSeconds, totalValues["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme1 + waitingTIme2 + waitingTIme3 + dialerWaitingTime, totalValues["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakDuration1, totalValues["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(unPaidBreakDuration1, totalValues["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime1 + reviewTime2 + reviewTime3, totalValues["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews1 + interviews2 + interviews3 + dialerInterviews, Convert.ToInt32(totalValues["DialingsCount"]));
            Assert.Equal(completes1 + completes2 + completes3 + dialerCompletes, Convert.ToInt32(totalValues["Completes"]));
            Assert.Equal((double)(interviews1 + interviews2 + interviews3 + dialerInterviews) * 3600 / (workingTime1 + logonTIme2 + logonTIme3 + dialerLogonSeconds), double.Parse(totalValues["DialingsPerLogOnHours"]), 0.001);
            Assert.Equal((double)(completes1 + completes2 + completes3 + dialerCompletes) * 3600 / (workingTime1 + logonTIme2 + logonTIme3 + dialerLogonSeconds), double.Parse(totalValues["CompletesPerLogOnHours"]), 0.001);
            Assert.Equal((double)(interviews1 + interviews2 + interviews3 + dialerInterviews) / (completes1 + completes2 + completes3 + dialerCompletes), double.Parse(totalValues["DialingsPerComplete"]), 0.001);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());


            //test filtering by callcenters
            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                CallCenterIds = [defaultCallCenterId, callCenter2Id]
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);
            var interviewer3 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId3);
            Assert.NotNull(interviewer1);
            Assert.NotNull(interviewer2);
            Assert.NotNull(interviewer3);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());

            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                CallCenterIds = [defaultCallCenterId]
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);
            interviewer3 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId3);
            Assert.NotNull(interviewer1);
            Assert.NotNull(interviewer2);
            Assert.Null(interviewer3);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());

            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                CallCenterIds = [callCenter2Id]
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);
            interviewer3 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == interviewerId3);
            Assert.Null(interviewer1);
            Assert.Null(interviewer2);
            Assert.NotNull(interviewer3);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());


            //test filtering by interview ids
            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = [interviewerId1]
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            Assert.Equal(2, report.Items.Count());
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);

            Assert.Equal(context.Persons["P1"].Id, Convert.ToInt32(interviewer1["PersonId"]));
            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());

            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = [interviewerId3]
            };
            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count()); //dialer attempts are also included


            //test filtering by group id
            var groupIds = new int[] { groupId2 };
            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                GroupIds = groupIds
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            Assert.Equal(2, report.Items.Count());
            items = report.Items.Select(x => x.Data);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            Assert.Equal(context.Persons["P2"].Id, Convert.ToInt32(interviewer2["PersonId"]));
            Assert.Equal(context.Persons["P2"].Data.Name, (string)interviewer2["PersonName"]);

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count());

            groupIds = new int[] { groupId3 };
            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                GroupIds = groupIds
            };
            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Equal(2, activeSurveys.Count()); //dialer attempts are also included


            //test template with previewTime, wrapTime, ConnectedTime, InterviewTime columns 
            var customTemplateModel = new InterviewerProductivityReportTemplate {
                Name = "test" + DateTime.UtcNow,
                AccessType = (int)InterviewerProductivityReportAccessTypes.Personal,
                IsPortrait = false,
                IsDefault = false,
                IncludeZeroValues = true,
                ShowDialerAttempts = false,
                IncludeBreakTimeInCalculations = true,
                SplitBySurvey = true,
                TimeRepresentationType = TimeRepresentationType.DateTimeString,
                Columns = [
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "user id",
                        StandardColumnName = "PersonId"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "user name",
                        StandardColumnName = "PersonName"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "log on time",
                        StandardColumnName = "LogOnHours"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "connected time",
                        StandardColumnName = "ConnectedTime"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "wrap time",
                        StandardColumnName = "WrapTime"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "preview time",
                        StandardColumnName = "PreviewTime"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "interview time",
                        StandardColumnName = "InterviewTime"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "average duration",
                        StandardColumnName = "AverageDuration"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "interviews per hour",
                        StandardColumnName = "DialingsPerLogOnHours"
                    },

                    new ProductivityReportTemplateColumn() {
                        DisplayName = "completes per hour",
                        StandardColumnName = "CompletesPerLogOnHours"
                    },
                    new ProductivityReportTemplateColumnWithStatuses() {
                        DisplayName = "busy",
                        ExtendedStatuses = [(int)CallOutcome.Busy],
                        IsIncludeStatuses = true,
                        Visible = true
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "Break time paid",
                        StandardColumnName = "BreakHoursPaid"
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "Break time unpaid",
                        StandardColumnName = "BreakHoursUnpaid"
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "Display name",
                        StandardColumnName = "DisplayName"
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "First attribute name",
                        StandardColumnName = "Attribute1"
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "Second attribute name",
                        StandardColumnName = "Attribute2"
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "Third attribute name",
                        StandardColumnName = "Attribute3"
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "Fourth attribute name",
                        StandardColumnName = "Attribute4"
                    },
                    new ProductivityReportTemplateColumn() {
                        DisplayName = "Fifth attribute name",
                        StandardColumnName = "Attribute5"
                    },
                ]
            };
            timeRepresentationType = TimeRepresentationType.DateTimeString;

            var res = await Fixture.InterviewerProductivityReportTemplateService.Create(customTemplateModel);
            var templateJson = await res.Content.ReadAsStringAsync();
            var customTemplateId = JsonConvert.DeserializeObject<InterviewerProductivityReportTemplate>(templateJson).Id;
            
            //check call center, interviewerId, groupId filtering with not default template so dialer attempts are not included 
            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                CallCenterIds = [callCenter2Id]
            };

            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Single(activeSurveys);
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));

            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                InterviewerIds = [interviewerId3]
            };
            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Single(activeSurveys);
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));

            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                GroupIds = [groupId3]
            };
            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Single(activeSurveys);
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));

            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds
            });
            report = apiResponse.Content;

            var columns = report.Columns.ToArray();
            Assert.Equal("PersonId", columns[0].Id);
            Assert.Equal("user id", columns[0].Name);
            Assert.Equal("PersonName", columns[1].Id);
            Assert.Equal("user name", columns[1].Name);
            Assert.Equal("LogOnHours", columns[2].Id);
            Assert.Equal("log on time", columns[2].Name);
            Assert.Equal("ConnectedTime", columns[3].Id);
            Assert.Equal("connected time", columns[3].Name);
            Assert.Equal("WrapTime", columns[4].Id);
            Assert.Equal("wrap time", columns[4].Name);
            Assert.Equal("PreviewTime", columns[5].Id);
            Assert.Equal("preview time", columns[5].Name);
            Assert.Equal("InterviewTime", columns[6].Id);
            Assert.Equal("interview time", columns[6].Name);
            Assert.Equal("AverageDuration", columns[7].Id);
            Assert.Equal("average duration", columns[7].Name);
            Assert.Equal("DialingsPerLogOnHours", columns[8].Id);
            Assert.Equal("interviews per hour", columns[8].Name);
            Assert.Equal("CompletesPerLogOnHours", columns[9].Id);
            Assert.Equal("completes per hour", columns[9].Name);
            Assert.Equal("its_2", columns[10].Id);
            Assert.Equal("busy", columns[10].Name);
            Assert.Equal("BreakHoursPaid", columns[11].Id);
            Assert.Equal("Break time paid", columns[11].Name);
            Assert.Equal("BreakHoursUnpaid", columns[12].Id);
            Assert.Equal("Break time unpaid", columns[12].Name);
            Assert.Equal("DisplayName", columns[13].Id);
            Assert.Equal("Display name", columns[13].Name);
            Assert.Equal("Attribute1", columns[14].Id);
            Assert.Equal("First attribute name", columns[14].Name);
            Assert.Equal("Attribute2", columns[15].Id);
            Assert.Equal("Second attribute name", columns[15].Name);
            Assert.Equal("Attribute3", columns[16].Id);
            Assert.Equal("Third attribute name", columns[16].Name);
            Assert.Equal("Attribute4", columns[17].Id);
            Assert.Equal("Fourth attribute name", columns[17].Name);
            Assert.Equal("Attribute5", columns[18].Id);
            Assert.Equal("Fifth attribute name", columns[18].Name);
            
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            var previewTime1 = 4;
            var connectedTime1 = 8;
            var wrapTime1 = 12;

            var previewTime2 = 10;
            var connectedTime2 = 20;
            var wrapTime2 = 30;

            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(previewTime1, interviewer1["PreviewTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(connectedTime1, interviewer1["ConnectedTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(wrapTime1, interviewer1["WrapTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(interviewingTIme1, interviewer1["InterviewTime"], timeRepresentationType);
            Assert.Equal((double)interviews1 * 3600 / logonTIme1, (double)interviewer1["DialingsPerLogOnHours"], 0.00001);
            Assert.Equal((double)completes1 * 3600 / logonTIme1, (double)interviewer1["CompletesPerLogOnHours"], 0.00001);

            Assert.Equal(context.Persons["P2"].Data.Name, (string)interviewer2["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme2, interviewer2["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(previewTime2, interviewer2["PreviewTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(connectedTime2, interviewer2["ConnectedTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(wrapTime2, interviewer2["WrapTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(interviewingTIme2, interviewer2["InterviewTime"], timeRepresentationType);


            //test counting total values
            totalValues = report.TotalValues;

            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1 + logonTIme2, totalValues["LogOnHours"], timeRepresentationType);
            Assert.Equal(((double)(interviews1 + interviews2) * 3600 / (logonTIme1 + logonTIme2)).ToString("0.00"), totalValues["DialingsPerLogOnHours"]);
            Assert.Equal(((double)(completes1 + completes2) * 3600 / (logonTIme1 + logonTIme2)).ToString("0.00"), totalValues["CompletesPerLogOnHours"]);

            _timeRepresentationAssertion.AssertHoursEqual(previewTime1 + previewTime2, totalValues["PreviewTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(connectedTime1 + connectedTime2, totalValues["ConnectedTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(wrapTime1 + wrapTime2, totalValues["WrapTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(interviewingTIme1 + interviewingTIme2, totalValues["InterviewTime"], timeRepresentationType);
            _timeRepresentationAssertion.AssertMinutesEqual(completedDuration1 / (completes1 + completes2), totalValues["AverageDuration"], timeRepresentationType);


            //test filtering by start and end time
            startTime = start1.AddMinutes(-5);
            endTime = start1.AddMinutes(5);
            timeRepresentationType = TimeRepresentationType.Decimal;
            parameters = new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                StartTime = startTime,
                EndTime = endTime
            };
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);

            interviewingTIme1 = 10;
            waitingTIme1 = 10;
            reviewTime1 = 5;
            completes1 = 1;
            interviews1 = 1;
            completedDuration1 = 10;
            logonTIme1 = interviewingTIme1 + waitingTIme1 + reviewTime1 + paidBreakDuration1;
            workingTime1 = interviewingTIme1 + waitingTIme1 + reviewTime1;

            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme1, interviewer1["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakDuration1, interviewer1["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(0, interviewer1["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime1, interviewer1["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews1, Convert.ToInt32(interviewer1["DialingsCount"]));
            Assert.Equal(completes1, Convert.ToInt32(interviewer1["Completes"]));
            Assert.Equal((double)interviews1 * 3600 / workingTime1, (double)interviewer1["DialingsPerLogOnHours"], 0.001);
            Assert.Equal((double)completes1 * 3600 / workingTime1, (double)interviewer1["CompletesPerLogOnHours"], 0.001);
            Assert.Equal((double)interviews1 / completes1, (double)interviewer1["DialingsPerComplete"], 0.001);
            _timeRepresentationAssertion.AssertMinutesEqual((completedDuration1 / completes1), interviewer1["AverageDuration"], timeRepresentationType);


            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
            Assert.Single(activeSurveys);
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));


            //test filtering by shiftTime
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                ShiftStartTime = startTime,
                ShiftEndTime = endTime
            });
            report = apiResponse.Content;
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);

            paidBreakDuration1 = (5 - 2) * 60;
            logonTIme1 = interviewingTIme1 + waitingTIme1 + reviewTime1 + paidBreakDuration1;

            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTIme1, interviewer1["LogOnHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(waitingTIme1, interviewer1["WaitingHours"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(paidBreakDuration1, interviewer1["BreakHoursPaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(0, interviewer1["BreakHoursUnpaid"], timeRepresentationType);
            _timeRepresentationAssertion.AssertHoursEqual(reviewTime1, interviewer1["OpenEndReviewHours"], timeRepresentationType);
            Assert.Equal(interviews1, Convert.ToInt32(interviewer1["DialingsCount"]));
            Assert.Equal(completes1, Convert.ToInt32(interviewer1["Completes"]));
            Assert.Equal((double)interviews1 * 3600 / workingTime1, (double)interviewer1["DialingsPerLogOnHours"], 0.00001);
            Assert.Equal((double)completes1 * 3600 / workingTime1, (double)interviewer1["CompletesPerLogOnHours"], 0.00001);
            Assert.Equal((double)interviews1 / completes1, (double)interviewer1["DialingsPerComplete"], 0.00001);
            _timeRepresentationAssertion.AssertMinutesEqual(completedDuration1 / completes1, interviewer1["AverageDuration"], timeRepresentationType);


            activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                ShiftStartTime = start1.AddMinutes(-5),
                ShiftEndTime = start1.AddMinutes(5)
            });
            Assert.Single(activeSurveys);
            Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == projectId1));

            await TestFilteringBySurveyVariables(context, customTemplateId);

            timeRepresentationType = TimeRepresentationType.DateTimeString;
            //test showing zero values and not showing dialer 
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds,
                StartTime = startTime,
                EndTime = endTime
            });
            report = apiResponse.Content;
            Assert.Equal(2, report.Items.Count());
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            _timeRepresentationAssertion.AssertHoursEqual(0, interviewer2["LogOnHours"], timeRepresentationType);


            //test paging
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(1, 0, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds,
                StartTime = startTime,
                EndTime = endTime
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            Assert.Equal(2, report.TotalCount);
            items = report.Items.Select(x => x.Data);
            interviewer1 = items.Single();


            //test sorting
            var orderbyConnectedTime = "ConnectedTime";
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderbyConnectedTime, filter, new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds,
            });
            report = apiResponse.Content;
            Assert.Equal(2, report.Items.Count());
            Assert.Equal(interviewerId1, Convert.ToInt32(report.Items.ToArray()[0].Data["PersonId"]));
            Assert.Equal(interviewerId2, Convert.ToInt32(report.Items.ToArray()[1].Data["PersonId"]));

            orderbyConnectedTime = "ConnectedTime desc";
            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderbyConnectedTime, filter, new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds,
            });
            report = apiResponse.Content;
            Assert.Equal(2, report.Items.Count());
            Assert.Equal(interviewerId2, Convert.ToInt32(report.Items.ToArray()[0].Data["PersonId"]));
            Assert.Equal(interviewerId1, Convert.ToInt32(report.Items.ToArray()[1].Data["PersonId"]));


            apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(1, 1, orderby, filter, new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            Assert.Equal(2, report.TotalCount);
            items = report.Items.Select(x => x.Data);
            interviewer2 = items.Single();
            Assert.NotEqual(interviewer1["PersonId"], interviewer2["PersonId"]);

            //test excel export
            var response = await Fixture.InterviewerProductivityReportService.BuildReport(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var httpFileStream = await response.Content.ReadAsStreamAsync();

            var cells = ExcelFileReader.Read(httpFileStream);
            var interviewerDataRowIndex = 13;
            var surveyNamesIndex = 5;
            var interviewerIdsActual = new string[] { cells[interviewerDataRowIndex][0], cells[interviewerDataRowIndex + 1][0] }.OrderBy(x => x).ToArray();
            var interviewerNamesActual = new string[] { cells[interviewerDataRowIndex][1], cells[interviewerDataRowIndex + 1][1] }.OrderBy(x => x).ToArray();
            var interviewerIdsExpected = interviewerIds.OrderBy(x => x).Select(x => x.ToString()).ToArray();
            var interviewerNamesExpected = new string[] { context.Persons["P1"].Data.Name, context.Persons["P2"].Data.Name }.OrderBy(x => x).ToArray();

            Assert.Equal("Surveys:", cells[surveyNamesIndex][0]);
            Assert.Equal($"{context.Surveys["S1"].Data.Name}({context.Surveys["S1"].ProjectId}), {context.Surveys["S2"].Data.Name}({context.Surveys["S2"].ProjectId})", cells[surveyNamesIndex][1]);
            Assert.Equal(interviewerIdsExpected[0], interviewerIdsActual[0]);
            Assert.Equal(interviewerIdsExpected[1], interviewerIdsActual[1]);

            Assert.Equal(interviewerNamesExpected[0], interviewerNamesActual[0]);
            Assert.Equal(interviewerNamesExpected[1], interviewerNamesActual[1]);

            //test excel export splitted by surveys
            var surveyNamesExpected = new List<string>();
            surveyNamesExpected.Add($"{context.Surveys["S1"].Data.Name}({context.Surveys["S1"].ProjectId})");
            surveyNamesExpected.Add($"{context.Surveys["S2"].Data.Name}({context.Surveys["S2"].ProjectId})");

            response = await Fixture.InterviewerProductivityReportService.BuildReport(new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                SurveyIds = surveyIds,
                InterviewerIds = interviewerIds
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            httpFileStream = await response.Content.ReadAsStreamAsync();
            var fileStream = new MemoryStream();
            httpFileStream.CopyTo(fileStream);

            cells = ExcelFileReader.Read(fileStream, 0); //first survey
            interviewerDataRowIndex = 12;
            interviewerIdsActual = new string[] { cells[interviewerDataRowIndex][0], cells[interviewerDataRowIndex + 1][0] }.Order().ToArray();
            interviewerNamesActual = new string[] { cells[interviewerDataRowIndex][1], cells[interviewerDataRowIndex + 1][1] }.Order().ToArray();


            var surveyNamesActual = new List<string>();
            surveyNamesActual.Add(cells[5][1]);

            Assert.Equal(interviewerIdsExpected[0], interviewerIdsActual[0]);
            Assert.Equal(interviewerIdsExpected[1], interviewerIdsActual[1]);

            Assert.Equal(interviewerNamesExpected[0], interviewerNamesActual[0]);
            Assert.Equal(interviewerNamesExpected[1], interviewerNamesActual[1]);

            fileStream.Position = 0;
            cells = ExcelFileReader.Read(fileStream, 1); //second survey
            interviewerIdsActual = new string[] { cells[interviewerDataRowIndex][0], cells[interviewerDataRowIndex + 1][0] }.Order().ToArray();
            interviewerNamesActual = new string[] { cells[interviewerDataRowIndex][1], cells[interviewerDataRowIndex + 1][1] }.Order().ToArray();

            surveyNamesActual.Add(cells[5][1]);

            Assert.Equal(interviewerIdsExpected[0], interviewerIdsActual[0]);
            Assert.Equal(interviewerIdsExpected[1], interviewerIdsActual[1]);

            Assert.Equal(interviewerNamesExpected[0], interviewerNamesActual[0]);
            Assert.Equal(interviewerNamesExpected[1], interviewerNamesActual[1]);

            surveyNamesActual = surveyNamesActual.Order().ToList();
            surveyNamesExpected = surveyNamesExpected.Order().ToList();

            Assert.Equal(surveyNamesActual[0], surveyNamesExpected[0]);
            Assert.Equal(surveyNamesActual[1], surveyNamesExpected[1]);

            interviewingTIme1 = 30;
            waitingTIme1 = 35;
            reviewTime1 = 30;


            logonTIme1 = interviewingTIme1 + waitingTIme1 + reviewTime1;

            //check timeformat in excel report
            response = await Fixture.InterviewerProductivityReportService.BuildReport(new InterviewerProductivityReportParameters() {
                TemplateId = customTemplateId,
                InterviewerIds = [interviewerId1],
                SurveyIds = [projectId1]
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            httpFileStream = await response.Content.ReadAsStreamAsync();
            fileStream = new MemoryStream();
            httpFileStream.CopyTo(fileStream);

            cells = ExcelFileReader.Read(fileStream, 0);

            _timeRepresentationAssertion.AssertHoursEqual(logonTime1Ins1, cells[interviewerDataRowIndex][2], TimeRepresentationType.DateTimeString);

            response = await Fixture.InterviewerProductivityReportService.BuildReport(new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                InterviewerIds = [interviewerId1],
                SurveyIds = [projectId1]
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            httpFileStream = await response.Content.ReadAsStreamAsync();
            fileStream = new MemoryStream();
            httpFileStream.CopyTo(fileStream);

            cells = ExcelFileReader.Read(fileStream, 0);

            _timeRepresentationAssertion.AssertHoursEqual(logonTime1Ins1, cells[interviewerDataRowIndex + 1][2], TimeRepresentationType.Decimal);
        }
    }

    private async Task TestFilteringBySurveyVariables(TestContext context, int customTemplateId)
    {
        var timeRepresentationType = TimeRepresentationType.Decimal;
        var paidBreakDurationSeconds = 9 * 60;
        var unpaidBreakDurationSeconds = 5 * 60;

        var top = 10;
        var skip = 0;
        string orderby = null;
        string filter = null;

        var parameters = new InterviewerProductivityReportParameters()
        {
            TemplateId = 1,
            SurveyIds = [context.Surveys["S1"].ProjectId],
            SurveyVariables =
            [
                new SurveyVariable() { Name = "q1", Value = "1" },
                new SurveyVariable() { Name = "q2", Value = "2" }
            ]
        };
        var apiResponse =
            await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter, parameters);
        var report = apiResponse.Content;
        var items = report.Items.Select(x => x.Data);
        var interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == context.Persons["P1"].Id);
        var interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == context.Persons["P2"].Id);
        Assert.Null(interviewer2);
        Assert.Equal(2, Convert.ToInt32(interviewer1["DialingsCount"]));

        var activeSurveys = await Fixture.InterviewerProductivityReportService.GetActiveSurveys(parameters);
        Assert.Single(activeSurveys);
        Assert.NotNull(activeSurveys.SingleOrDefault(x => x.ProjectId == context.Surveys["S1"].ProjectId));


        apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter,
            new InterviewerProductivityReportParameters()
            {
                TemplateId = 1,
                SurveyIds = [context.Surveys["S1"].ProjectId],
                InterviewerIds = [context.Persons["P1"].Id, context.Persons["P2"].Id],
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
        report = apiResponse.Content;
        items = report.Items.Select(x => x.Data);
        interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == context.Persons["P1"].Id);
        interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == context.Persons["P2"].Id);
        Assert.Null(interviewer1); //hide empty value
        Assert.Equal(1, Convert.ToInt32(interviewer2["DialingsCount"]));
        _timeRepresentationAssertion.AssertHoursEqual(0, report.TotalValues["BreakHoursPaid"], timeRepresentationType);
        _timeRepresentationAssertion.AssertHoursEqual(0, report.TotalValues["BreakHoursUnpaid"],
            timeRepresentationType);

        timeRepresentationType = TimeRepresentationType.DateTimeString;

        apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter,
            new InterviewerProductivityReportParameters()
            {
                TemplateId = customTemplateId,
                SurveyIds = [context.Surveys["S1"].ProjectId],
                InterviewerIds = [context.Persons["P1"].Id, context.Persons["P2"].Id],
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
        report = apiResponse.Content;
        items = report.Items.Select(x => x.Data);
        interviewer1 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == context.Persons["P1"].Id);
        interviewer2 = items.SingleOrDefault(x => Convert.ToInt32(x["PersonId"]) == context.Persons["P2"].Id);
        Assert.NotNull(interviewer1); //not hide empty value
        Assert.NotNull(interviewer2);
        _timeRepresentationAssertion.AssertHoursEqual(0, interviewer1["ConnectedTime"], timeRepresentationType);
        _timeRepresentationAssertion.AssertHoursEqual(10, interviewer2["ConnectedTime"], timeRepresentationType);
        _timeRepresentationAssertion.AssertHoursEqual(paidBreakDurationSeconds, report.TotalValues["BreakHoursPaid"],
            timeRepresentationType);
        _timeRepresentationAssertion.AssertHoursEqual(unpaidBreakDurationSeconds,
            report.TotalValues["BreakHoursUnpaid"], timeRepresentationType);

        apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter,
            new InterviewerProductivityReportParameters()
            {
                TemplateId = 1,
                SurveyIds = [context.Surveys["S1"].ProjectId, context.Surveys["S2"].ProjectId],
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
        Assert.Equal(HttpStatusCode.BadRequest, apiResponse.StatusCode);
        Assert.Equal("\"survey variables filter is available only for one survey\"", apiResponse.Error.Content);

        apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter,
            new InterviewerProductivityReportParameters()
            {
                TemplateId = 1,
                SurveyIds = null,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
        Assert.Equal(HttpStatusCode.BadRequest, apiResponse.StatusCode);
        Assert.Equal("\"survey variables filter is available only for one survey\"", apiResponse.Error.Content);

        apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter,
            new InterviewerProductivityReportParameters()
            {
                TemplateId = 1,
                SurveyIds = [context.Surveys["S1"].ProjectId],
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q10", Value = "3" },
                    new SurveyVariable() { Name = "q3", Value = "abc'--" }
                ]
            });
        Assert.Equal(HttpStatusCode.BadRequest, apiResponse.StatusCode);
        Assert.Equal("\"survey variable 'q10' is not available for filtering\"", apiResponse.Error.Content);

        apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderby, filter,
            new InterviewerProductivityReportParameters()
            {
                TemplateId = 1,
                SurveyIds = [context.Surveys["S1"].ProjectId],
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q3", Value = "abc'" }
                ]
            });
        Assert.Equal(HttpStatusCode.OK, apiResponse.StatusCode);
    }

    [Fact]
    public async Task InterviewerProductivityReport_IncludeOpenEndReviewTimeInInterviewDurationEnabled_CorrectDataExpected()
    {
        var context = await new TestData {
            SystemSettings = {
                { "Console.IncludeOpenEndReviewTimeInInterviewDuration", true }
            },
            Surveys = [
                new Survey(survey1) {
                    Tag = "S1",
                    Name = "TestSurvey1",
                    Interviews = [
                        new Interview() { Tag = "S1.I1" },
                        new Interview() { Tag = "S1.I2" },
                        new Interview() { Tag = "S1.I3" }
                    ]
                },
                new Survey(survey2) {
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
            ]
        }.CreateAsync(Fixture);

        var surveyId1 = context.Surveys["S1"].SurveyId;
        var surveyId2 = context.Surveys["S2"].SurveyId;
        var projectId1 = context.Surveys["S1"].ProjectId;
        var projectId2 = context.Surveys["S2"].ProjectId;
        var interviewerId1 = context.Persons["P1"].Id;
        var interviewerId2 = context.Persons["P2"].Id;
        var surveyIds = new[] { projectId1, projectId2 };

        var start1 = DateTime.UtcNow;
        var start2 = start1.AddMinutes(20);
        var start3 = start1.AddMinutes(40);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewerId1, start1, 10, "1234567890", CallOutcome.Completed, 10, 5, 0, 0, 0);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Completed, 5, 5, 0, 0, 0);
        await _callHistoryQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10, 10, 0, 0, 0);

        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I1"].Id, interviewerId1, start2, 10, "1234567890", CallOutcome.Completed, 10, 10, 0, 0, 0);
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I2"].Id, interviewerId1, start2, 5, "12345678901", CallOutcome.Busy, 10, 10, 0, 0, 0);
        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I3"].Id, interviewerId2, start3, 20, "12345678901", CallOutcome.Busy, 10, 5, 0, 0, 0);

        await _callHistoryQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I4"].Id, 0, start3, 20, "12345678901", CallOutcome.Completed, 10, 0, 0, 0, 0); //dialer

        var user = await Fixture.CreateUserContextWithReportsAndCallCentersPermissions(context);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);
        await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user.UserName);

        var interviewingTime1 = 30;
        var interviewingTime2 = 40;
        var waitingTime1 = 35;
        var waitingTime2 = 20;
        var completes1 = 3;
        var completes2 = 0;
        var interviews1 = 4;
        var interviews2 = 2;
        var completedDuration1 = 25;
        var logonTime1 = interviewingTime1 + waitingTime1;
        var logonTime2 = interviewingTime2 + waitingTime2;

        using (Fixture.CreateScope(user))
        {
            // test counting interview duration and login time with including review time to interview duration
            int top = 10;
            int skip = 0;
            string orderBy = null;
            string filter = null;
            var apiResponse = await Fixture.InterviewerProductivityReportService.BuildReport(top, skip, orderBy, filter, new InterviewerProductivityReportParameters() {
                TemplateId = 1,
                SurveyIds = surveyIds
            });
            var report = apiResponse.Content;
            var items = report.Items.Select(x => x.Data).ToList();
            var interviewer1 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId1);
            var interviewer2 = items.Single(x => Convert.ToInt32(x["PersonId"]) == interviewerId2);

            var timeRepresentationType = TimeRepresentationType.Decimal;
            Assert.Equal(context.Persons["P1"].Data.Name, (string)interviewer1["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTime1, interviewer1["LogOnHours"], timeRepresentationType);
            Assert.Equal((double)interviews1 * 3600 / logonTime1, (double)interviewer1["DialingsPerLogOnHours"], 0.000001);
            Assert.Equal((double)completes1 * 3600 / logonTime1, (double)interviewer1["CompletesPerLogOnHours"], 0.000001);
            Assert.Equal((double)interviews1 / completes1, (double)interviewer1["DialingsPerComplete"], 0.000001);
            _timeRepresentationAssertion.AssertMinutesEqual(completedDuration1 / completes1, interviewer1["AverageDuration"], timeRepresentationType);

            Assert.Equal(context.Persons["P2"].Data.Name, (string)interviewer2["PersonName"]);
            _timeRepresentationAssertion.AssertHoursEqual(logonTime2, interviewer2["LogOnHours"], timeRepresentationType);
            Assert.Equal((double)interviews2 * 3600 / logonTime2, (double)interviewer2["DialingsPerLogOnHours"], 0.000001);
            Assert.Equal((double)completes2 * 3600 / logonTime2, (double)interviewer2["CompletesPerLogOnHours"], 0.000001);
            Assert.Equal(0, (double)interviewer2["DialingsPerComplete"], 0.000001);
            _timeRepresentationAssertion.AssertMinutesEqual(0, interviewer2["AverageDuration"], timeRepresentationType);
        }
    }
}
