using System;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Xunit;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http;
using Dapper;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class OperationsTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public OperationsTests(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
        {
        }

        private static SharedSurvey Survey1 = new SharedSurvey();

        private static SharedSurvey Survey2WithRespondentsDynamicCreation = new SharedSurvey
        {
            IsRespondentsDynamicCreationAllowed = true
        };

        [Fact]
        public async Task BreakOperation_PersonGoToBreakAndReturnFromBreak_Ok()
        {
            var context = await new TestData
            {
                Surveys = new[] { new Survey(Survey1) { Tag = "S1", Assigns = "P1" } },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();
                var state = await api.WaitNoCallsStateAsync();

                Assert.Null(state.Intents.BreakTypeId);

                var breakType = state.Settings.BreakTypes.First();
                await api.Commands().UpdateBreakIntentAsync(breakType.Id);

                var breakState = await api.WaitBreakStateAsync();
                Assert.Equal(breakType.Id, breakState.Intents.BreakTypeId);

                await CheckStateAndInterviewStateAndBreakIdValuesInBvTasks(scope, context, string.Empty, InterviewState.WAITING, breakType.Id);

                await api.Commands().UpdateBreakIntentAsync(null);

                state = await api.WaitNoCallsStateAsync();

                Assert.Null(state.Intents.BreakTypeId);
            }
        }

        [Fact]
        public async Task PersonOnNoCallsState_PerformLookupInterview_TimeStateChangedIsNotUpdated()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1) { Tag = "S1", Assigns = "P1" }

                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);


            using var scope = await Fixture.CreateConsoleScopeAsync(context, "P1");
            var api = scope.GetService<IInterviewerApi>();

            var state = await api.WaitNoCallsStateAsync();
 
            await CheckStateAndInterviewStateAndBreakIdValuesInBvTasks(scope, context, string.Empty, InterviewState.NO_CALLS, 0);

            var initionalTimeStateChangedNoCalls =  await GetTimeStateChangedFromBvTasks (scope, context);

            await ForceLookupInterview(context);

            state = await api.WaitNoCallsStateAsync();

            await CheckStateAndInterviewStateAndBreakIdValuesInBvTasks(scope, context, string.Empty, InterviewState.NO_CALLS, 0);
            var timeStateChangedNoCalls =  await GetTimeStateChangedFromBvTasks(scope, context);

            Assert.Equal(timeStateChangedNoCalls, initionalTimeStateChangedNoCalls);

 
            var breakType = state.Settings.BreakTypes.First();
            await api.Commands().UpdateBreakIntentAsync(breakType.Id);
            
            var breakState = await api.WaitBreakStateAsync();
            Assert.Equal(breakType.Id, breakState.Intents.BreakTypeId);

            await CheckStateAndInterviewStateAndBreakIdValuesInBvTasks(scope, context, string.Empty, InterviewState.WAITING, breakType.Id);
            var timeStateChangedWaiting = await GetTimeStateChangedFromBvTasks(scope, context);

            Assert.True(timeStateChangedWaiting > initionalTimeStateChangedNoCalls);
        }

        private async Task ForceLookupInterview(TestContext context)
        {          
            var response = await Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()).GetService<INotifications>().ScheduleAsync(new NotificationData
            {
                CompanyId = context.Company.Id
            });
            Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task SelectingSurveyOperation_PersonWithSurveyAssignmentTaskChoice_SelectInterviewFromChosenSurvey()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"} }
                    },
                    new Survey(Survey2WithRespondentsDynamicCreation)
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S2.I1"} }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingSurveyStateAsync();

                var timeStateChangedAfterLogin = await GetTimeStateChangedFromBvTasks (scope, context);

                await api.Commands().SelectSurveyAsync(context.Surveys["S2"].ProjectId);

                await api.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);

                var timeStateChangedAfterSurveySelected = await GetTimeStateChangedFromBvTasks (scope, context);
                Assert.True(timeStateChangedAfterSurveySelected > timeStateChangedAfterLogin);
            }
        }

        [Fact]
        public async Task SelectingInterviewOperation_TwoSurveysWithInterviews_PersonWithManualMode_StartAndCompleteChosenInterview_SelectingInterviewOperationAgain_StartNewInterview()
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
                            new Interview {Tag = "S1.I1"}
                        }
                    },
                    new Survey(Survey2WithRespondentsDynamicCreation)
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1"},
                            new Interview {Tag = "S2.I2"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" } }

            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitSelectingInterviewStateAsync();

                var timeStateChangedAfterLogin = await GetTimeStateChangedFromBvTasks (scope, context);

                var projectId = context.Surveys["S2"].ProjectId;
                var interviewId = context.Interviews["S2.I1"].Id;

                await api.Commands().SelectInterviewAsync(projectId, interviewId);

                await api.WaitInterviewingStateAsync(context.Interviews["S2.I1"]);

                var timeStateChangedAfterInterview1Selected = await GetTimeStateChangedFromBvTasks (scope, context);
                Assert.True(timeStateChangedAfterInterview1Selected > timeStateChangedAfterLogin);

                await api.Commands().CompleteInterviewAsync();

                state = await api.WaitSelectingInterviewStateAsync();

                var timeStateChangedAfterBackToInterviewSelection = await GetTimeStateChangedFromBvTasks (scope, context);
                Assert.True(timeStateChangedAfterBackToInterviewSelection > timeStateChangedAfterInterview1Selected);

                projectId = context.Surveys["S1"].ProjectId;
                interviewId = context.Interviews["S1.I1"].Id;

                await api.Commands().SelectInterviewAsync(projectId, interviewId);

                await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
            }
        }

        [Fact]
        public async Task PersonWithTaskChoice_SelectTaskChoiceManual_TimeStateChangedIsUpdated()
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
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Choice, TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingTaskChoiceStateAsync();

                var timeStateChangedInitial = await GetTimeStateChangedFromBvTasks (scope, context);

                await api.Commands().SelectTaskChoiceAsync(TaskChoiceMode.Manual);

                await api.WaitSelectingInterviewStateAsync();

                var timeStateChangedAfterChoice = await GetTimeStateChangedFromBvTasks (scope, context);
                Assert.True(timeStateChangedAfterChoice > timeStateChangedInitial);

                var projectId = context.Surveys["S1"].ProjectId;
                var interviewId = context.Interviews["S1.I2"].Id;
                await api.Commands().SelectInterviewAsync(projectId, interviewId);

                await api.WaitInterviewingStateAsync(context.Interviews["S1.I2"]);

                var timeStateChangedAfterInterviewSelected = await GetTimeStateChangedFromBvTasks (scope, context);
                Assert.True(timeStateChangedAfterInterviewSelected > timeStateChangedAfterChoice);
            }
        }

        [Fact]
        public async Task SelectingInterviewOperation_SurveysWithoutInterviews_CreateNewInterview_StartCreatedInterview()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey2WithRespondentsDynamicCreation)
                    {
                        Tag = "S1", Assigns = "P1",
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual
                    }
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingInterviewStateAsync();

                await api.Commands().CreateInterviewAsync(context.Surveys["S1"].ProjectId);

                var state = await api.WaitInterviewingStateAsync();

                Assert.Equal(context.Surveys["S1"].ProjectId, state.Operation.ProjectId);
                Assert.Null(state.Message);
            }
        }

        [Fact]
        public async Task SelectingInterviewOperation_SurveysWithoutInterviewsAndPersonWithManualDialType_CreateNewInterview_StartCreatedInterview()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey2WithRespondentsDynamicCreation)
                    {
                        Tag = "S1", Assigns = "P1",
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.Manual, DialType = DialType.Manual
                    }
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                await api.WaitSelectingInterviewStateAsync();

                await api.Commands().CreateInterviewAsync(context.Surveys["S1"].ProjectId);

                var state = await api.WaitInterviewingStateAsync();

                Assert.Equal(context.Surveys["S1"].ProjectId, state.Operation.ProjectId);
                Assert.Null(state.Message);
            }
        }
        
        [Fact]
        public async Task QuotaClusteringInSurveySelectionModeLimitsNumberOfActiveInterviews()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1,P2", ClusteredQuotaName = "quota1", ClusteredQuotaThreshold = 1,
                        Interviews = new[]
                        {
                            new Interview
                            {
                                Tag = "S1.I1", RespondentName = "TestRespondent1", TelephoneNumber = "123",
                                Data = "q1=1"
                            },
                            new Interview
                            {
                                Tag = "S1.I2", RespondentName = "TestRespondent2", TelephoneNumber = "456",
                                Data = "q1=1"
                            },
                            new Interview
                            {
                                Tag = "S1.I3", RespondentName = "TestRespondent3", TelephoneNumber = "789",
                                Data = "q1=2"
                            },
                        },
                        Questions = new []
                        {
                            new SingleQuestion
                            {
                                Name = "q1",
                                Precodes = "1,2"
                            }
                        },
                        Quotas = new []
                        {
                            new QuotaData
                            {
                                Fields = new []{"q1"}, Name = "quota1",
                                Cells = new []
                                {
                                    new CellData{Values = "q1=1", Limit = 10},
                                    new CellData{Values = "q1=2", Limit = 10},
                                }
                            }
                        }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.SurveyAssignment }
                }

            }.CreateAsync(Fixture);

            using (var scope1 = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            using (var scope2 = await Fixture.CreateConsoleScopeAsync(context, "P2"))
            {
                var api1 = scope1.GetService<IInterviewerApi>();
                var api2 = scope2.GetService<IInterviewerApi>();

                await api1.WaitSelectingSurveyStateAsync();
                await api1.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api1.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                await api2.WaitSelectingSurveyStateAsync();
                await api2.Commands().SelectSurveyAsync(context.Surveys["S1"].ProjectId);
                await api2.WaitInterviewingStateAsync(context.Interviews["S1.I3"]);
            }
        }

        [Fact]
        public async Task ManualTaskChoice_TryToStartInterviewWithTelephoneNumberInBlacklist()
        {
            var context = await new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TelephoneNumber = "(1) 2-3999321"},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample, TelephoneNumber = "499932156"},
                            new Interview {Tag = "S1.I3", ITS = (int) Its.FreshSample, TelephoneNumber = "123456"}
                        },
                        IsTelephoneBlacklistSupported = true
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" }},
                BlacklistItems = new[]
                {
                    new BlacklistItem {Tag = "BLI1", TelephoneNumber = "123999321", Type = BlacklistPatternType.Equal},
                    new BlacklistItem {Tag = "BLI2", TelephoneNumber = "49993", Type = BlacklistPatternType.StartWith},
                }
            }.CreateAsync(Fixture);

            try
            {
                using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
                {
                    var databaseQueries = scope.GetService<DataBaseQueries>();
                    var api = scope.GetService<IInterviewerApi>();

                    var projectId = context.Surveys["S1"].ProjectId;

                    await api.Commands().SelectInterviewAsync(projectId, context.Interviews["S1.I1"].Id);
                    var state = await api.WaitSelectingInterviewStateAsync();
                    Assert.Equal("telephoneNumberInBlacklist", state.Message.Message);
                    var interview = await databaseQueries.GetInterviewAsync("S1.I1");
                    Assert.Equal((int)CallOutcome.Blacklist, interview.TransientState);
                    var call = await databaseQueries.GetCallAsync("S1.I1");
                    if (call != null)//call may be already deleted by background process 
                        Assert.Equal(CallState.ToBeDeleted, call.CallState);

                    await api.Commands().SelectInterviewAsync(projectId, context.Interviews["S1.I2"].Id);
                    await api.WaitSelectingInterviewStateAsync();
                    Assert.Equal("telephoneNumberInBlacklist", state.Message.Message);
                    interview = await databaseQueries.GetInterviewAsync("S1.I2");
                    Assert.Equal((int)CallOutcome.Blacklist, interview.TransientState);
                    call = await databaseQueries.GetCallAsync("S1.I2");
                    if (call != null)//call may be already deleted by background process 
                        Assert.Equal(CallState.ToBeDeleted, call.CallState);

                    await api.Commands().SelectInterviewAsync(projectId, context.Interviews["S1.I3"].Id);
                    await api.WaitInterviewingStateAsync(context.Interviews["S1.I3"]);
                }
            }
            finally
            {
                await RemoveTestPhonesFromBlackList(context.Company.Id, new[] { "123999321", "49993" });
            }
        }

        private async Task RemoveTestPhonesFromBlackList(int companyId, string[] numbers)
        {
            var numbersStr = "'" + string.Join("','", numbers) + "'";
            await using var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(companyId));
            var query = $"DELETE FROM [BvTelephoneBlacklist] WHERE TelephoneNumber in ({numbersStr})";

            await connection.ExecuteAsync(query);
        }

        [Fact]
        public async Task CompleteInterviewWithWrongIts_ItsError()
        {
            var context = await new TestData()
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" }}
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var databaseQueries = scope.GetService<DataBaseQueries>();
                var api = scope.GetService<IInterviewerApi>();

                var projectId = context.Surveys["S1"].ProjectId;

                await api.Commands().SelectInterviewAsync(projectId, context.Interviews["S1.I1"].Id);

                var response = await api.PutIntentsLogoutAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                await api.Commands().CompleteInterviewAsync(0);
                await api.WaitLoggedOutStateAsync();

                var interview = await databaseQueries.GetInterviewAsync("S1.I1");

                Assert.Equal((int)Its.Error, interview.TransientState);
            }
        }
        
        [Fact]
        public async Task CompleteInterviewWithNotDefinedIts_ItsTakenFromSurvey()
        {
            var context = await new TestData
            {
                Surveys = new[]
                {
                    new Survey(Survey1)
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview {Tag = "S1.I1"} }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Password = "CorrectPassword" }
                }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var databaseQueries = scope.GetService<DataBaseQueries>();
                var api = scope.GetService<IInterviewerApi>();

                var projectId = context.Surveys["S1"].ProjectId;
                var interviewingState = await api.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);

                await new HttpClient().GetAsync(interviewingState.Operation.InterviewUrl);

                var response = await api.PutIntentsLogoutAsync();
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                await databaseQueries.SetItsInSurveyAsync(projectId, context.Interviews["S1.I1"].Id, (int)CallOutcome.Busy);
                
                await api.Commands().CompleteInterviewAsync((Its)CallOutcome.NotDefined);
                await api.WaitLoggedOutStateAsync();
                
                var interview = await databaseQueries.GetInterviewAsync("S1.I1");
                Assert.Equal((int)Its.Busy, interview.TransientState);
            }
        }

        private async Task CheckStateAndInterviewStateAndBreakIdValuesInBvTasks(IServiceScope scope, TestContext context, string state, InterviewState interviewState, int breakTypeId)
        {
                
            string realState;
            int realInterviewState;
            int realBreakTypeId;
            var deadline = DateTime.UtcNow.Add(TimeSpan.FromSeconds(15));

            do {
 
                var task = await GetDbTask(scope, context);

                realState = (task.State == null)?string.Empty:task.State; 
                realInterviewState = Convert.ToInt32(task.InterviewState); 
                realBreakTypeId = (task.BreakTypeId == null) ? 0 : Convert.ToInt32(task.BreakTypeId);
                
                await Task.Delay(TimeSpan.FromMilliseconds(50));

            } while (realState != state && 
                    realInterviewState != (int)interviewState && 
                    realBreakTypeId != breakTypeId &&
                    DateTime.UtcNow <= deadline);

            Assert.Equal(state, realState);
            if ((int)interviewState != realInterviewState)
                Assert.Fail($"Task of person {context.Persons["P1"].Data.Name} in state {realInterviewState} didn't reach the correct state {interviewState} after 15 seconds.");
            Assert.Equal(breakTypeId, realBreakTypeId);
            
        }

        private async Task<DateTime> GetTimeStateChangedFromBvTasks(IServiceScope scope, TestContext context)
        {

            var task = await GetDbTask(scope, context);

            return task.TimeStateChanged;
        }

        private static async Task<DbTask> GetDbTask(IServiceScope scope, TestContext context)
        {
            var task = await scope.GetService<DataBaseQueries>()
                .TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);
            return task;
        }
    }
}
