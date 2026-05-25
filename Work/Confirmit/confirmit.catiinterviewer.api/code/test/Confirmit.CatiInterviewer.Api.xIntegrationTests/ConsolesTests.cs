using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using xRetry;
using Xunit;
using Company = Confirmit.NetCore.Cati.TestFramework.Data.Company;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class ConsolesTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public ConsolesTests(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        private static SharedSurvey Survey1 = new SharedSurvey();
        private static SharedSurvey Survey2 = new SharedSurvey();
        private static SharedSurvey Survey3 = new SharedSurvey();

        [Fact]
        public async Task Auth_WrongParameters_BadRequest()
        {
            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var response = await scope.GetService<IInterviewerApi>().AuthAsync(null);

                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            }
        }

        [Fact]
        public async Task Auth_CompanyNotExists_Unauthorized()
        {
            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var response = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData { CompanyAlias = "<NotExistedCompanyAlias>" });

                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        [Fact]
        public async Task Auth_PersonNotExists_Unauthorized()
        {
            var context = await new TestData().CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var response = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData { CompanyAlias = context.Company.Data.Name, Login = "<NotExistedPerson>" });

                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        [Fact]
        public async Task Auth_WrongPassword_Unauthorized()
        {
            var context = await new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var response = await scope.GetService<IInterviewerApi>().AuthAsync(new AuthData
                {
                    CompanyAlias = context.Company.Data.Name,
                    Login = context.Persons["P1"].Data.Name,
                    Password = "WrongPWD"
                });

                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

            }
        }

        [Fact]
        public async Task Auth_CorrectPassword_JwtTokenGenerated()
        {
            var context = await new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var authData = new AuthData
                {
                    CompanyAlias = context.Company.Data.Name,
                    Login = context.Persons["P1"].Data.Name,
                    Password = "CorrectPassword"
                };
                var response = await scope.GetService<IInterviewerApi>().AuthAsync(authData);

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var jwt = new JwtSecurityTokenHandler().ReadJwtToken(
                    ConvertJwtTokenFromJsonStringToString(await response.Content.ReadAsStringAsync()));

                Assert.Equal(context.Company.Id.ToString(), jwt.Claims.SingleOrDefault(x => x.Type == "cid")?.Value);
                Assert.Equal(context.Persons["P1"].Id.ToString(), jwt.Claims.SingleOrDefault(x => x.Type == "pid")?.Value);

                await scope.GetService<IInterviewerApi>().LogOutAsync(authData);
            }
        }

        [Fact]
        public async Task Get_JwtAreEmpty_Unauthorized()
        {
            await new TestData().CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var response = await scope.GetService<IInterviewerApi>().GetStateAsync();

                Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
            }
        }

        [Fact]
        public async Task Get_JwtAreCorrectForLoggedPerson_Ok()
        {
            var context = await new TestData
            {
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitAsync().GetParsedStateAsync();

                Assert.Equal(context.Persons["P1"].Data.Name, state.Person.Name);
                Assert.Equal(TaskChoiceMode.Manual, state.Person.TaskChoice);

                //check session history
                var history = await scope.GetService<DataBaseQueries>()
                    .TryGetLastPersonSessionHistoryAsync(context.Persons["P1"].Id);
                Assert.True(history.SessionId > 0);
                Assert.Equal(context.Company.Id, history.CompanyId);
                Assert.Equal(context.Persons["P1"].Id, history.InterviewerId);
                Assert.True(history.LoginTime > DateTime.MinValue);
                Assert.True(history.LogoutTime == DateTime.MinValue);
            }
        }

        [Fact]
        public async Task DeleteAndPutIntentsLogout_ForLoggedPerson_Ok()
        {
            var context = await new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();
                var response = await api.WaitAsync().DeleteIntentsLogoutAsync();

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var state = await api.WaitAsync().GetParsedStateAsync();

                Assert.False(state.Intents.Logout);

                response = await api.PutIntentsLogoutAsync();

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                response = await api.WaitAsync().GetStateAsync();

                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

                //check session history
                var history = await scope.GetService<DataBaseQueries>()
                    .TryGetLastPersonSessionHistoryAsync(context.Persons["P1"].Id);
                Assert.True(history.SessionId > 0);
                Assert.Equal(context.Company.Id, history.CompanyId);
                Assert.Equal(context.Persons["P1"].Id, history.InterviewerId);
                Assert.True(history.LoginTime > DateTime.MinValue);
                Assert.True(history.LogoutTime > history.LoginTime);
            }
        }
        
        [Fact]
        public async Task PersonWithAutomaticTaskChoice_ProcessTwoInterviews_CheckUrlCorrect_Ok()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
                await new HttpClient().GetAsync(state.Operation.InterviewUrl);
                Assert.Contains(InterviewUrlBuilder.ResumeParameter, state.Operation.InterviewUrl);
                Assert.DoesNotContain(InterviewUrlBuilder.ReloadParameter, state.Operation.InterviewUrl);

                await api.Commands().CommitInterviewStartAsync();

                state = await api.WaitInterviewingStateAsync();

                Assert.DoesNotContain(InterviewUrlBuilder.ResumeParameter, state.Operation.InterviewUrl);
                Assert.Contains(InterviewUrlBuilder.ReloadParameter, state.Operation.InterviewUrl);

                await api.Commands().CompleteInterviewAsync();

                //check interview history
                var companyId = state.Person.CompanyId;

                var history = await WaitInterviewHistoryAsync(scope, companyId, state.Operation.ProjectId, state.Operation.InterviewId, h => h?.ITS == (int)Its.Completed);

                Assert.Equal((int)Its.Completed, history.ITS ?? -1);
                Assert.Equal(2, history.RoleID ?? -1); //Interviewer
                Assert.Equal(0, history.ConfirmitDuration ?? -1);
                Assert.Equal(0, history.BatchId ?? -1);
                Assert.Equal(1, history.CallAttemptNumber);

                state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I2"]);
                await new HttpClient().GetAsync(state.Operation.InterviewUrl);
                
                var response = await api.GetRedoMenuItemsAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                await api.Commands().CompleteInterviewAsync();

                //check interview history
                history = await WaitInterviewHistoryAsync(scope, companyId, state.Operation.ProjectId, state.Operation.InterviewId, h => h?.ITS == (int)Its.Completed);
                Assert.Equal((int)Its.Completed, history.ITS ?? -1);
                Assert.Equal(1, history.CallAttemptNumber);
                
                response = await api.GetRedoMenuItemsAsync();
                Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

                var messageData = JsonConvert.DeserializeObject<MessageData>(await response.Content.ReadAsStringAsync());
                Assert.Equal("operationIsNotInterviewing", messageData.Message);
            }
        }
        
        [Fact]
        public async Task StartInterview_PendingLogoutForLoggedPerson_Ok()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                Assert.False(state.Intents.Logout);

                //check db LoginGroup entity
                var companyId = state.Person.CompanyId;
                var personId = state.Person.PersonId;

                var loginGroup = await scope.GetService<DataBaseQueries>().TryGetLoginGroupByPersonIdAsync(companyId, personId);
                Assert.NotNull(loginGroup);
                Assert.Equal(context.Persons["P1"].Id, loginGroup.PersonSID);

                var response = await api.PutIntentsLogoutAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                await api.Commands().CompleteInterviewAsync();

                //check interview history
                var history = await WaitInterviewHistoryAsync(scope, companyId, state.Operation.ProjectId, state.Operation.InterviewId, h => h?.ITS == (int)Its.Completed);
                Assert.Equal((int)Its.Completed, history.ITS ?? -1);

                await api.WaitLoggedOutStateAsync();

                //check db LoginGroup entity
                loginGroup = await scope.GetService<DataBaseQueries>().TryGetLoginGroupByPersonIdAsync(companyId, personId);
                Assert.Null(loginGroup);
            }
        }

        [Fact]
        public async Task DeleteAndSetPendingLogout_ForLoggedPerson_Ok()
        {
            var context = await new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var response = await api.WaitAsync().DeleteIntentsLogoutAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var state = await api.GetParsedStateAsync();
                Assert.False(state.Intents.Logout);

                response = await api.PutIntentsLogoutAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                await api.WaitLoggedOutStateAsync();

                //check session history
                var history = await scope.GetService<DataBaseQueries>()
                    .TryGetLastPersonSessionHistoryAsync(context.Persons["P1"].Id);
                Assert.True(history.SessionId > 0);
                Assert.Equal(context.Company.Id, history.CompanyId);
                Assert.Equal(context.Persons["P1"].Id, history.InterviewerId);
                Assert.True(history.LoginTime > DateTime.MinValue);
                Assert.True(history.LogoutTime > history.LoginTime);
            }
        }

        [Fact]
        public async Task Auth_LockPerson_Unauthorized()
        {
            var context = await new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var api = scope.GetService<IInterviewerApi>();
                await api.AuthAsync(new AuthData
                {
                    CompanyAlias = context.Company.Data.Name,
                    Login = context.Persons["P1"].Data.Name,
                    Password = "InCorrectPassword"
                });
                await api.AuthAsync(new AuthData
                {
                    CompanyAlias = context.Company.Data.Name,
                    Login = context.Persons["P1"].Data.Name,
                    Password = "InCorrectPassword"
                });
                await api.AuthAsync(new AuthData
                {
                    CompanyAlias = context.Company.Data.Name,
                    Login = context.Persons["P1"].Data.Name,
                    Password = "InCorrectPassword"
                });

                var response = await api.AuthAsync(new AuthData
                {
                    CompanyAlias = context.Company.Data.Name,
                    Login = context.Persons["P1"].Data.Name,
                    Password = "CorrectPassword"
                });

                Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
            }
        }

        [Fact]
        public async Task ChangePassword_newPasswordCompliesWithTheRules_NoContent()
        {
            var context = await new TestData
            {
                Persons = new[]
                {
                    new Person {Tag = "P1", Password = "CorrectPassword"}
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync())
            {
                var response = await scope.GetService<IInterviewerApi>().ChangePasswordAsync(new ChangePasswordData
                {
                    CompanyAlias = context.Company.Data.Name,
                    Login = context.Persons["P1"].Data.Name,
                    Password = "CorrectPassword",
                    NewPassword = "NewPassword!"
                });

                Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            }
        }

        [Theory]
        [InlineData(DialType.Automatic)]
        [InlineData(DialType.Manual)]
        [InlineData(DialType.Assisted)]
        public async Task Break_PersonGoToBreakAndReturnFromBreak_Ok(DialType dialType)
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1"
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", DialType = dialType } }
            }.CreateAsync(Fixture);
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var stateNoCalls = await api.WaitNoCallsStateAsync();

                Assert.Null(stateNoCalls.Intents.BreakTypeId);

                var breakType = stateNoCalls.Settings.BreakTypes.First();

                await api.Commands().UpdateBreakIntentAsync(breakType.Id);

                var stateBreak = await api.WaitBreakStateAsync();

                Assert.Equal(breakType.Id, stateBreak.Intents.BreakTypeId);
                Assert.Equal(breakType.Id, stateBreak.Operation.BreakType.Id);

                await api.Commands().UpdateBreakIntentAsync(null);

                stateNoCalls = await api.WaitNoCallsStateAsync();

                Assert.Null(stateNoCalls.Intents.BreakTypeId);

                //check break history
                var history = await scope.GetService<DataBaseQueries>()
                    .TryGetLastBreakHistoryAsync(stateNoCalls.Person.CompanyId, stateNoCalls.Person.PersonId);
                Assert.Equal(breakType.Id, history.BreakTypeId);
                Assert.Equal((int)dialType, history.DialTypeId);
                Assert.Equal(0, history.SurveyId);
            }
        }

        [Fact]
        public async Task Login_Interview_Break_Logout()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitInterviewingStateAsync();

                Assert.Null(state.Intents.BreakTypeId);

                var breakType = state.Settings.BreakTypes.First();

                await api.Commands().UpdateBreakIntentAsync(breakType.Id);

                var response = await api.PutIntentsLogoutAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                await api.Commands().CompleteInterviewAsync();

                await api.WaitLoggedOutStateAsync();

                //check break history
                var history = await scope.GetService<DataBaseQueries>()
                    .TryGetLastBreakHistoryAsync(state.Person.CompanyId, state.Person.PersonId);
                Assert.Null(history);

                //check session history
                var sessionHistory = await scope.GetService<DataBaseQueries>()
                    .TryGetLastPersonSessionHistoryAsync(context.Persons["P1"].Id);
                Assert.True(sessionHistory.SessionId > 0);
                Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
                Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
                Assert.True(sessionHistory.LoginTime > DateTime.MinValue);
                Assert.True(sessionHistory.LogoutTime > sessionHistory.LoginTime);
                Assert.Equal(DialType.Automatic, sessionHistory.DialType);
            }
        }
        
        [Theory]
        [InlineData(DialType.Automatic)]
        [InlineData(DialType.Manual)]
        [InlineData(DialType.Assisted)]
        public async Task Login_Interview_Break_Unbreak_Interview_Logout(DialType dialType)
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", DialType = DialType.Automatic} }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitInterviewingStateAsync();
                await new HttpClient().GetAsync(state.Operation.InterviewUrl);
                var companyId = state.Person.CompanyId;
                var personId = state.Person.PersonId;

                Assert.Null(state.Intents.BreakTypeId);

                var breakType = state.Settings.BreakTypes.First();

                await api.Commands().UpdateBreakIntentAsync(breakType.Id);
                await api.Commands().CompleteInterviewAsync();

                //check interview history
                var history = await WaitInterviewHistoryAsync(scope, companyId, state.Operation.ProjectId, state.Operation.InterviewId, h => h?.ITS == (int)Its.Completed);
                Assert.Equal((int)Its.Completed, history.ITS ?? -1);
                Assert.Equal(1, history.CallAttemptNumber);
                
                await api.Commands().UpdateBreakIntentAsync(null);

                state = await api.WaitInterviewingStateAsync();
                await new HttpClient().GetAsync(state.Operation.InterviewUrl);
                
                //check break history
                var queries = scope.GetService<DataBaseQueries>();
                var breakHistory = await queries.TryGetLastBreakHistoryAsync(companyId, personId);
                Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
                Assert.Equal((int)DialType.Automatic, breakHistory.DialTypeId);

                var response = await scope.GetService<IInterviewerApi>().PutIntentsLogoutAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                await api.Commands().CompleteInterviewAsync();

                await api.WaitLoggedOutStateAsync();

                //check interview history
                history = await WaitInterviewHistoryAsync(scope, companyId, state.Operation.ProjectId, state.Operation.InterviewId, h => h?.ITS == (int)Its.Completed);
                Assert.Equal(13, history.ITS ?? -1);
                Assert.Equal(1, history.CallAttemptNumber);
            }
        }

        [Fact]
        public async Task CheckTimeStateChangedAndStationIdAndCallCenterIdInBvTasksAfterLogin()
        {
            var context = await new TestData
            {
                Persons = new[]
                {
                    new Person {Tag = "P1", Password = "CorrectPassword"}
                }
            }.CreateAsync(Fixture);
            var stationId = "test123L";

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1", stationId))
            {
                await scope.GetService<IInterviewerApi>().WaitAsync();
                var task = await scope.GetService<DataBaseQueries>()
                    .TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);

                Assert.True(task.TimeStateChanged > DateTime.MinValue);
                Assert.Equal(stationId, task.StationId);
                Assert.NotEqual(0, task.CallCenterID);
            }
        }

        [Fact]
        public async Task GetSurveysListForInterviewer_TwoPersonsWithAssignedSurveys_GetSurveysForFirstPerson_OKWithListOfItems()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1"
                    },
                    new Survey(Survey2)
                    {
                        Tag = "S2", Assigns = "P1"
                    },
                    new Survey(Survey3)
                    {
                        Tag = "S3", Assigns = "P2"
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.SurveyAssignment},
                    new Person { Tag = "P2", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.SurveyAssignment }
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();
                var surveysList = (await api.WaitAsync().GetSurveysListAsync()).Content.ToArray();

                await CheckSurveyListOrder(scope, surveysList, context.Company.Id);

                foreach (var survey in surveysList)
                {
                    var expectedSurvey = context.Surveys.First(x => x.Value.ProjectId == survey.ProjectId).Value;
                    Assert.NotNull(expectedSurvey);
                    Assert.Equal(expectedSurvey.Data.Name, survey.SurveyName);
                }

                Assert.NotNull(surveysList);
                Assert.Equal(2, surveysList.Count());

                //check first survey
                var firstSurvey = context.Surveys["S1"];
                var surveyFromApi = surveysList.First(x => x.ProjectId == firstSurvey.ProjectId);
                Assert.NotNull(surveyFromApi);
                Assert.Equal(firstSurvey.Data.Name, surveyFromApi.SurveyName);

                //check second survey
                var secondSurvey = context.Surveys["S2"];
                surveyFromApi = surveysList.First(x => x.ProjectId == secondSurvey.ProjectId);
                Assert.NotNull(surveyFromApi);
                Assert.Equal(secondSurvey.Data.Name, surveyFromApi.SurveyName);
            }
        }
        
        private static string ConvertJwtTokenFromJsonStringToString(string jsonToken)
        {
            try
            {
                return JsonConvert.DeserializeObject<string>(jsonToken);
            }
            catch (Exception ex)
            {
                throw new Exception("Wrong token: " + jsonToken, ex);
            }
        }

        private async Task<InterviewHistory> WaitInterviewHistoryAsync(IServiceScope scope, int companyId, string projectId,
            int interviewId, Func<InterviewHistory, bool> condition)
        {
            var queries = scope.GetService<DataBaseQueries>();

            Func<InterviewHistory> interviewHistoryProvider =
                () => queries.TryGetLastInterviewHistory(companyId, projectId, interviewId);

            await AssertHelper.WaitForAsync(() => condition(interviewHistoryProvider()));

            return interviewHistoryProvider();
        }

        private static async Task CheckSurveyListOrder(IServiceScope scope, SurveysListItem[] surveyList, int companyId)
        {
            var queries = scope.GetService<DataBaseQueries>();

            var firstSurveyId = await queries.TryGetSurveyIdByProjectIdAsync(companyId, surveyList[0].ProjectId);
            var secondSurveyId = await queries.TryGetSurveyIdByProjectIdAsync(companyId, surveyList[1].ProjectId);
            Assert.True(firstSurveyId > secondSurveyId);
        }
    }
}
