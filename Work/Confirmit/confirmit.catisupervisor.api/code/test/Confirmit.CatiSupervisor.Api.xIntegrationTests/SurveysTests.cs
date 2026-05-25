using System;
using System.Collections.Generic;
using System.Data;
using AuthoringService;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Management.Sdk;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using Call = Confirmit.NetCore.Cati.TestFramework.Data.Call;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class SurveysTests : IntegrationTestBase<SurveysFixture>, IClassFixture<SurveysFixture>
    {
        private readonly UserSurveyPermissionsHelper _userPermissionsHelper = new();
        private readonly ISqlConnectionProvider _sqlConnectionProvider = new SqlConnectionProvider();
        private readonly BBCCQueries _bbccQueries = new();

        public SurveysTests(ITestOutputHelper outputHelper, SurveysFixture fixture) : base(outputHelper, fixture)
        {
        }

        private static SharedSurvey Survey1 = new SharedSurvey() { DialingMode = DialingMode.Automatic }; //closed
        private static SharedSurvey Survey2 = new SharedSurvey() { DialingMode = DialingMode.Manual };
        private static SharedSurvey Survey3 = new SharedSurvey() { DialingMode = DialingMode.Predictive };
        private static SharedSurvey Survey4 = new SharedSurvey() { DialingMode = DialingMode.Preview }; //closed
        private static SharedSurvey Survey5 = new SharedSurvey();

        [Fact]
        public async Task CreatingSurveys_GettingSurveysList_CorrectDataExpected()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = false,
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S1.I2", Call = new Call() { State = CallState.Scheduled } },
                            new Interview() { Tag = "S1.I3", Call = new Call() { State = CallState.Scheduled } }
                        ]
                    },
                    new Survey(Survey2) {
                        Tag = "S2",
                        Open = true,
                        Interviews =
                        [
                            new Interview() { Tag = "S2.I3", Call = new Call() { State = CallState.Scheduled } }
                        ]
                    },
                    new Survey(Survey3) {
                        Tag = "S3",
                        Open = true,
                        Interviews =
                        [
                            new Interview() { Tag = "S3.I1", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S3.I2", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S3.I3", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S3.I3", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } }
                        ]
                    },
                    new Survey(Survey4) {
                        Tag = "S4",
                        Open = false,
                        Interviews =
                        [
                            new Interview() { Tag = "S4.I1", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S4.I1", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } }
                        ]
                    },
                    new Survey(Survey5) {
                        Tag = "S5"
                    }
                ]
            }.CreateAsync(Fixture);

            var catiProjectAdministrate = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiProjectAdministrate], context);
            using (var scope = Fixture.CreateScope(catiProjectAdministrate))
            {
                await Fixture.ConfigurationService.Get(true);

                int top = 10;
                int skip = 0;
                string orderBy = "id";
                string filter = null;

                var odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);
                Assert.True(odataResult.TotalCount >= 5, $"Total count is {odataResult.TotalCount} but expected more then 4");
                
                var patchSurvey = new PatchSurvey() { SurveyTarget = 123};
                var res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);
                
                filter = $"id eq {context.Surveys["S1"].SurveyId}";
                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);
                Assert.Equal(123, odataResult.Items.Single(x => x.ProjectId == context.Surveys["S1"].ProjectId).Target);
            }
            
            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            using (Fixture.CreateScope(user))
            {
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S1"].SurveyId, user.UserName);
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S2"].SurveyId, user.UserName);
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S3"].SurveyId, user.UserName);
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S4"].SurveyId, user.UserName);
                //do not set permission for S5 to check permission works

                await Fixture.RunBvSampleStatusSummaryDelta(context.Company.Id);
                await Fixture.RunBvSpSvyScheduleRuntimeStatistics_ProcessDelta(context.Company.Id);
                await Fixture.RunBvSpAggregateSurveyProcessDelta(context.Company.Id);
                await Fixture.RunBvSpAlert_RecalculateAll(context.Company.Id);

                int top = 2;
                int skip = 1;
                string orderBy = "name desc";
                string filter = null;

                var odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);
                Assert.Equal(4, odataResult.TotalCount);

                var surveys = odataResult.Items.ToArray();
                Assert.Equal(2, surveys.Length);

                var survey1 = surveys[0];
                var survey2 = surveys[1];

                Assert.Equal(context.Surveys["S3"].Data.Name, survey1.Name);
                Assert.Equal(context.Surveys["S3"].SurveyId, survey1.Id);
                Assert.Equal(context.Surveys["S3"].ProjectId, survey1.ProjectId);
                Assert.Equal("Default Schedule", survey1.ScheduleName);
                Assert.Equal("Default group", survey1.ExtendedStatusListName);
                Assert.Equal((int)DialMode.Predictive, survey1.DialMode);
                Assert.Equal((int)Domain.Models.Api.Survey.SurveyState.Open, survey1.State);
                Assert.Equal(4, survey1.TotalSampleSize);
                Assert.Equal(0, survey1.ScheduledInterviewsCount);
                Assert.Equal(0, survey1.FreshSampleInterviewsCount);
                Assert.Equal(0, survey1.ActiveInterviewsCount);
                Assert.Equal(4, survey1.CompletedInterviewsCount);
                Assert.Null(survey1.Target);

                Assert.Equal(context.Surveys["S2"].Data.Name, survey2.Name);
                Assert.Equal(context.Surveys["S2"].SurveyId, survey2.Id);
                Assert.Equal(context.Surveys["S2"].ProjectId, survey2.ProjectId);
                Assert.Equal("Default Schedule", survey2.ScheduleName);
                Assert.Equal("Default group", survey2.ExtendedStatusListName);
                Assert.Equal((int)DialMode.Manual, survey2.DialMode);
                Assert.Equal((int)Domain.Models.Api.Survey.SurveyState.Open, survey2.State);
                Assert.Equal(1, survey2.TotalSampleSize);
                Assert.Equal(1, survey2.ScheduledInterviewsCount);
                Assert.Equal(1, survey2.FreshSampleInterviewsCount);
                Assert.Equal(0, survey2.ActiveInterviewsCount);
                Assert.Equal(0, survey2.CompletedInterviewsCount);

                top = 10;
                skip = 0;

                orderBy = "id";
                filter = $"id eq {context.Surveys["S1"].SurveyId}";

                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);
                Assert.Equal(1, odataResult.TotalCount);
                Assert.Single(odataResult.Items);

                Assert.Equal(context.Surveys["S1"].SurveyId, odataResult.Items.Single().Id);


                orderBy = "projectId";
                filter = $"projectId eq '{context.Surveys["S4"].ProjectId}'";

                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);
                Assert.Equal(1, odataResult.TotalCount);
                Assert.Single(odataResult.Items);

                Assert.Equal(context.Surveys["S4"].ProjectId, odataResult.Items.Single().ProjectId);


                orderBy = "scheduledInterviewsCount";
                filter = $"scheduledInterviewsCount gt 0";

                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);

                Assert.Equal(2, odataResult.TotalCount);

                survey1 = odataResult.Items.ToArray()[0];
                survey2 = odataResult.Items.ToArray()[1];

                Assert.Equal(context.Surveys["S2"].SurveyId, survey1.Id);
                Assert.Equal(context.Surveys["S1"].SurveyId, survey2.Id);


                orderBy = "completedInterviewsCount";
                filter = $"completedInterviewsCount le 2";

                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);

                Assert.Equal(3, odataResult.TotalCount);

                survey1 = odataResult.Items.ToArray()[0];
                survey2 = odataResult.Items.ToArray()[1];
                var survey3 = odataResult.Items.ToArray()[2];

                Assert.Equal(context.Surveys["S2"].SurveyId, survey1.Id);
                Assert.Equal(context.Surveys["S1"].SurveyId, survey2.Id);
                Assert.Equal(context.Surveys["S4"].SurveyId, survey3.Id);


                orderBy = "totalSampleSize desc";
                filter = $"totalSampleSize gt 2";

                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);

                Assert.Equal(2, odataResult.TotalCount);

                survey1 = odataResult.Items.ToArray()[0];
                survey2 = odataResult.Items.ToArray()[1];

                Assert.Equal(context.Surveys["S3"].SurveyId, survey1.Id);
                Assert.Equal(context.Surveys["S1"].SurveyId, survey2.Id);

                orderBy = "dialMode";
                filter = $"dialMode eq 3";

                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);

                Assert.Equal(1, odataResult.TotalCount);

                survey1 = odataResult.Items.ToArray()[0];

                Assert.Equal(context.Surveys["S1"].SurveyId, survey1.Id);

                orderBy = "dialMode";
                filter = $"state eq 0";

                odataResult = await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter);

                Assert.Equal(2, odataResult.TotalCount);

                survey1 = odataResult.Items.ToArray()[0];
                survey2 = odataResult.Items.ToArray()[1];

                Assert.Equal(context.Surveys["S4"].SurveyId, survey1.Id);
                Assert.Equal(context.Surveys["S1"].SurveyId, survey2.Id);
            }
        }
        
        
        [Fact]
        public async Task CreatingSurveys_GettingSurveysById_CorrectResentSurveysExpected()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = false
                    },
                    new Survey(Survey2) {
                        Tag = "S2",
                        Open = true
                    },
                    new Survey(Survey3) {
                        Tag = "S3",
                        Open = true
                    },
                    new Survey(Survey4) {
                        Tag = "S4",
                        Open = false
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await Fixture.AssignPermissions(context.Surveys["S2"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await Fixture.AssignPermissions(context.Surveys["S3"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await Fixture.AssignPermissions(context.Surveys["S4"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            using (Fixture.CreateScope(user))
            {
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S1"].SurveyId, user.UserName);
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S2"].SurveyId, user.UserName);
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S3"].SurveyId, user.UserName);
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S4"].SurveyId, user.UserName);
     
                var survey1 = context.Surveys["S1"];
                var survey2 = context.Surveys["S2"];
                var survey3 = context.Surveys["S3"];
                var survey4 = context.Surveys["S4"];
 
                
                await Fixture.SurveysService.GetById(survey1.ProjectId);
                var recentSurveys = (await Fixture.SurveysService.GetRecent()).ToList();
                Assert.Single( recentSurveys);
                Assert.Equal(survey1.ProjectId, recentSurveys[0].ProjectId);
                
                await Fixture.SurveysService.GetById(survey2.ProjectId);
                recentSurveys = (await Fixture.SurveysService.GetRecent()).ToList();
                Assert.Equal(2, recentSurveys.Count);
                Assert.Equal(survey2.ProjectId, recentSurveys[0].ProjectId);
                Assert.Equal(survey1.ProjectId, recentSurveys[1].ProjectId);
                
                await Fixture.SurveysService.GetById(survey3.ProjectId);
                recentSurveys = (await Fixture.SurveysService.GetRecent()).ToList();
                Assert.Equal(3, recentSurveys.Count);
                Assert.Equal(survey3.ProjectId, recentSurveys[0].ProjectId);
                Assert.Equal(survey2.ProjectId, recentSurveys[1].ProjectId);
                Assert.Equal(survey1.ProjectId, recentSurveys[2].ProjectId);
                
                await Fixture.SurveysService.GetById(survey1.ProjectId);
                recentSurveys = (await Fixture.SurveysService.GetRecent()).ToList();
                Assert.Equal(3, recentSurveys.Count);
                Assert.Equal(survey1.ProjectId, recentSurveys[0].ProjectId);
                Assert.Equal(survey3.ProjectId, recentSurveys[1].ProjectId);
                Assert.Equal(survey2.ProjectId, recentSurveys[2].ProjectId);
                
                await Fixture.SurveysService.GetById(survey4.ProjectId);
                recentSurveys = (await Fixture.SurveysService.GetRecent()).ToList();
                Assert.Equal(4, recentSurveys.Count);
                Assert.Equal(survey4.ProjectId, recentSurveys[0].ProjectId);
                Assert.Equal(survey1.ProjectId, recentSurveys[1].ProjectId);
                Assert.Equal(survey3.ProjectId, recentSurveys[2].ProjectId);
                Assert.Equal(survey2.ProjectId, recentSurveys[3].ProjectId);
            }
        }
        
        

        [Fact]
        public async Task CreatingSurveys_UserWithoutPermissionCreated_ExceptionExpected()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = false
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserAsync([], context, false);
            using (Fixture.CreateScope(user))
            {
                await _userPermissionsHelper.CreateUserSurveyPermission(context.Company.Id, context.Surveys["S1"].SurveyId, user.UserName);

                int top = 10;
                int skip = 0;
                string orderBy = "Name desc";
                string filter = null;
                var exception = await Assert.ThrowsAsync<Refit.ApiException>(async Task () => { await Fixture.SurveysService.GetSurveysList(top, skip, orderBy, filter); });

                Assert.Equal("Response status code does not indicate success: 403 (Forbidden).", exception.Message);
            }
        }

        [Fact]
        public async Task UserLoggedIn_CloseOpenShutdownSurvey_UserLoggedOut()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1",
                        Open = true
                    }
                ],
                Persons =
                [
                    new Person() {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);


            using (Fixture.CreateScope(user))
            {
                var newInterviewerId = context.Persons["P1"].Id;
                await _bbccQueries.EmulateBBCCLogin(newInterviewerId, context.Company.Id, surveySid: context.Surveys["S1"].SurveyId);

                var res = await Fixture.SurveysService.Close(context.Surveys["S1"].Data.ProjectId, false); //closing survey
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                var survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Closed, survey.State);

                res = await Fixture.SurveysService.Open(context.Surveys["S1"].Data.ProjectId); //opening survey
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Open, survey.State);

                Assert.Single(await Fixture.GetInterviewerLoggedInTask(context.Company.Id, newInterviewerId));

                res = await Fixture.SurveysService.Close(context.Surveys["S1"].Data.ProjectId, true); //survey shutdown
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Closed, survey.State);

                Assert.Empty(await Fixture.GetInterviewerLoggedInTask(context.Company.Id, newInterviewerId));
            }
        }
        
        [Fact]
        public async Task LockSurvey_SurveyCannotBeClosed_Unlock_CloseSurvey_Lock_SurveyCannotBeOpenned_Unlock_OpenSurvey()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = true
                    },
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiAdministrate(context);
            var projectId = context.Surveys["S1"].ProjectId;
            await Fixture.AssignPermissions(projectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            using (Fixture.CreateScope(user))
            {
                var res = await Fixture.SurveysService.Lock(projectId); //Lock survey
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                res = await Fixture.SurveysService.Close(projectId, false);
                Assert.Equal(HttpStatusCode.Locked, res.StatusCode);
                Assert.Equal("\"Survey is locked and cannot be modified.\"", res.Error.Content);
                var survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Open, survey.State);
                
                res = await Fixture.SurveysService.Unlock(projectId); //Unlock survey
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                res = await Fixture.SurveysService.Close(projectId, false);
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Closed, survey.State);
                
                res = await Fixture.SurveysService.Lock(projectId); //Lock survey
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                res = await Fixture.SurveysService.Open(projectId);
                Assert.Equal(HttpStatusCode.Locked, res.StatusCode);
                Assert.Equal("\"Survey is locked and cannot be modified.\"", res.Error.Content);
                survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Closed, survey.State);
                
                res = await Fixture.SurveysService.Unlock(projectId); //Unlock survey
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                res = await Fixture.SurveysService.Open(projectId);
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Open, survey.State);
            }
        }
        
        [Fact]
        public async Task BypassLocketStateWhenParameterIsSpecified()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = true
                    },
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiAdministrate(context);
            var projectId = context.Surveys["S1"].ProjectId;
            await Fixture.AssignPermissions(projectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            using (Fixture.CreateScope(user))
            {
                var res = await Fixture.SurveysService.Lock(projectId); //Lock survey
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                res = await Fixture.SurveysService.Close(projectId, false, true);
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                var survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Closed, survey.State);
                
                res = await Fixture.SurveysService.Open(projectId, true);
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
                survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Open, survey.State);
            }
        }
        
        [Fact]
        public async Task LockAndUnlockSurvey_Forbidden()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = true
                    },
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            var projectId = context.Surveys["S1"].ProjectId;
            await Fixture.AssignPermissions(projectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            using (Fixture.CreateScope(user))
            {
                var res = await Fixture.SurveysService.Lock(projectId);
                Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
                
                res = await Fixture.SurveysService.Unlock(projectId);
                Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
            }
        }
        
         [Fact]
        public async Task CloseSurvey_ForbiddenWithoutProjectPermission_OkWithPermission()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1",
                        Open = true
                    }
                ],
                Persons =
                [
                    new Person() {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, false);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            using (Fixture.CreateScope(user))
            {
                var res = await Fixture.SurveysService.Close(context.Surveys["S1"].Data.ProjectId, false); 
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
            }
            
            var user1 = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, false);
            using (Fixture.CreateScope(user1))
            {
                 var res = await Fixture.SurveysService.Close(context.Surveys["S1"].Data.ProjectId, false); 
                 Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
            }
            
            var user2 = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiAdministrate], context, false);
            using (Fixture.CreateScope(user2))
            {
                var res = await Fixture.SurveysService.Close(context.Surveys["S1"].Data.ProjectId, false); 
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
            }
            
            var user3 = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiSupervisorAdmin], context, false);
            using (Fixture.CreateScope(user3))
            {
                var res = await Fixture.SurveysService.Close(context.Surveys["S1"].Data.ProjectId, false); 
                Assert.Equal(HttpStatusCode.NoContent, res.StatusCode);
            }
        }

        [Fact]
        public async Task CreateSurveysWithInterviews_PatchSurvey_CorrectSurveyAndAggregatedDataExpected()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1",
                        Open = true,
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S1.I2", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S1.I3", ITS = 16, Call = new Call() { State = CallState.Scheduled } },
                            new Interview() { Tag = "S1.I4", ITS = 1, Call = new Call() { State = CallState.Scheduled } }
                        ]
                    },
                    new Survey() {
                        Tag = "S2",
                        Open = false,
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", ITS = 13, Call = new Call() { State = CallState.ToBeDeleted } },
                            new Interview() { Tag = "S1.I2", ITS = 16, Call = new Call() { State = CallState.Scheduled } },
                            new Interview() { Tag = "S1.I3", ITS = 16, Call = new Call() { State = CallState.Scheduled } },
                            new Interview() { Tag = "S1.I4", ITS = 1, Call = new Call() { State = CallState.Scheduled } },
                            new Interview() { Tag = "S1.I5", ITS = 1, Call = new Call() { State = CallState.Scheduled } }
                        ]
                    }
                ],
                Persons =
                [
                    new Person() {
                        Tag = "P1"
                    }
                ]
            }.CreateAsync(Fixture);

            ForceProcessingAsyncTriggers(context.Company.Id);

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await Fixture.AssignPermissions(context.Surveys["S2"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            var databaseContext = CatiDatabaseContextFactory.Create(context.Company.Id);
            var stateGroup = databaseContext.BvStateGroup.ToList().MinBy(x => x.Id);
            var bvSurvey1 = databaseContext.BvSurvey.Single(x => x.Name == context.Surveys["S1"].ProjectId);
            var bvSurvey2 = databaseContext.BvSurvey.Single(x => x.Name == context.Surveys["S2"].ProjectId);
            var schedule = databaseContext.BvSchedule.Single(x => x.ScheduleId == bvSurvey1.ScheduleId);

            using (Fixture.CreateScope(user))
            {
                var newInterviewerId = context.Persons["P1"].Id;
                await _bbccQueries.EmulateBBCCLogin(newInterviewerId, context.Company.Id, surveySid: context.Surveys["S1"].SurveyId);

                var survey1 = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Open, survey1.State);
                Assert.Equal(context.Surveys["S1"].SurveyId, survey1.Id);
                Assert.Equal(context.Surveys["S1"].ProjectId, survey1.ProjectId);
                Assert.Equal(context.Surveys["S1"].Data.Name, survey1.Name);
                Assert.Equal((int)context.Surveys["S1"].Data.DialingMode, survey1.DialMode);
                Assert.Equal(context.Surveys["S1"].Data.IsTelephoneBlacklistSupported, survey1.TelephoneBlacklistEnabled);
                Assert.Equal(stateGroup.Id, survey1.ExtendedStatusGroupId);
                Assert.Equal(stateGroup.Name, survey1.ExtendedStatusGroupName);
                Assert.Equal(schedule.Name, survey1.ScheduleName);

                Assert.Equal(bvSurvey1.ForceOpnRev == 1, survey1.OpenendReviewEnabled);
                Assert.Equal(bvSurvey1.IsTelephoneBlacklistSupported, survey1.TelephoneBlacklistEnabled);
                Assert.Equal(bvSurvey1.RecWholeInt == 1, survey1.VoiceRecordingEnabled);
                Assert.Equal(bvSurvey1.InterviewScreenRecording, survey1.ScreenRecordingEnabled);
                Assert.Equal(bvSurvey1.Target, survey1.SurveyTarget);
                Assert.Equal(bvSurvey1.IsQuotaInCatiDb, survey1.HasCatiQuotas);
                Assert.Equal(bvSurvey1.IsRandomCallDeliveryEnabled, survey1.CallDeliveryMode == CallDeliveryMode.Random);
                Assert.Equal(bvSurvey1.SurveySchedulingMode == (short)SurveySchedulingMode.CallGroup, survey1.CallGroupsEnabled);
                Assert.Null(bvSurvey1.Comment);

                Assert.Equal(4, survey1.TotalSampleSize);
                Assert.Equal(1, survey1.ActiveInterviewsCount);
                Assert.Equal(2, survey1.ScheduledInterviewsCount);
                Assert.Equal(2, survey1.CompletedInterviewsCount);
                Assert.Equal(1, survey1.FreshSampleInterviewsCount);
                Assert.Equal(1, survey1.AppointmentInterviewsCount);

                var survey2 = await Fixture.SurveysService.GetById(context.Surveys["S2"].ProjectId);
                Assert.Equal(Domain.Models.Api.Survey.SurveyState.Closed, survey2.State);
                Assert.Equal(context.Surveys["S2"].SurveyId, survey2.Id);
                Assert.Equal(context.Surveys["S2"].ProjectId, survey2.ProjectId);
                Assert.Equal(context.Surveys["S2"].Data.Name, survey2.Name);
                Assert.Equal((int)context.Surveys["S2"].Data.DialingMode, survey2.DialMode);
                Assert.Equal(context.Surveys["S2"].Data.IsTelephoneBlacklistSupported, survey2.TelephoneBlacklistEnabled);
                Assert.Equal(stateGroup.Id, survey2.ExtendedStatusGroupId);
                Assert.Equal(stateGroup.Name, survey2.ExtendedStatusGroupName);
                Assert.Equal(schedule.Name, survey2.ScheduleName);

                Assert.Equal(bvSurvey2.ForceOpnRev == 1, survey2.OpenendReviewEnabled);
                Assert.Equal(bvSurvey2.IsTelephoneBlacklistSupported, survey2.TelephoneBlacklistEnabled);
                Assert.Equal(bvSurvey2.RecWholeInt == 1, survey2.VoiceRecordingEnabled);
                Assert.Equal(bvSurvey2.InterviewScreenRecording, survey2.ScreenRecordingEnabled);
                Assert.Equal(bvSurvey2.Target, survey2.SurveyTarget);
                Assert.Equal(bvSurvey2.IsQuotaInCatiDb, survey2.HasCatiQuotas);
                Assert.Equal(bvSurvey2.IsRandomCallDeliveryEnabled, survey2.CallDeliveryMode == CallDeliveryMode.Random);
                Assert.Equal(bvSurvey2.SurveySchedulingMode == (short)SurveySchedulingMode.CallGroup, survey2.CallGroupsEnabled);

                Assert.Equal(5, survey2.TotalSampleSize);
                Assert.Equal(0, survey2.ActiveInterviewsCount);
                Assert.Equal(4, survey2.ScheduledInterviewsCount);
                Assert.Equal(1, survey2.CompletedInterviewsCount);
                Assert.Equal(2, survey2.FreshSampleInterviewsCount);
                Assert.Equal(2, survey2.AppointmentInterviewsCount);

                var scheduleId = await GetNewSID(databaseContext);
                var stateGroupId = await GetNewSID(databaseContext);
                var patchSurvey = new PatchSurvey() {
                    SurveyTarget = 123,
                    CallDeliveryMode = survey1.CallDeliveryMode == CallDeliveryMode.Random ? CallDeliveryMode.InOrder : CallDeliveryMode.Random,
                    ScheduleId = scheduleId,
                    ExtendedStatusGroupId = stateGroupId,
                    CallGroupsEnabled = !survey1.CallGroupsEnabled,
                    SurveyComment = "Test Comment",
                };

                var res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
                

                var scheduling2 = new BvSchedule() {
                    ScheduleId = scheduleId,
                    CreateDate = DateTime.UtcNow,
                    ModifyDate = DateTime.UtcNow,
                    DesignStateGroupId = stateGroup.Id,
                    Name = scheduleId.ToString(),
                    XmlUnderDev = schedule.XmlUnderDev
                };
                databaseContext.BvSchedule.Add(scheduling2);
                await databaseContext.SaveChangesAsync();

                res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);


                var stateGroup2 = new BvStateGroup() {
                    Id = stateGroupId,
                    Name = stateGroupId.ToString(),
                    Deleted = stateGroup.Deleted,
                    Order = stateGroup.Order + 1
                };
                databaseContext.BvStateGroup.Add(stateGroup2);
                await databaseContext.SaveChangesAsync();

                res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);

                survey1 = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(patchSurvey.SurveyTarget, survey1.SurveyTarget);
                Assert.Equal(patchSurvey.ExtendedStatusGroupId, survey1.ExtendedStatusGroupId);
                Assert.Equal(patchSurvey.ScheduleId, survey1.ScheduleId);
                Assert.Equal(patchSurvey.CallDeliveryMode, survey1.CallDeliveryMode);
                Assert.Equal(patchSurvey.CallGroupsEnabled, survey1.CallGroupsEnabled);
                Assert.Equal(patchSurvey.SurveyComment, survey1.SurveyComment);

                patchSurvey.SurveyTarget = 0;
                res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
                
                patchSurvey.SurveyTarget = null;
                patchSurvey.IsSurveyTargetChanged = false;
                res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);

                survey1 = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.NotNull(survey1.SurveyTarget);

                patchSurvey.SurveyTarget = null;
                patchSurvey.IsSurveyTargetChanged = true;
                res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);

                survey1 = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal(patchSurvey.SurveyTarget, survey1.SurveyTarget);
            }
        }
        
        [Fact]
        public async Task CreateSurvey_GiveWritePermission_UpdateSurveyDialingMode_CorrectDataExpected()
        {
            var context = await new TestData {
                Surveys =
                [
                    new Survey() {
                        Tag = "S1",
                        DialingMode = DialingMode.Automatic
                    }
                ]
            }.CreateAsync(Fixture);

            var user1 = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user1, AccessLevel.Write, context, SurveyObjectPermission.SuperviseCati);

            using (Fixture.CreateScope(user1))
            {
                var survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal((int)DialingMode.Automatic, survey.DialMode);

                var surveyMetadata = await Fixture.SurveyClient.GetSurveyInfo(context.Surveys["S1"].ProjectId, CancellationToken.None);
                Assert.Equal(SurveyDesign.Model.SurveySettings.DialMode.Automatic, surveyMetadata.DialMode);

                var putSurveyDialingMode = new DialingModeData() {
                    DialingMode = DialingMode.Manual
                };

                var res = await Fixture.SurveysService.PutSurveyDialingMode(context.Surveys["S1"].ProjectId, putSurveyDialingMode);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);

                survey = await Fixture.SurveysService.GetById(context.Surveys["S1"].ProjectId);
                Assert.Equal((int)DialingMode.Manual, survey.DialMode);

                surveyMetadata = await Fixture.SurveyClient.GetSurveyInfo(context.Surveys["S1"].ProjectId, CancellationToken.None);
                Assert.Equal(SurveyDesign.Model.SurveySettings.DialMode.Manual, surveyMetadata.DialMode);
            }

            var user2 = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user2, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            using (Fixture.CreateScope(user2))
            {
                var putSurveyDialingMode = new DialingModeData() {
                    DialingMode = DialingMode.Manual
                };

                var res = await Fixture.SurveysService.PutSurveyDialingMode(context.Surveys["S1"].ProjectId, putSurveyDialingMode);
                Assert.Equal(HttpStatusCode.Forbidden, res.StatusCode);
            }
        }

        [Fact]
        public async Task GetNumberOfCallsWithNonDefaultShift_WorksCorrectly()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = false,
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", ITS = 16, Call = new Call() { State = CallState.Scheduled } },
                            new Interview() { Tag = "S1.I2", ITS = 16, Call = new Call() { State = CallState.Scheduled } }
                        ]
                    }
                ],
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            using (Fixture.CreateScope(user))
            {
                // Default shiftype is 0
                var numberOfCallsWithNonDefaultShift = await Fixture.InterviewsService.GetNumberOfCallsWithNonDefaultShiftType(context.Surveys["S1"].ProjectId);
                Assert.Equal(0, numberOfCallsWithNonDefaultShift);

                await UpdateCallShiftType(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id, 
                    1);

                numberOfCallsWithNonDefaultShift = await Fixture.InterviewsService.GetNumberOfCallsWithNonDefaultShiftType(context.Surveys["S1"].ProjectId);
                Assert.Equal(1, numberOfCallsWithNonDefaultShift);

                await UpdateCallShiftType(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I2"].Id,
                    0);
            }
        }

        
        [Fact]
        public async Task AutomaticallyChangeScheduledCallsShiftTypeWhenChangingSchedulingScript()
        {
            var shiftId1 = (int)(DateTime.Now.Ticks % 10000000);
            var shiftId2 = (int)(DateTime.Now.Ticks % 10000000);

            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Open = false,
                        SchedulingScript = "SS1",
                        Interviews =
                        [
                            new Interview() { Tag = "S1.I1", ITS = 16, Call = new Call() { State = CallState.Scheduled } }
                        ]
                    }
                ],
                SchedulingScripts =
                [
                    new SchedulingScript { Tag = "SS1", Shifts = [new Shift(shiftId1, shiftId1, "0.00:00:00", "0.23:59:59")
                        ]
                    },
                    new SchedulingScript { Tag = "SS2", Shifts = [new Shift(shiftId2, shiftId2, "1.00:00:00", "1.23:59:59")
                        ]
                    }
                ],
            }.CreateAsync(Fixture);

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);

            var companyId = context.Company.Id;
            using (Fixture.CreateScope(user))
            {
                var patchSurvey = new PatchSurvey()
                {
                    ScheduleId = context.SchedulingScripts["SS2"].Id,
                };

                var correctShiftTypeId = await GetShiftTypeId(companyId, $"shiftType {shiftId1}" );

                await UpdateCallShiftType(companyId, context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id,
                    correctShiftTypeId);

                var res = await Fixture.SurveysService.Patch(context.Surveys["S1"].ProjectId, patchSurvey);
                Assert.Equal(HttpStatusCode.OK, res.StatusCode);

                var shiftTypeId = -1;
                var iterations = 0;

                while (shiftTypeId != 0 && iterations < 10)
                {
                    // Check shift type automatically changed to any valid
                    shiftTypeId = await CheckCallShiftType(companyId, context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);

                    await Task.Delay(1000);
                    iterations++;
                }
                Assert.Equal(0, shiftTypeId);
            }
        }

        [Fact(Skip = "Until CATI-5465 (SurveyDesign.Api part) is released")]
        public async Task GetConfiguration_UpdateUserPermissions_SurveysFromCatiSharedCompaniesArePermitted()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey
                    {
                        Tag = "S1"
                    }
                ]
            }.CreateAsync(Fixture);

            var surveyName = context.Surveys["S1"].ProjectId;
            var sharedCompanyInfo = await Fixture.CreateSharedCatyCompanyWithSurvey(context.Company.Id);
            
            using (var scope = Fixture.CreateScope(await Fixture.GetAdminContextAsync()))
            {
                var batchId = await Fixture.GenerateBatchId();
                
                var respondentsInfo = new RespondentsInfo
                {
                    Id = 0,
                    Values = new Dictionary<string, object>(),
                    Links = new Dictionary<string, string>()
                };

                respondentsInfo.Values.Add("RespondentName", "TestRespName");
                respondentsInfo.Values.Add("TelephoneNumber", "123123");
                respondentsInfo.Values.Add("extendedStatus", 13);
                respondentsInfo.Values.Add("batchId", batchId);

                await Fixture.RespondentService.AddRespondentAsync(
                    sharedCompanyInfo.CompanyId, sharedCompanyInfo.ProjectId, 13, respondentsInfo);
                
                await Fixture.CatiClient.UploadSample(
                    sharedCompanyInfo.CompanyId, 
                    sharedCompanyInfo.ProjectId,
                    batchId,
                    ProcessSampleMode.Add,
                    SchedulingMode.Simple, 
                    CancellationToken.None);
            }

            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(surveyName, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            await Fixture.AssignPermissions(sharedCompanyInfo.ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
            
            using (var scope = Fixture.CreateScope(user))
            {
                await CheckAccessToSurveys(scope, surveyName, sharedCompanyInfo.ProjectId);
                
                var interviewsService = scope.GetService<IInterviews>();
                var odataResult2 = await interviewsService.GetInterviewsWithOData(
                    sharedCompanyInfo.ProjectId, 10, 0, null, null);
                Assert.Single(odataResult2.Items);
            }

            user = await Fixture.CreateUserWithPermissions(
                await Fixture.GetAdminContextAsync(),
                sharedCompanyInfo.CompanyName,
                [SystemPermissions.SystemCatiAdministrate, SystemPermissions.SystemCatiParentAdministrate]);
            
            using (var scope = Fixture.CreateScope(user))
            {
                await CheckAccessToSurveys(scope, surveyName, sharedCompanyInfo.ProjectId);
            }

            user = await Fixture.CreateUserWithPermissions(
                await Fixture.GetAdminContextAsync(),
                context.Company.Data.Name,
                [SystemPermissions.SystemCatiAdministrate, SystemPermissions.SystemCatiParentAdministrate]);
            
            using (var scope = Fixture.CreateScope(user))
            {
                await CheckAccessToSurveys(scope, surveyName, sharedCompanyInfo.ProjectId);
            }
            
            user = await Fixture.CreateUserWithPermissions(
                await Fixture.GetAdminContextAsync(),
                sharedCompanyInfo.CompanyName,
                [SystemPermissions.SystemCatiAdministrate]);
            
            using (var scope = Fixture.CreateScope(user))
            {
                var configurationService = scope.GetService<IConfiguration>();

                try
                {
                    await configurationService.Get(true);
                    Assert.Fail("Access for user from shared CATI company without parent cati administrate permission is allowed but shouldn't");
                }
                catch (Refit.ApiException)
                {
                }
                catch (Exception ex)
                {
                    Assert.Fail("An unknown error occured: " + ex);
                }
            }
        }

        private async Task CheckAccessToSurveys(IServiceScope scope, string surveyName, string sharedProjectId)
        {
            var configurationService = scope.GetService<IConfiguration>();
            var surveysService = scope.GetService<ISurveys>();
                
            await configurationService.Get(true);
                
            int top = 10;
            int skip = 0;
            string orderBy = "id";
            string filter = $"projectId eq '{surveyName}' or projectId eq '{sharedProjectId}'";
                
            var odataResult = await surveysService.GetSurveysList(top, skip, orderBy, filter);
            Assert.True(odataResult.TotalCount == 2, $"Total count is {odataResult.TotalCount} but expected 2");
            Assert.Contains(odataResult.Items, x => x.ProjectId == surveyName);
            Assert.Contains(odataResult.Items, x => x.ProjectId == sharedProjectId);
        }

        [Fact]
        public async Task GetNotAssignedInterviewers_WorksFineWithDifferentCases()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1)
                    {
                        Tag = "S1",
                        Open = true,
                        Assigns = "P1,P3,P5"
                    }
                ],
                Persons =
                [
                    new Person { Tag = "P1", Name = "P1_" + Guid.NewGuid(), MemberOfGroups = "PG1" },
                    new Person { Tag = "P2", Name = "P2_" + Guid.NewGuid(), MemberOfGroups = "PG2" },
                    new Person { Tag = "P3", Name = "P3_" + Guid.NewGuid(), MemberOfGroups = "PG1,PG2" },
                    new Person { Tag = "P4", Name = "P4_" + Guid.NewGuid(), MemberOfGroups = "PG1,PG2" },
                    new Person { Tag = "P5", Name = "P5_" + Guid.NewGuid() },
                    new Person { Tag = "P6", Name = "P6_" + Guid.NewGuid() }
                ],
                PersonGroups =
                [
                    new PersonGroup { Tag = "PG1", Name = "G1_" + Guid.NewGuid() },
                    new PersonGroup { Tag = "PG2", Name = "G2_" + Guid.NewGuid() }
                ]
            }.CreateAsync(Fixture);

            var projectId = context.Surveys["S1"].ProjectId;
            
            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
 
            using (var scope = Fixture.CreateScope(user))
            {
                await Fixture.ConfigurationService.Get(true);

                int top = 1000;
                int skip = 0;
                string orderBy = "id";
                string filter = null;

                var odataResult = await Fixture.SurveysService.GetNotAssignedInterviewers(projectId, top, skip, orderBy, filter);
                var data = odataResult.Items.ToList();
                Assert.True(data.Count >= 3, $"Total count is {data.Count} but expected more then 2");
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P1"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P3"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P5"].Data.Name);
                Assert.Contains(data, x => x.Name == context.Persons["P2"].Data.Name);
                Assert.Contains(data, x => x.Name == context.Persons["P4"].Data.Name);
                Assert.Contains(data, x => x.Name == context.Persons["P6"].Data.Name);

                filter = $"contains(GroupNamesJson, '\"{context.PersonGroups["PG1"].Data.Name}\"') or contains(GroupNamesJson, '\"{context.PersonGroups["PG2"].Data.Name}\"')";
                odataResult = await Fixture.SurveysService.GetNotAssignedInterviewers(projectId, top, skip, orderBy, filter);
                data = odataResult.Items.ToList();
                Assert.True(data.Count >= 2, $"Total count is {data.Count} but expected more then 1");
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P1"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P3"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P5"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P6"].Data.Name);
                Assert.Contains(data, x => x.Name == context.Persons["P2"].Data.Name);
                Assert.Contains(data, x => x.Name == context.Persons["P4"].Data.Name);
                
                filter = $"contains(GroupNamesJson, '\"{context.PersonGroups["PG1"].Data.Name}\"') and contains(GroupNamesJson, '\"{context.PersonGroups["PG2"].Data.Name}\"')";
                odataResult = await Fixture.SurveysService.GetNotAssignedInterviewers(projectId, top, skip, orderBy, filter);
                data = odataResult.Items.ToList();
                Assert.True(data.Count >= 1, $"Total count is {data.Count} but expected more then 1");
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P1"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P3"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P5"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P6"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.Persons["P2"].Data.Name);
                Assert.Contains(data, x => x.Name == context.Persons["P4"].Data.Name);
            }
        }
        
        [Fact]
        public async Task GetNotAssignedGroups_WorksFineWithDifferentCases()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1)
                    {
                        Tag = "S1",
                        Open = true,
                        Assigns = "PG1,PG3"
                    }
                ],
                PersonGroups =
                [
                    new PersonGroup { Tag = "PG1", Name = "G1_" + Guid.NewGuid() },
                    new PersonGroup { Tag = "PG2", Name = "G2_" + Guid.NewGuid() },
                    new PersonGroup { Tag = "PG3", Name = "G3_" + Guid.NewGuid() },
                    new PersonGroup { Tag = "PG4", Name = "G4_" + Guid.NewGuid() }
                ]
            }.CreateAsync(Fixture);

            var projectId = context.Surveys["S1"].ProjectId;
            
            var user = await Fixture.CreateUserContextWithSystemCatiSuperviseSurveys(context);
            await Fixture.AssignPermissions(context.Surveys["S1"].ProjectId, user, AccessLevel.Read, context, SurveyObjectPermission.SuperviseCati);
 
            using (var scope = Fixture.CreateScope(user))
            {
                await Fixture.ConfigurationService.Get(true);

                int top = 1000;
                int skip = 0;
                string orderBy = "id";
                string filter = null;

                var odataResult = await Fixture.SurveysService.GetNotAssignedGroups(projectId, top, skip, orderBy, filter);
                var data = odataResult.Items.ToList();
                Assert.True(data.Count >= 2, $"Total count is {data.Count} but expected more then 1");
                Assert.Contains(data, x => x.Name == context.PersonGroups["PG2"].Data.Name);
                Assert.Contains(data, x => x.Name == context.PersonGroups["PG4"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.PersonGroups["PG1"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.PersonGroups["PG3"].Data.Name);
                
                filter = "name  eq '" + context.PersonGroups["PG2"].Data.Name + "'";
                odataResult = await Fixture.SurveysService.GetNotAssignedGroups(projectId, top, skip, orderBy, filter);
                data = odataResult.Items.ToList();
                Assert.True(data.Count >= 1, $"Total count is {data.Count} but expected more then 0");
                Assert.Contains(data, x => x.Name == context.PersonGroups["PG2"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.PersonGroups["PG1"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.PersonGroups["PG3"].Data.Name);
                Assert.DoesNotContain(data, x => x.Name == context.PersonGroups["PG4"].Data.Name);
            }
        }
        
        private async Task<int> GetNewSID(CatiDatabaseContext databaseContext)
        {
            using (var command = databaseContext.Database.GetDbConnection().CreateCommand())
            {
                command.CommandText = "DECLARE @sid INT;EXEC @sid = BvSpGetNewSID; SELECT @sid";
                databaseContext.Database.OpenConnection();
                return (int)await command.ExecuteScalarAsync();
            }
        }


        private void ForceProcessingAsyncTriggers(int companyId)
        {
            using (var conn = new SqlConnectionProvider().GetConnectionForSpecificCompany(companyId))
            {
                conn.Execute("BvSpSvyScheduleRuntimeStatistics_ProcessDelta", commandType: CommandType.StoredProcedure);
                conn.Execute("BvSpAggregateSurveyProcessDelta", commandType: CommandType.StoredProcedure);
                conn.Execute("BvSpSampleStatusSummaryProcessDelta", commandType: CommandType.StoredProcedure);
                conn.Execute("BvSpAlert_RecalculateAll", commandType: CommandType.StoredProcedure, param: new { Now = DateTime.UtcNow });
            }
        }

        private async Task UpdateCallShiftType(int companyId, int surveyId, int interviewId, int shiftTypeId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var updateQuery = @"
                    UPDATE [BvSvySchedule]
                    SET [ShiftTypeId] = @ShiftTypeId
                    WHERE [SurveySID] = @SurveyId AND [InterviewID] = @InterviewId";
            await connection.ExecuteAsync(updateQuery, new { SurveyId = surveyId, InterviewId = interviewId, ShiftTypeId = shiftTypeId });
        }

        private async Task<int> CheckCallShiftType(int companyId, int surveyId, int interviewId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var query = @"
                    SELECT TOP (1) ShiftTypeId FROM [BvSvySchedule]
                    WHERE [SurveySID] = @SurveyId AND [InterviewID] = @InterviewId ORDER BY ID Desc";
            return await connection.ExecuteScalarAsync<int>(query, new { SurveyId = surveyId, InterviewId = interviewId });
        }

        private async Task<int> GetShiftTypeId(int companyId, string shiftName)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var query = @$"
                    SELECT TOP (1) ShiftTypeId FROM [BvViewInnerShiftType]
                    WHERE [ShiftTypeName] = @ShiftName ORDER BY ShiftTypeId Desc";
            return await connection.ExecuteScalarAsync<int>(query, new { ShiftName = shiftName });
        }
    }
}