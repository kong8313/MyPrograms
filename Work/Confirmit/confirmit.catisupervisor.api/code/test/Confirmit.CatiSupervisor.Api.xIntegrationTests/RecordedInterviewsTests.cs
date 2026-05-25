using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.Rest.Resource;
using Dapper;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using xRetry.v3;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class RecordedInterviewsTests : IntegrationTestBase<RecordedInterviewsFixture>, IClassFixture<RecordedInterviewsFixture>
    {
        private readonly UserSurveyPermissionsHelper _userPermissionsHelper;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private static SharedSurvey Survey = new SharedSurvey();

        public RecordedInterviewsTests(ITestOutputHelper outputHelper,
            RecordedInterviewsFixture fixture) : base(outputHelper, fixture)
        {
            _userPermissionsHelper = new UserSurveyPermissionsHelper();
            _sqlConnectionProvider = new SqlConnectionProvider();
        }

        [RetryFact]
        public async Task CreatingRecordedInterview_GettingInterviews_CorrectData()
        {
            // Arrange
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey) {
                        Tag = "S1"
                    }
                ],
                Persons =
                [
                    new Person(){
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);
            var interviewerId = context.Persons["P1"].Id;
            var interviewerName = context.Persons["P1"].Data.Name;
            var surveyName = context.Surveys["S1"].ProjectId;
            var surveyDescription = context.Surveys["S1"].Data.Name;
            var surveyId = context.Surveys["S1"].SurveyId;
            //add records
            var recordId1 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
            var recordId2 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
            var recordId3 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
            var recordId4 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);

            // Act Supervise user
            var user = await Fixture.CreateUserContextWithCatiSuperviseRecordedPermission(context);
            using (Fixture.CreateScope(user))
            {
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, user.UserName);

                int top = 1;
                int skip = 2;
                string orderBy = "Id desc";
                string filter = $"personLogin eq '{interviewerName}'";

                //w\o call center assignment the default callcenter is used
                var response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var json = await response.Content.ReadAsStringAsync();
                var records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);
                Assert.Equal(4, records.TotalCount);

                //with call center assignment
                await _userPermissionsHelper.CreateUserCallCenterAssignment(context.Company.Id, 1, user.UserName);
                response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                json = await response.Content.ReadAsStringAsync();
                records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);
                Assert.Equal(4, records.TotalCount);
                Assert.Single(records.Items);

                var record = records.Items.Single();
                Assert.Equal(surveyDescription, record.SurveyConfirmitName);
                Assert.Equal(surveyId, record.SurveySID);
                Assert.Equal(surveyName, record.SurveyName);
                Assert.Equal(recordId2, record.ID);
                Assert.Equal(interviewerId, record.PersonSID);
                Assert.Equal(interviewerName, record.PersonLogin);

                top = 10;
                skip = 0;
                orderBy = "Id";
                filter = $"Id gt {recordId1} and personLogin eq '{interviewerName}'";

                response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var json2 = await response.Content.ReadAsStringAsync();
                var records2 = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json2);
                Assert.Equal(3, records2.Items.Count());
                Assert.Equal(3, records2.TotalCount);

                var recordsList = records2.Items.ToList();
                Assert.Equal(recordId2, recordsList[0].ID);
                Assert.Equal(recordId3, recordsList[1].ID);
                Assert.Equal(recordId4, recordsList[2].ID);
            }

            // Act admin
            var admin = await Fixture.CreateUserContextWithCatiAdministratePermission(context);
            using (Fixture.CreateScope(admin))
            {
                var top = 10;
                var skip = 0;
                var orderBy = "Id";
                var filter = $"personLogin eq '{interviewerName}'";

                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, admin.UserName);
                var response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var json = await response.Content.ReadAsStringAsync();
                var records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);
                Assert.Equal(4, records.Items.Count());
                Assert.Equal(4, records.TotalCount);

                var recordsList = records.Items.ToList();
                Assert.Equal(recordId1, recordsList[0].ID);
                Assert.Equal(recordId2, recordsList[1].ID);
                Assert.Equal(recordId3, recordsList[2].ID);
                Assert.Equal(recordId4, recordsList[3].ID);
            }
        }

        [RetryFact]
        public async Task CreatingRecordedInterviews_GettingInterviewsForAllCallCenters_CorrectData()
        {
            // Arrange
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey) {
                        Tag = "S1"
                    }
                ],
                Persons =
                [
                    new Person(){
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var interviewerId = context.Persons["P1"].Id;
            var interviewerName = context.Persons["P1"].Data.Name;
            var surveyName = context.Surveys["S1"].ProjectId;
            var surveyDescription = context.Surveys["S1"].Data.Name;
            var surveyId = context.Surveys["S1"].SurveyId;

            var createdCallCenterId1 = 0;
            var createdCallCenterId2 = 0;

            var newCallCenter = new NewCallCenterModel()
            {
                Name = "TestCallCenter",
                Description = "Call center for test with HidePii",
                DialerId = 0,
                HidePii = true,
                LocalTimezoneId = 1
            };
            var newCallCenter2 = new NewCallCenterModel()
            {
                Name = "TestCallCenter2",
                Description = "Call center for test without HidePii",
                DialerId = 0,
                HidePii = false,
                LocalTimezoneId = 1
            };

            var catiAdmin = await Fixture.CreateAdminUserAsync();

            using (var scope = Fixture.CreateScope(catiAdmin))
            {
                var response = await Fixture.CallCentersClient.CreateCallCenter(newCallCenter);
                Assert.Equal(HttpStatusCode.Created, response.StatusCode);
                var createdCallCenter = response.Content;

                createdCallCenterId1 = createdCallCenter.Id;

                var response2 = await Fixture.CallCentersClient.CreateCallCenter(newCallCenter2);
                Assert.Equal(HttpStatusCode.Created, response2.StatusCode);
                var createdCallCenter2 = response2.Content;

                createdCallCenterId2 = createdCallCenter2.Id;

                var recordId1 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
                var recordId2 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
                var recordId3 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
                var recordId4 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);

                var recordId5 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId, callCenter: createdCallCenterId1);
                var recordId6 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId, callCenter: createdCallCenterId1);

                var recordId7 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId, callCenter: createdCallCenterId2);
                var recordId8 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId, callCenter: createdCallCenterId2);


                var top = 10;
                var skip = 0;
                var orderBy = "Id";
                var filter = $"personLogin eq '{interviewerName}'";

                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, catiAdmin.UserName);

                var recResponse = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);

                Assert.Equal(HttpStatusCode.OK, recResponse.StatusCode);

                var json = await recResponse.Content.ReadAsStringAsync();
                var records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);

                Assert.Equal(8, records.Items.Count());
                Assert.Equal(8, records.TotalCount);

                //var recordsList = records.Items.ToList();
                //Assert.Equal(recordId1, recordsList[0].ID);
                //Assert.Equal(recordId2, recordsList[1].ID);
                //Assert.Equal(recordId3, recordsList[2].ID);
                //Assert.Equal(recordId4, recordsList[3].ID);
            }

            // Act user with Supervise Recorded Permission
            //shoud show records only from assigned call center
            var user = await Fixture.CreateUserContextWithCatiSuperviseRecordedPermission(context);
            using (Fixture.CreateScope(user))
            {
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, user.UserName);

                int top = 1;
                int skip = 2;
                string orderBy = "Id desc";
                string filter = $"personLogin eq '{interviewerName}'";

                //w\o call center assignment the default call center is used
                var response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var json = await response.Content.ReadAsStringAsync();
                var records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);
                Assert.Equal(4, records.TotalCount);

                //with call center assignment
                await _userPermissionsHelper.CreateUserCallCenterAssignment(context.Company.Id, createdCallCenterId2, user.UserName);
                response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                json = await response.Content.ReadAsStringAsync();
                records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);
                Assert.Equal(2, records.TotalCount);
            }

            // Act user with Supervise Call centers Permission
            // shouldnt show any records because dont have SystemPermissions.SystemCatiSuperviseRecorded permition or admin ones 
            var user2 = await Fixture.CreateUserContextWithCatiSuperviseCallCentersPermission(context);
            using (Fixture.CreateScope(user2))
            {
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, user2.UserName);

                int top = 1;
                int skip = 2;
                string orderBy = "Id desc";
                string filter = $"personLogin eq '{interviewerName}'";

                //w\o call center assignment
                var response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

                //with call center assignment
                await _userPermissionsHelper.CreateUserCallCenterAssignment(context.Company.Id, createdCallCenterId2, user2.UserName);
                response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            }

            // Act user with Supervise Call centers Permission and Supervise Recorded Permission
            //should get records in all call centers where HiedPII is false
            var user3 = await Fixture.CreateUserContextWithCatiSuperviseRecordedAndCatiSuperviseCallCentersPermission(context);
            using (Fixture.CreateScope(user3))
            {
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, user3.UserName);

                int top = 1;
                int skip = 2;
                string orderBy = "Id desc";
                string filter = $"personLogin eq '{interviewerName}'";

                //w\o call center assignment
                var response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var json = await response.Content.ReadAsStringAsync();
                var records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);
                Assert.Equal(6, records.TotalCount);

                //with call center assignment
                await _userPermissionsHelper.CreateUserCallCenterAssignment(context.Company.Id, createdCallCenterId2, user3.UserName);
                response = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                json = await response.Content.ReadAsStringAsync();
                records = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json);
                Assert.Equal(6, records.TotalCount);
                Assert.Single(records.Items);
            }
        }

        [Fact]
        public async Task CreatingRecordedInterview_GettingInterviewEvents_CorrectData()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey) {
                        Tag = "S1"
                    }
                ],
                Persons =
                [
                    new Person(){
                        Tag = "P1"
                    }
                ]

            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);
            using (Fixture.CreateScope(user))
            {
                var surveyId = context.Surveys["S1"].SurveyId;
                var interviewerId = context.Persons["P1"].Id;
                var interviewerName = context.Persons["P1"].Data.Name;

                var recordId = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId, true);

                var result = await Fixture.RecordedInterviewsService.GetRecordedInterviewEvents(recordId);

                Assert.NotNull(result);
                Assert.Equal(interviewerName, result.InterviewerName);
                // Events are hardcoded for test
                Assert.Equal(11, result.MonitoringEvents.Length);
            }
        }

        [Fact]
        public async Task CreatingRecordedInterview_ChangeRetentionStatus_CorrectData()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1"
                    }
                ],
                Persons =
                [
                    new Person(){
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);
            using (Fixture.CreateScope(user))
            {
                var interviewerId = context.Persons["P1"].Id;
                var interviewerName = context.Persons["P1"].Data.Name;
                var surveyId = context.Surveys["S1"].SurveyId;

                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, user.UserName);

                var recordId = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
                var commentToAddToRecording = "Some comment";

                var oldRetainedNumber = await Fixture.RecordedInterviewsService.GetRetainedRecordedInterviewsNumber();
                var response = await Fixture.RecordedInterviewsService.ChangeRecordedInterviewRetentionStatus(recordId, new RetainedMonitoringRecordData() { Comment = commentToAddToRecording, IsMarkedForRetention = true });
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                var newRetainedNumber = await Fixture.RecordedInterviewsService.GetRetainedRecordedInterviewsNumber();
                Assert.Equal(oldRetainedNumber, newRetainedNumber - 1);
                int top = 5;
                int skip = 0;
                string orderBy = "Id desc";
                string filter = $"personLogin eq '{interviewerName}'";
                //Check we can mark the recording
                var recordingMarkedForRetention = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                var json = await recordingMarkedForRetention.Content.ReadAsStringAsync();
                var recording = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json)?.Items.ToList();
                Assert.NotNull(recording);
                Assert.Single(recording);
                Assert.True(recording[0].IsRetained);
                Assert.Equal(commentToAddToRecording, recording[0].Comment);
                //Check projectInfo is updated with special keyword
                var projectInfo = await Fixture.SurveyClient.GetSurveyInfo(context.Surveys["S1"].ProjectId, CancellationToken.None);
                Assert.Equal(GeneralConstants.KeywordSavedByCati, projectInfo.Keywords.FirstOrDefault());
                //Check we can unmark the recording
                await Fixture.RecordedInterviewsService.ChangeRecordedInterviewRetentionStatus(recordId, new RetainedMonitoringRecordData() { IsMarkedForRetention = false });
                var recordingUnmarkedForRetention = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                var json2 = await recordingUnmarkedForRetention.Content.ReadAsStringAsync();
                var recording2 = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json2)?.Items.ToList();
                Assert.NotNull(recording2);
                Assert.False(recording2[0].IsRetained);
                //Check special keyword also removed
                projectInfo = await Fixture.SurveyClient.GetSurveyInfo(context.Surveys["S1"].ProjectId, CancellationToken.None);
                Assert.Empty(projectInfo.Keywords);
            }
        }

        [Fact]
        public async Task ChangeRetentionStatusOfRecordNotExisting_NotFound()
        {
            var context = await new TestData().CreateAsync(Fixture);
            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);
            using (Fixture.CreateScope(user))
            {
                var commentToAddToRecording = "Some comment";
                var response = await Fixture.RecordedInterviewsService.ChangeRecordedInterviewRetentionStatus(99999999, new RetainedMonitoringRecordData() { Comment = commentToAddToRecording, IsMarkedForRetention = true });
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            }
        }

        [Fact]
        public async Task PersonDeleted_RecrodingStillExists_SurveyDeleted_RetainedRecordingDeleted()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1"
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

            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);
            using (Fixture.CreateScope(user))
            {
                var interviewerId = context.Persons["P1"].Id;
                var surveyId = context.Surveys["S1"].SurveyId;
                var surveyName = context.Surveys["S1"].ProjectId;
                var surveyDescr = context.Surveys["S1"].Data.Name;
                var interviewerName = context.Persons["P1"].Data.Name;

                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, user.UserName);

                var recordId =
                    await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
                var commentToAddToRecording = "Some comment";

                var response = await Fixture.RecordedInterviewsService.ChangeRecordedInterviewRetentionStatus(recordId,
                    new RetainedMonitoringRecordData()
                    { Comment = commentToAddToRecording, IsMarkedForRetention = true });
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                //Delete interviewer
                await DeletePerson(context.Company.Id, interviewerName);


                //Check recording still exists
                int top = 1;
                int skip = 0;
                string orderBy = "Id desc";
                string filter = $"surveySID eq {surveyId}";
                var recordingMarkedForRetention = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                var json = await recordingMarkedForRetention.Content.ReadAsStringAsync();
                var recording = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json)?.Items.ToList();
                Assert.NotNull(recording);
                Assert.True(recording[0].IsRetained);
                Assert.Equal(commentToAddToRecording, recording[0].Comment);
                Assert.Null(recording[0].PersonLogin);
                Assert.Equal(surveyName, recording[0].SurveyName);
                Assert.Equal(surveyDescr, recording[0].SurveyConfirmitName);

                await DeleteSurvey(context.Company.Id, surveyId);
                //Check recording deleted
                //Check unmarked recording is no longer available
                recordingMarkedForRetention = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                json = await recordingMarkedForRetention.Content.ReadAsStringAsync();
                recording = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json)?.Items.ToList();
                Assert.NotNull(recording);
                Assert.Empty(recording);
            }
        }

        [Fact]
        public async Task SurveyAndPersonPropertiesChanged_RecordingIsShownCorrectly()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1"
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

            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);
            using (Fixture.CreateScope(user))
            {
                var interviewerId = context.Persons["P1"].Id;
                var surveyId = context.Surveys["S1"].SurveyId;
                var surveyName = context.Surveys["S1"].ProjectId;
                var interviewerName = context.Persons["P1"].Data.Name;

                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, surveyId, user.UserName);

                var recordId =
                    await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, surveyId);
                var commentToAddToRecording = "Some comment";

                var response = await Fixture.RecordedInterviewsService.ChangeRecordedInterviewRetentionStatus(recordId,
                    new RetainedMonitoringRecordData()
                    { Comment = commentToAddToRecording, IsMarkedForRetention = true });
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var newSurveyDesc = "New description";
                var newPersonLogin = "NewLogin_" + interviewerName;
                //Change survey and interviewer properties
                await ChangeSurveyDescription(context.Company.Id, surveyId, newSurveyDesc);
                await ChangePersonLogin(context.Company.Id, interviewerName, newPersonLogin);


                //Check recording has updated fields
                int top = 1;
                int skip = 0;
                string orderBy = "Id desc";
                string filter = $"personLogin eq '{newPersonLogin}'";
                var recordingMarkedForRetention = await Fixture.RecordedInterviewsService.GetRecordedInterviews(top, skip, orderBy, filter);
                var json = await recordingMarkedForRetention.Content.ReadAsStringAsync();
                var recording = JsonConvert.DeserializeObject<ODataQueryResult<RecordedInterview>>(json)?.Items.ToList();
                Assert.NotNull(recording);
                Assert.True(recording[0].IsRetained);
                Assert.Equal(commentToAddToRecording, recording[0].Comment);
                Assert.Equal(newPersonLogin, recording[0].PersonLogin);
                Assert.Equal(surveyName, recording[0].SurveyName);
                Assert.Equal(newSurveyDesc, recording[0].SurveyConfirmitName);
            }
        }

        [Fact]
        public async Task CreatingRecordedInterview_GettingInterviewDeferredLaunchInfo_CorrectData()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey) {
                        Tag = "S1"
                    }
                ],
                Persons =
                [
                    new Person(){
                        Tag = "P1"
                    }
                ]

            }.CreateAsync(Fixture);
            var user = await Fixture.CreateUserContextWithCatiAdministratePermission(context);

            using (Fixture.CreateScope(user))
            {
                var survey = context.Surveys["S1"];
                var interviewerId = context.Persons["P1"].Id;

                var recordId = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, survey.SurveyId, true, 999);

                var launchInfoCollection = await Fixture.RecordedInterviewsService.GetDeferredRecordInfo(survey.ProjectId, 999, false, context.Company.Id, "q1");

                Assert.Single(launchInfoCollection);

                var launchInfo = launchInfoCollection.FirstOrDefault();

                Assert.NotNull(launchInfo);
                Assert.Equal(context.Company.Id, launchInfo.CompanyId);
                Assert.Null(launchInfo.EncryptedData);
                Assert.Equal(context.Persons["P1"].Data.Name, launchInfo.Interviewer);
                Assert.Equal(recordId, launchInfo.RecordId);
                Assert.False(launchInfo.HasAudio);
                Assert.Equal(new DateTime(2026, 1, 30).ToShortDateString(), launchInfo.FirstEvent.Date.ToShortDateString());
                Assert.Equal(new DateTime(2026, 1, 30).ToShortDateString(), launchInfo.LastEvent.Date.ToShortDateString());

                launchInfoCollection = await Fixture.RecordedInterviewsService.GetDeferredRecordInfo(survey.ProjectId, 999, true, context.Company.Id, "q1");

                Assert.Single(launchInfoCollection);

                launchInfo = launchInfoCollection.FirstOrDefault();
                Assert.NotNull(launchInfo);
                Assert.NotNull(launchInfo.EncryptedData);

                var data = Fixture.Decrypt(launchInfo.EncryptedData);
                
                var json = Encoding.UTF8.GetString(data);  
                var decryptedData = JsonConvert.DeserializeObject<MonitoringIdentityInfo>(json);
                
                Assert.Equal(launchInfo.ServerName, decryptedData.ServerName);
                Assert.Equal(launchInfo.CompanyId, decryptedData.CompanyId);
                Assert.Equal(LaunchFileType.DeferredMonitoring, decryptedData.LaunchType);
                Assert.Equal(recordId, decryptedData.RecordId);
                Assert.Equal(survey.ProjectId, decryptedData.SurveyId);
                Assert.Equal(interviewerId, decryptedData.InterviewerId);
                Assert.Equal(context.Persons["P1"].Data.Name, decryptedData.InterviewerName);

                var recordId2 = await Fixture.CreatePersonDeferredMonitoring(context.Company.Id, interviewerId, survey.SurveyId, true, 999);

                launchInfoCollection = await Fixture.RecordedInterviewsService.GetDeferredRecordInfo(survey.ProjectId, 999, true, context.Company.Id, "q1");

                Assert.Equal(2, launchInfoCollection.Count);
                Assert.Equal(recordId, launchInfoCollection[0].RecordId);
                Assert.Equal(recordId2, launchInfoCollection[1].RecordId);
            }
        }

        private async Task ChangePersonLogin(int companyId, string userName, string newPersonLogin)
        {
            var query = @"
                UPDATE BvPerson 
                SET Name = @NewPersonLogin
                WHERE Name = @UserName";
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new
            {
                UserName = userName,
                NewPersonLogin = newPersonLogin,
            });
        }

        private async Task ChangeSurveyDescription(int companyId, int surveyId, string newSurveyDesc)
        {
            var query = @"
                UPDATE BvSurvey 
                SET Description = @NewSurveyDesc
                WHERE SID = @SurveySID";
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new
            {
                SurveySID = surveyId,
                NewSurveyDesc = newSurveyDesc,
            });
        }

        private async Task DeleteSurvey(int companyId, int surveySID)
        {
            var query = @"
                DELETE FROM BvSurvey
                WHERE SID = @SurveySID";
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new
            {
                SurveySID = surveySID
            });
        }

        private async Task DeletePerson(int companyId, string userName)
        {
            var query = @"
                DELETE FROM BvPerson
                WHERE Name = @UserName";
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new
            {
                UserName = userName
            });
        }
    }
}
