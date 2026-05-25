using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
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
using xRetry.v3;
using Xunit;
using CallHistoryQueries = Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries.CallHistoryQueries;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

public class SurveyProductivityReportTests : IntegrationTestBase<SurveyProductivityReportFixture>, IClassFixture<SurveyProductivityReportFixture>
{
    private readonly UserSurveyPermissionsHelper _userPermissionsHelper;
    private readonly CallHistoryQueries _historyQueries;
    private readonly InterviewerQueries _interviewerQueries;

    public SurveyProductivityReportTests(ITestOutputHelper outputHelper, SurveyProductivityReportFixture fixture) : base(outputHelper, fixture)
    {
        _userPermissionsHelper = new UserSurveyPermissionsHelper();
        _historyQueries = new CallHistoryQueries();
        _interviewerQueries = new InterviewerQueries();
    }

    
    [RetryFact]
    public async Task SurveyProductivityReport_CorrectDataExpected()
    {
        var context = await new TestData {
            Surveys = [
                new Survey {
                    Tag = "S1",
                    Name = "TestSurvey1",
                    Interviews = [
                        new Interview { Tag = "S1.I1", Data = "q1=1,q2=2" },
                        new Interview { Tag = "S1.I2", Data = "q1=3,q2=2" },
                        new Interview { Tag = "S1.I3" }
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
                new Survey {
                    Tag = "S2",
                    Name = "TestSurvey2",
                    Interviews = [
                        new Interview { Tag = "S2.I1" }
                    ]
                }
            ],
            Persons = [
                new Person {
                    Tag = "P1",
                    MemberOfGroups = "PG1"
                },
                new Person {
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
        var interviewer1 = context.Persons["P1"];
        var interviewer2 = context.Persons["P2"];
        var interviewer3 = context.Persons["P3"];
        var interviewerIds = new[] { interviewer1, interviewer2, interviewer3 }.OrderBy(x => x.Id).ToArray();
        interviewer1 = interviewerIds[0];
        interviewer2 = interviewerIds[1];
        interviewer3 = interviewerIds[2];
        var interviewerId3 = interviewer3.Id;
        var groupId1 = context.PersonGroups["PG1"].Id;
        var groupId2 = context.PersonGroups["PG2"].Id;
        int defaultCallCenterId = context.CallCenter["CC.Default"].Id;
        int callCenter2Id = context.CallCenter["CC2"].Id;
            
        await _interviewerQueries.UpdateInterviewerCallCenter(context.Company.Id, interviewerId3, callCenter2Id);
        
        var user = await Fixture.CreateUserContextWithReportsAndCallCentersPermissions(context);
        using (var scope = Fixture.CreateScope(user))
        {
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user.UserName);
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user.UserName);

            var start1 = DateTime.UtcNow;
            var start2 = start1.AddMinutes(20);
            var start3 = start1.AddMinutes(40);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewer1.Id, start1, 10, "1234567890", CallOutcome.Completed, 10);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I2"].Id, interviewer1.Id, start2, 8, "1234567891", CallOutcome.Completed, 10);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewer1.Id, start3, 5, "12345678902", CallOutcome.Terminated, 5);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I1"].Id, interviewer2.Id, start1, 19, "12345678903", CallOutcome.Busy, 10);
            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I2"].Id, interviewer2.Id, start2, 5, "12345678904", CallOutcome.Busy, 10);
            
            await _historyQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I1"].Id, interviewer1.Id, start3, 20, "12345678905", CallOutcome.Busy, 10);
            await _historyQueries.Add(context.Company.Id, surveyId2, context.Interviews["S2.I1"].Id, interviewer2.Id, start3, 20, "12345678906", CallOutcome.Completed, 10); 

            await _historyQueries.Add(context.Company.Id, surveyId1, context.Interviews["S1.I3"].Id, interviewerId3, start3, 10, "1234567890", CallOutcome.Completed, 10, 5, 1, 2, 3, callCenterId: callCenter2Id);

            
            var timezoneService = scope.GetService<ITimezoneService>();
            var timezoneId = await timezoneService.GetDefaultCallCenterTimezoneId(context.Company.Id);
            start1 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start1);
            start2 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start2);
            start3 = await timezoneService.ConvertTimeFromUtc(context.Company.Id, timezoneId, start3);
            
            // Get all interviews for survey1 and both persons
            int top = 10;
            int skip = 0;
            string orderBy = "PersonId";
            string filter = null;
            var personIds = new[] { interviewer1.Id, interviewer2.Id };
            var allPersonIds = new[] { interviewer1.Id, interviewer2.Id, interviewerId3 };
            var startTimeForAllRecords = start1;
            var endTimeForAllRecords = start1.AddHours(1);

            var apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                InterviewerIds = personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords
            });
            var report = apiResponse.Content;

            Assert.Equal(context.Surveys["S1"].SurveyId, report.SurveyId);
            Assert.Equal(context.Surveys["S1"].ProjectId, report.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, report.SurveyName);
            Assert.Equal(5, report.TotalInterviewsCount);
            Assert.Equal(47, report.TotalInterviewingTime);
            Assert.Equal(2.5, report.AvgInterviewsCount);
            Assert.Equal(23, report.AvgInterviewingTime);
            Assert.Equal(2, report.Items.Count);
            Assert.Equal(2, report.TotalCount);
            
            var reportItem = report.Items.ToList().First(x => x.PersonId == interviewer1.Id); 
            Assert.Equal(3, reportItem.TotalInterviewCount);
            Assert.Equal(interviewer1.Data.Name, reportItem.PersonName);
            Assert.Equal(3, reportItem.InterviewCount);
            Assert.Equal(23, reportItem.InterviewTime);
            Assert.Equal(7, reportItem.AverageTime);
            Assert.Equal(2, reportItem.StateItems.Count);
            
            var stateItem = reportItem.StateItems.First(x => x.StateId.Value == 6);
            Assert.Equal("Terminated", stateItem.StateName);
            Assert.Equal(1, stateItem.InterviewCount);
            Assert.Equal(5, stateItem.InterviewTime);
            Assert.Equal(5, stateItem.AverageTime);
            
            stateItem = reportItem.StateItems.First(x => x.StateId.Value == 13);
            Assert.Equal("Completed", stateItem.StateName);
            Assert.Equal(2, stateItem.InterviewCount);
            Assert.Equal(18, stateItem.InterviewTime);
            Assert.Equal(9, stateItem.AverageTime);
            
            reportItem = report.Items.ToList().First(x => x.PersonId == interviewer2.Id);
            Assert.Equal(2, reportItem.TotalInterviewCount);
            Assert.Equal(2, reportItem.InterviewCount);
            Assert.Equal(24, reportItem.InterviewTime);
            Assert.Equal(12, reportItem.AverageTime);
            Assert.Equal(interviewer2.Data.Name, reportItem.PersonName);
            Assert.Single(reportItem.StateItems);
            Assert.Equal(2, reportItem.StateItems[0].StateId.Value);
            Assert.Equal("Busy", reportItem.StateItems[0].StateName);
            Assert.Equal(2, reportItem.StateItems[0].InterviewCount);
            Assert.Equal(24, reportItem.StateItems[0].InterviewTime);
            Assert.Equal(12, reportItem.StateItems[0].AverageTime);
            
            // Get interviews for survey1 and skip interviews for person1, specify only startTime
            top = 1;
            skip = 1;
            orderBy = "PersonId";

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                StartTime = startTimeForAllRecords
            });
            report = apiResponse.Content;

            Assert.Equal(context.Surveys["S1"].SurveyId, report.SurveyId);
            Assert.Equal(context.Surveys["S1"].ProjectId, report.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, report.SurveyName);
            Assert.Equal(6, report.TotalInterviewsCount);
            Assert.Equal(57, report.TotalInterviewingTime);
            Assert.Equal(6.0 / 3, report.AvgInterviewsCount);
            Assert.Equal(57 / 3, report.AvgInterviewingTime);
            Assert.Single(report.Items);
            Assert.Equal(3, report.TotalCount);
            
            reportItem = report.Items.ToList().First(x => x.PersonId == interviewer2.Id);
            Assert.Equal(2, reportItem.TotalInterviewCount);
            Assert.Equal(2, reportItem.InterviewCount);
            Assert.Equal(24, reportItem.InterviewTime);            
            Assert.Equal(12, reportItem.AverageTime);
            Assert.Equal(interviewer2.Data.Name, reportItem.PersonName);
            Assert.Single(reportItem.StateItems);
            Assert.Equal(2, reportItem.StateItems[0].StateId.Value);
            Assert.Equal("Busy", reportItem.StateItems[0].StateName);
            Assert.Equal(2, reportItem.StateItems[0].InterviewCount);
            Assert.Equal(24, reportItem.StateItems[0].InterviewTime);
            Assert.Equal(12, reportItem.StateItems[0].AverageTime);
            
            // Get interviews for survey1 and filter by person1. No start and end time are specified
            top = 10;
            skip = 0;
            filter = "PersonId eq " + interviewer1.Id;

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords
            });
            report = apiResponse.Content;

            Assert.Equal(context.Surveys["S1"].SurveyId, report.SurveyId);
            Assert.Equal(context.Surveys["S1"].ProjectId, report.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, report.SurveyName);
            Assert.Equal(6, report.TotalInterviewsCount);
            Assert.Equal(57, report.TotalInterviewingTime);
            Assert.Equal(2, report.AvgInterviewsCount);
            Assert.Equal(57/3, report.AvgInterviewingTime);
            Assert.Single(report.Items);
            Assert.Equal(3, report.TotalCount);
            
            reportItem = report.Items.ToList().First(x => x.PersonId == interviewer1.Id);
            Assert.Equal(3, reportItem.TotalInterviewCount);
            Assert.Equal(3, reportItem.InterviewCount);
            Assert.Equal(23, reportItem.InterviewTime);
            Assert.Equal(7, reportItem.AverageTime);
            Assert.Equal(interviewer1.Data.Name, reportItem.PersonName);
            Assert.Equal(2, reportItem.StateItems.Count);
            
            stateItem = reportItem.StateItems.First(x => x.StateId.Value == 6);
            Assert.Equal("Terminated", stateItem.StateName);
            Assert.Equal(1, stateItem.InterviewCount);
            Assert.Equal(5, stateItem.InterviewTime);
            Assert.Equal(5, stateItem.AverageTime);
            
            stateItem = reportItem.StateItems.First(x => x.StateId.Value == 13);
            Assert.Equal("Completed", stateItem.StateName);
            Assert.Equal(2, stateItem.InterviewCount);
            Assert.Equal(18, stateItem.InterviewTime);
            Assert.Equal(9, stateItem.AverageTime);

            // Get interviews for survey1 and for person2 and do not specify start time
            personIds = new[] { interviewer2.Id };
            filter = null;
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                InterviewerIds = personIds,
                EndTime = endTimeForAllRecords
            });
            report = apiResponse.Content;

            Assert.Equal(context.Surveys["S1"].SurveyId, report.SurveyId);
            Assert.Equal(context.Surveys["S1"].ProjectId, report.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, report.SurveyName);
            Assert.Equal(2, report.TotalInterviewsCount);
            Assert.Equal(24, report.TotalInterviewingTime);
            Assert.Equal(2, report.AvgInterviewsCount);
            Assert.Equal(24, report.AvgInterviewingTime);
            Assert.Single(report.Items);
            Assert.Equal(1, report.TotalCount);
            
            reportItem = report.Items.ToList().First(x => x.PersonId == interviewer2.Id);
            Assert.Equal(2, reportItem.TotalInterviewCount);
            Assert.Equal(2, reportItem.InterviewCount);
            Assert.Equal(24, reportItem.InterviewTime);
            Assert.Equal(12, reportItem.AverageTime);
            Assert.Equal(interviewer2.Data.Name, reportItem.PersonName);
            Assert.Single(reportItem.StateItems);
            Assert.Equal(2, reportItem.StateItems[0].StateId.Value);
            Assert.Equal("Busy", reportItem.StateItems[0].StateName);
            Assert.Equal(2, reportItem.StateItems[0].InterviewCount);
            Assert.Equal(24, reportItem.StateItems[0].InterviewTime);
            Assert.Equal(12, reportItem.StateItems[0].AverageTime);
            
            // Get interviews for survey1 and started at startTime1
            orderBy = "PersonId";
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                StartTime = startTimeForAllRecords,
                EndTime = start2.AddMinutes(-1)
            });
            report = apiResponse.Content;

            Assert.Equal(context.Surveys["S1"].SurveyId, report.SurveyId);
            Assert.Equal(context.Surveys["S1"].ProjectId, report.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, report.SurveyName);
            Assert.Equal(2, report.TotalInterviewsCount);
            Assert.Equal(29, report.TotalInterviewingTime);
            Assert.Equal(1, report.AvgInterviewsCount);
            Assert.Equal(14, report.AvgInterviewingTime);
            Assert.Equal(2, report.Items.Count);
            Assert.Equal(2, report.TotalCount);
            
            reportItem = report.Items.ToList().First(x => x.PersonId == interviewer1.Id);
            Assert.Equal(1, reportItem.TotalInterviewCount);
            Assert.Equal(1, reportItem.InterviewCount);
            Assert.Equal(10, reportItem.InterviewTime);
            Assert.Equal(10, reportItem.AverageTime);
            Assert.Equal(interviewer1.Data.Name, reportItem.PersonName);
            Assert.Single(reportItem.StateItems);
            Assert.Equal(13, reportItem.StateItems[0].StateId.Value);
            Assert.Equal("Completed", reportItem.StateItems[0].StateName);
            Assert.Equal(1, reportItem.StateItems[0].InterviewCount);
            Assert.Equal(10, reportItem.StateItems[0].InterviewTime);
            Assert.Equal(10, reportItem.StateItems[0].AverageTime);
            
            reportItem = report.Items.ToList().First(x => x.PersonId == interviewer2.Id);
            Assert.Equal(1, reportItem.TotalInterviewCount);
            Assert.Equal(1, reportItem.InterviewCount);
            Assert.Equal(19, reportItem.InterviewTime);
            Assert.Equal(19, reportItem.AverageTime);
            Assert.Equal(interviewer2.Data.Name, reportItem.PersonName);
            Assert.Single(reportItem.StateItems);
            Assert.Equal(2, reportItem.StateItems[0].StateId.Value);
            Assert.Equal("Busy", reportItem.StateItems[0].StateName);
            Assert.Equal(1, reportItem.StateItems[0].InterviewCount);
            Assert.Equal(19, reportItem.StateItems[0].InterviewTime);
            Assert.Equal(19, reportItem.StateItems[0].AverageTime);
            
            //check filtering by callcenters
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = [defaultCallCenterId]
            });
            report = apiResponse.Content;

            Assert.Equal(2, report.Items.Count);
            Assert.Equal(2, report.TotalCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = [callCenter2Id]
            });
            report = apiResponse.Content;

            Assert.Single(report.Items);
            Assert.Equal(1, report.TotalCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = [callCenter2Id, defaultCallCenterId]
            });
            report = apiResponse.Content;

            Assert.Equal(3, report.Items.Count);
            Assert.Equal(3, report.TotalCount);
            
            //check filtering by survey variables
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                InterviewerIds = personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "1" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            Assert.Equal(1, report.TotalCount);
            reportItem = report.Items.ToList()[0];
            Assert.Equal(1, reportItem.TotalInterviewCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                InterviewerIds = personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q2", Value = "2" }
                ]
            });
            report = apiResponse.Content;
            Assert.Single(report.Items);
            reportItem = report.Items.ToList()[0];
            Assert.Equal(1, reportItem.TotalInterviewCount);
            
            var responseMessage = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                InterviewerIds = personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q10", Value = "3" },
                    new SurveyVariable() { Name = "q3", Value = "abc'" }
                ]
            });
            Assert.Equal(HttpStatusCode.BadRequest, responseMessage.StatusCode);
            Assert.Equal("\"survey variable 'q10' is not available for filtering\"", responseMessage.Error.Content);
            
            responseMessage = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                InterviewerIds = personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "q1", Value = "3" },
                    new SurveyVariable() { Name = "q3", Value = "abc'" }
                ]
            });
            Assert.Equal(HttpStatusCode.OK, responseMessage.StatusCode);
            
            responseMessage = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                InterviewerIds = personIds,
                StartTime = startTimeForAllRecords,
                EndTime = endTimeForAllRecords,
                SurveyVariables =
                [
                    new SurveyVariable() { Name = "TimezoneID", Value = "1" }
                ]
            });
            Assert.Equal(HttpStatusCode.OK, responseMessage.StatusCode);

            var response = await Fixture.ReportService.BuildExcelReport(new SurveyProductivityReportExcelParameters() {
                SurveyIds = new[] { projectId1, projectId2 }
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var fileStream = await response.Content.ReadAsStreamAsync();

            //first survey data check
            var cells = ExcelFileReader.Read(fileStream, 0);


            Assert.Equal("Survey Productivity", cells[0][0]);//report heading
            Assert.Equal($"{context.Surveys["S1"].Data.Name}({context.Surveys["S1"].Data.ProjectId})", cells[4][1]);//survey name
            var dataTableRowNumber = 11;
            Assert.Equal("2", cells[dataTableRowNumber][3]);//average attempts for survey
            Assert.Equal("00:00:19", cells[dataTableRowNumber][4]);//average time for survey
            dataTableRowNumber++;
            Assert.Equal("6", cells[dataTableRowNumber][3]);//total for survey
            Assert.Equal("00:00:57", cells[dataTableRowNumber][4]);//total time survey
            
            //1 interviewer data
            dataTableRowNumber++;
            Assert.Equal(interviewer1.Id.ToString(), cells[dataTableRowNumber][0]);
            Assert.Equal(interviewer1.Data.Name, cells[dataTableRowNumber][1]);
            Assert.Equal(3.ToString(), cells[dataTableRowNumber][2]);//attempts number
            Assert.Equal("00:00:23", cells[dataTableRowNumber][3]);//total interviewing time
            Assert.Equal("00:00:07", cells[dataTableRowNumber][4]);//average interviewing time
            
            dataTableRowNumber++;
            Assert.Equal("Terminated", cells[dataTableRowNumber][0]);//status name
            Assert.Equal(1.ToString(), cells[dataTableRowNumber][1]);//attempts number
            Assert.Equal("00:00:05", cells[dataTableRowNumber][2]);//total interviewing time
            Assert.Equal("00:00:05", cells[dataTableRowNumber][3]);//average interviewing time
            
            dataTableRowNumber++;
            Assert.Equal("Completed", cells[dataTableRowNumber][0]);//status name
            Assert.Equal(2.ToString(), cells[dataTableRowNumber][1]);//attempts number
            Assert.Equal("00:00:18", cells[dataTableRowNumber][2]);//total interviewing time
            Assert.Equal("00:00:09", cells[dataTableRowNumber][3]);//average interviewing time
            
            //2 interviewer data
            dataTableRowNumber++;
            Assert.Equal(interviewer2.Id.ToString(), cells[dataTableRowNumber][0]);
            Assert.Equal(interviewer2.Data.Name, cells[dataTableRowNumber][1]);
            Assert.Equal(2.ToString(), cells[dataTableRowNumber][2]);//attempts number
            Assert.Equal("00:00:24", cells[dataTableRowNumber][3]);//total interviewing time
            Assert.Equal("00:00:12", cells[dataTableRowNumber][4]);//average interviewing time
            
            dataTableRowNumber++;
            Assert.Equal("Busy", cells[dataTableRowNumber][0]);//status name
            Assert.Equal(2.ToString(), cells[dataTableRowNumber][1]);//attempts number
            Assert.Equal("00:00:24", cells[dataTableRowNumber][2]);//total interviewing time
            Assert.Equal("00:00:12", cells[dataTableRowNumber][3]);//average interviewing time
            
            //second survey data check
            response = await Fixture.ReportService.BuildExcelReport(new SurveyProductivityReportExcelParameters() {
                SurveyIds = new[] { projectId1, projectId2 }
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            fileStream = await response.Content.ReadAsStreamAsync();
            cells = ExcelFileReader.Read(fileStream, 1);
    
            Assert.Equal("Survey Productivity", cells[0][0]);//report heading
            Assert.Equal($"{context.Surveys["S2"].Data.Name}({context.Surveys["S2"].Data.ProjectId})", cells[4][1]);//survey name

            dataTableRowNumber = 11;
            Assert.Equal("1", cells[dataTableRowNumber][3]);//average attempts for survey
            Assert.Equal("00:00:20", cells[dataTableRowNumber][4]);//average time for survey
            dataTableRowNumber++;
            Assert.Equal("2", cells[dataTableRowNumber][3]);//total for survey
            Assert.Equal("00:00:40", cells[dataTableRowNumber][4]);//total time survey


            var surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                InterviewerIds = personIds
            });

            Assert.Equal(2, surveys.Count());
            var survey2 = surveys.ToArray()[0];//surveys are ordered by the latest interview time desc
            var survey1 = surveys.ToArray()[1];

            Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
            Assert.Equal(context.Surveys["S2"].ProjectId, survey2.ProjectId);
            Assert.Equal(context.Surveys["S2"].Data.Name, survey2.Name);
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                InterviewerIds = personIds,
                StartTime = start1,
                EndTime = start1.AddMinutes(10)
            });
            Assert.Single(surveys);
            survey1 = surveys.ToArray()[0];
            Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
            
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                InterviewerIds = personIds,
                StartTime = start3,
                EndTime = start3.AddMinutes(10)
            });
            Assert.Single(surveys);
            survey2 = surveys.ToArray()[0];
            Assert.Equal(context.Surveys["S2"].ProjectId, survey2.ProjectId);
            Assert.Equal(context.Surveys["S2"].Data.Name, survey2.Name);

            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1],
                InterviewerIds = personIds
            });
            Assert.Single(surveys);
            survey1 = surveys.ToArray()[0];
            Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
            
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                InterviewerIds = personIds,
                ShiftStartTime = start1.AddMinutes(-10),
                ShiftEndTime = start1.AddHours(1)
            });
            Assert.Equal(2, surveys.Count());
            survey2 = surveys.ToArray()[0];
            survey1 = surveys.ToArray()[1];
            
            Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
            
            Assert.Equal(context.Surveys["S2"].ProjectId, survey2.ProjectId);
            Assert.Equal(context.Surveys["S2"].Data.Name, survey2.Name);
            
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                InterviewerIds = personIds,
                ShiftStartTime = start1.AddMinutes(-10),
                ShiftEndTime = start1.AddMinutes(20)
            });
            Assert.Single(surveys);
            survey1 = surveys.ToArray()[0];
            
            Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
            
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                InterviewerIds = personIds,
                ShiftStartTime =  start1.AddMinutes(20),
                ShiftEndTime = start1.AddMinutes(-10)
            });
            Assert.Equal(2, surveys.Count());
            survey2 = surveys.ToArray()[0];
            survey1 = surveys.ToArray()[1];
            
            Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
            
            Assert.Equal(context.Surveys["S2"].ProjectId, survey2.ProjectId);
            Assert.Equal(context.Surveys["S2"].Data.Name, survey2.Name);
            
            //filtering active surveys by callcenter
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1, projectId2],
                CallCenterIds = [defaultCallCenterId]
            });
            Assert.Equal(2, surveys.Count());
            
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1, projectId2],
                CallCenterIds = [callCenter2Id]
            });
            Assert.Single(surveys);
            survey1 = surveys.ToArray()[0];
            Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
            Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
            
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1, projectId2],
                CallCenterIds = [defaultCallCenterId, callCenter2Id]
            });
            Assert.Equal(2, surveys.Count());
        }
        
        //check filtering by callcenters does not work for user without supervise callcenters permission
        var user2 = await Fixture.CreateUserContextWithReportsPermission(context);
        using (var scope = Fixture.CreateScope(user2))
        {
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId1, user2.UserName);
            await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId2, user2.UserName);
            
            int top = 10;
            int skip = 0;
            string orderBy = "PersonId";
            string filter = null;
            
            var apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = [defaultCallCenterId]
            });
            var report = apiResponse.Content;

            Assert.Equal(2, report.Items.Count);
            Assert.Equal(2, report.TotalCount);

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = [callCenter2Id],
            });
            report = apiResponse.Content;

            Assert.Empty(report.Items);
            Assert.Equal(0, report.TotalCount);

            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = [callCenter2Id, defaultCallCenterId]
            });
            report = apiResponse.Content;

            Assert.Equal(2, report.Items.Count);
            Assert.Equal(2, report.TotalCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = []
            });
            report = apiResponse.Content;

            Assert.Equal(2, report.Items.Count);
            Assert.Equal(2, report.TotalCount);
            
            apiResponse = await Fixture.ReportService.BuildReport(top, skip, orderBy, filter, new SurveyProductivityReportParameters() {
                SurveyId = projectId1,
                CallCenterIds = null
            });
            report = apiResponse.Content;

            Assert.Equal(2, report.Items.Count);
            Assert.Equal(2, report.TotalCount);
            
            var surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1, projectId2],
                CallCenterIds = [defaultCallCenterId]
            });
            Assert.Equal(2, surveys.Count());
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1, projectId2],
                CallCenterIds = null
            });
            Assert.Equal(2, surveys.Count());

            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1, projectId2],
                CallCenterIds = []
            });
            Assert.Equal(2, surveys.Count());
            
            surveys = await Fixture.ReportService.GetActiveSurveys(new SurveyProductivityActiveSurveysParameters() {
                SurveyIds = [projectId1, projectId2],
                CallCenterIds = [callCenter2Id]
            });
            Assert.Empty(surveys);
        }
    }
}
