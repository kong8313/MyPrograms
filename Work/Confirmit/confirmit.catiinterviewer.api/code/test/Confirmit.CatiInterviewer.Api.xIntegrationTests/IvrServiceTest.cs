using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.SurveyDesign.Model.Forms;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using Company = Confirmit.NetCore.Cati.TestFramework.Data.Company;
using Interview = Confirmit.NetCore.Cati.TestFramework.Data.Interview;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;
using Survey = Confirmit.NetCore.Cati.TestFramework.Data.Survey;
using DialerService = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services.DialerService;
using Action = Confirmit.NetCore.Cati.TestFramework.Data.Action;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests;

[Collection(TestCollections.DialerSpecificTests)]
public class IvrServiceTest : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>, IAsyncLifetime
{
    private readonly DialerSpecificTestsCollectionFixture _companyNameFixture;
    
    private static SharedSurvey _survey1 = new SharedSurvey { 
        DialingMode = DialingMode.Automatic, 
        OneQuestionPerPage = true,
        Questions =
        [
            new SingleQuestion { Name = "q1", Precodes = "1,2,3", VariableType = VariableDataType.Normal },
            new SingleQuestion { Name = "q2", Precodes = "1,2,3", VariableType = VariableDataType.Normal  },
            new SingleQuestion { Name = "q3", Precodes = "1,2,3", VariableType = VariableDataType.Normal  },
            
        ]
    };
    
    private int _companyId { get; set; }
    public IvrServiceTest(FixtureImp fixture, ITestOutputHelper outputHelper, DialerSpecificTestsCollectionFixture companyNameFixture) : base(outputHelper, fixture)
    {
        _companyNameFixture = companyNameFixture;
    }
    
    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    public async ValueTask DisposeAsync()
    {
        if (_companyId != 0)
        {
            await CleanupIvrAgents(_companyId);
        }
    }
    
    [Fact]
    public async Task IvrAgentNotLoggedIn_ScheduleCall_AgentIsLoggedIn()
    {
        var context = await new TestData
        {
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent} },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            Dialers = [new PredictiveDialer { Tag = "D1" }]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        
        using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            await SendScheduleNotification(scope, context);
            
            await CheckTaskWithPredicateAsync(scope, context.Company.Id, context.Persons["P1"].Id, (dbTask) =>
            {
                if (dbTask == null) return Task.FromResult(false);

                bool isValid = 
                    dbTask.InterviewState == (int)InterviewState.NO_CALLS &&
                    dbTask.LoggedInToDialerState == (int)LoginState.NOT_LOGGED_IN &&
                    dbTask.StatusLogout == (int)LoginState.LOGGED_IN;

                return Task.FromResult(isValid);
            });
        }
    }
    
    [Fact]
    public async Task EnableIVRIsFalse_IVRAgentNotLoggedIn()
    {
        var context = await new TestData
        {
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent} },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", false },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            Dialers = [new PredictiveDialer { Tag = "D1" }]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        
        using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            await SendScheduleNotification(scope, context);
            var task = await scope.GetService<DataBaseQueries>().TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.Null(task);
        }
    }
    
    [Fact]
    public async Task Login_NotLoggedInIvrAgentTryToLoginIntoDeactivatedDialer_AgentIsNotLoggedInToDialer()
    {
        var context = await new TestData
        {
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent}, new Person { Tag = "P2", Password = "CorrectPassword" } },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys = new[] {
                new Survey(_survey1) {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[] {
                        new Interview {
                            Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                        },
                    }
                } 
            },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            Dialers = new[] { new PredictiveDialer() { Tag = "D1", IsActive = false} },
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;

        using (var interviewerScope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            interviewerScope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
            using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                await SendScheduleNotification(scope, context);
                await CheckIvrIsLoggedOut(scope, context);
            }
        }
    }
    
    [Fact]
    public async Task Login_NotLoggedInIvrAgentTryToLoginIntoDeactivatedAndDisconnectedDialer_AgentIsNotLoggedInToDialer()
    {
        var context = await new TestData
        {
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent}, new Person { Tag = "P2", Password = "CorrectPassword" } },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys = new[] {
                new Survey(_survey1) {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[] {
                        new Interview {
                            Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                        },
                    }
                } 
            },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            Dialers = [new PredictiveDialer { Tag = "D1", IsActive = false, IsConnected = false}],
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;

        using (var interviewerScope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            interviewerScope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
            using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                await SendScheduleNotification(scope, context);
                await CheckIvrIsLoggedOut(scope, context);
            }
        }
    }

    [Fact]
    public async Task Interviewing_DialerIsDeactivatedDuringInterview_AgentIsLoggedOut()
    {
        var context = await new TestData
        {
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys = new[] {
                new Survey(_survey1) {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[] {
                        new Interview {
                            Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                        },
                    }
                }
            },
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent }, new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" } },
            Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            scope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
            using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                
                await SendScheduleNotification(scope2, context);
                await CheckIsInterviewing(scope2, context, consoleStateService, "I1");
                using (var supervisorScope = Fixture.CreateScope(await Fixture.CreateSupervisorScopeAsync(context)))
                {
                    var supervisorService = supervisorScope.GetService<ISupervisorClient>();
                    var response = await supervisorService.ChangeDialerAvailability(context.Dialers["D1"].Id, true, false);
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                    
                    await SendScheduleNotification(scope2, context);
                    await CheckIvrIsLoggedOut(scope2, context);
                }
            }
        }
    }

    private async Task CheckIvrIsLoggedOut(IServiceScope scope, TestContext context)
    {
        await CheckTaskWithPredicateAsync(scope, context.Company.Id, context.Persons["P1"].Id,
            dbTask => Task.FromResult(dbTask == null));
    }

    [Fact]
    public async Task Interviewing_DialerIsDeactivatedAndDisconnectedDuringInterview_AgentIsLoggedOut()
    {
        var context = await new TestData
        {
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys = new[] {
                new Survey(_survey1) {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[] {
                        new Interview {
                            Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                        },
                    }
                } 
            },
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent}, 
                              new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword"} },
            Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            scope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
            using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                await SendScheduleNotification(scope2, context);
                await CheckIsInterviewing(scope2, context, consoleStateService, "I1");
                using (var supervisorScope = Fixture.CreateScope(await Fixture.CreateSupervisorScopeAsync(context)))
                {
                    var supervisorService = supervisorScope.GetService<ISupervisorClient>();
                    var response =
                        await supervisorService.ChangeDialerAvailability(context.Dialers["D1"].Id, false, false);
                    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
                    await SendScheduleNotification(scope2, context);

                    await CheckIvrIsLoggedOut(scope2, context);
                }
            }
        }
    }

    private async Task CheckIsInterviewing(IServiceScope scope, TestContext context,
        ConsoleStateService consoleStateService, string interviewTag, string personTag = "P1")
    {
        await CheckTaskWithPredicateAsync(scope, context.Company.Id, context.Persons[personTag].Id,
            async (dbTask) =>
            {
                if (dbTask == null) return await Task.FromResult(false);
                var state = consoleStateService.ConvertFromTask(dbTask);
                var consoleData = consoleStateService.ConvertToDto(state);
                bool isValid =
                    consoleData.Operation.Type == OperationType.Interviewing &&
                    (consoleData.Operation as InterviewingOperationData)?.InterviewId ==
                    context.Interviews[$"S1.{interviewTag}"].Id &&
                    (consoleData.Operation as InterviewingOperationData)?.SurveyName ==
                    context.Surveys["S1"].Data.Name;

                return isValid;
            });
    }

    [Fact]
    public async Task Login_OnNotLoggedInLockedIvrAgent_AgentIsNotLogged()
    {
        var context = await new TestData
        {
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent } },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            Dialers = [new PredictiveDialer { Tag = "D1" }]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            await SetIsLockedForPerson(context.Company.Id, context.Persons["P1"].Id, true);
            
            await SendScheduleNotification(scope, context);
            var task = await scope.GetService<DataBaseQueries>().TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.Null(task);
        }
    }

    [Fact]
    public async Task Lock_OnLoggedInWithoutCallsIvrAgent_AgentIsLoggedOut()
    {
        var context = await new TestData
        {
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent} },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            Dialers = [new PredictiveDialer { Tag = "D1" }]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;

        using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            await SendScheduleNotification(scope, context);
            await CheckTaskWithPredicateAsync(scope, context.Company.Id, context.Persons["P1"].Id, (dbTask) =>
            {
                if (dbTask == null) return Task.FromResult(false);

                bool isValid = 
                    dbTask.InterviewState == (int)InterviewState.NO_CALLS &&
                    dbTask.LoggedInToDialerState == (int)LoginState.NOT_LOGGED_IN &&
                    dbTask.StatusLogout == (int)LoginState.LOGGED_IN;

                return Task.FromResult(isValid);
            });
            var supervisorService = scope.GetService<IMultimodeServiceFactory>().CreateSupervisorService(_companyId);
            await supervisorService.LockPersonBySupervisorAsync(context.Persons["P1"].Id);
            await CheckTaskWithPredicateAsync(scope, context.Company.Id, context.Persons["P1"].Id,
                dbTask => Task.FromResult(dbTask == null));
        }
    }
    
    [Fact]
    public async Task StartInterview_FirstInterviewIsConnected_AgentIsLoggedAndGetFirstInterview()
    {
        var context = await new TestData
        {
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys = new[] {
                new Survey(_survey1) {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[] {
                        new Interview {
                            Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                        },
                    }
                } 
            },
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent}, new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword"}},
            Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            scope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
            using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                //Login Ivr
                await SendScheduleNotification(scope2, context);
                await CheckIsInterviewing(scope2, context, consoleStateService, "I1");
                await CheckIsNoCalls(scope, context.Persons["P1"].Id); 
            }
        }
    }

    private static async Task SendScheduleNotification(IServiceScope scope, TestContext context)
    {
        var response = await scope.GetService<INotifications>().ScheduleAsync(new NotificationData
        {
            CompanyId = context.Company.Id
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task StartInterview_FirstInterviewIsNotConnected_AgentIsLoggedAndGetSecondInterview()
    {
        var context = await new TestData
        {
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys = new[] {
                new Survey(_survey1) {
                    Tag = "S1", Assigns = "P1",
                    Interviews = new[] {
                        new Interview {
                            Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                        },
                        new Interview {
                            Tag = "S1.I2", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                        },
                    }
                } 
            },
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent}, new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword"}},
            Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            scope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.NoReply)
                .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);
            using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                await SendScheduleNotification(scope2, context);
                await CheckIsInterviewing(scope2, context, consoleStateService, "I2");
                await CheckIsNoCalls(scope, context.Persons["P1"].Id); 
            }
        }
    }
    
    [Fact]
    public async Task StartInterview_ProcessSingleInterview_InterviewProcessedAndGetNoCall()
    {
        var context = await new TestData
        {
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys = new[] {
                new Survey(_survey1) {
                       Tag = "S1", Assigns = "P1",
                       Interviews = new[] { 
                           new Interview { 
                               Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                            },
                       }
                } 
            },
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent}, new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword"}},
            Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            var dbQueries = scope.GetService<DataBaseQueries>();
            await dbQueries.SetDialerFeaturesAsync(_companyId, context.Dialers["D1"].Id, "CustomIvrPipeline", false);
            scope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
            using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                await SendScheduleNotification(scope2, context);
                await CheckIsInterviewing(scope2, context, consoleStateService, "I1");
                    
                await CheckIsNoCalls(scope, context.Persons["P1"].Id); 
                
                var queries = scope2.GetService<DataBaseQueries>();
                var lastInterviewHistory = queries.TryGetLastInterviewHistory(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

                Assert.Equal((int)Its.Completed, lastInterviewHistory.ITS ?? -1);
            } 
        }
    }
    
    [Fact]
    public async Task StartInterview_CallDroppedByRespondent_InterviewProcessedAndGetNoCall()
    {
        var context = await new TestData
        {
            Surveys = new[] {
                new Survey(_survey1) {
                       Tag = "S1", Assigns = "P1",
                       Interviews = new[] { 
                           new Interview {
                               Tag = "S1.I1", ITS = (int)Its.FreshSample, DialingMode = DialingMode.Automatic
                           },
                       }
                } 
            },
            Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent}, new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword"}},
            Dialers = new[] { new PredictiveDialer() { Tag = "D1" } },
            Company = new Company() { Name = _companyNameFixture.TestCompanyName },
            
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();

        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {        
            var dbQueries = scope.GetService<DataBaseQueries>();
            await dbQueries.SetDialerFeaturesAsync(_companyId, context.Dialers["D1"].Id, "CustomIvrPipeline", false);
            var personId = context.Persons["P1"].Id;
            scope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
            using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                await SendScheduleNotification(scope2, context);
                await CheckIsInterviewing(scope2, context, consoleStateService, "I1");
                var queries = scope2.GetService<DataBaseQueries>();

                var callId = await queries.GetCallIdBySurveyIdAndInterviewIdAsync(context.Company.Id,
                    context.Surveys["S1"].SurveyId,
                    context.Interviews["S1.I1"].Id);
                var response = await scope2.GetService<INotifications>().CallDroppedByRespondentAsync(new CallDroppedByRespondentNotificationData()
                {
                    CompanyId = _companyId,
                    PersonId = personId,
                    DialerId = context.Dialers["D1"].Id,
                    CampaignId = long.Parse(context.Surveys["S1"].ProjectId.TrimStart('p')),
                    CallId = callId
                });
                Assert.Equal(HttpStatusCode.OK, response.StatusCode); 
                
                await CheckIsNoCalls(scope, personId); 
                var lastInterviewHistory = queries.TryGetLastInterviewHistory(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

                Assert.Equal((int)Its.DroppedByRespondent, lastInterviewHistory.ITS ?? -1);
            } 
        }
    }

    private async Task CheckIsNoCalls(IServiceScope scope, int personId)
    {
        await CheckIsInterviewInSelectedState(scope, personId, InterviewState.NO_CALLS);
    }

    private async Task CheckIsInterviewInSelectedState(IServiceScope scope, int personId, InterviewState state)
    {
        await CheckTaskWithPredicateAsync(scope, _companyId, personId,
            async (dbTask) =>
            {
                if (dbTask == null) return await Task.FromResult(false);
                bool isValid = dbTask.InterviewState == (int)state;

                return isValid;
            });
    }
    
    private async Task CleanupIvrAgents(int companyId)
    {
        var deleteTask = $"DELETE t FROM BvTasks t JOIN BvPerson p ON t.PersonSID = p.SID WHERE p.Type = {(int)AgentType.IvrAgent}";
        var deletePerson = $"DELETE BvPerson WHERE Type = {(int)AgentType.IvrAgent}";
        await using var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(companyId));
        await connection.ExecuteAsync(deleteTask);
        await connection.ExecuteAsync(deletePerson);
    }
    
    private async Task SetIsLockedForPerson(int companyId, int personId, bool isLocked)
    {
        var query = "UPDATE BvPerson SET IsLocked = @IsLocked, LockedDate = GETUTCDATE() WHERE SID = @PersonId";
        using (var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetCatiConnectInfo(companyId)))
        {
            await connection.ExecuteAsync(query, new { PersonId = personId, IsLocked = isLocked });
        }
    }
    
    private async Task CheckTaskWithPredicateAsync(IServiceScope scope, int companyId, int personId, Func<Confirmit.CatiInterviewer.Api.DAL.Models.DbTask, Task<bool>> predicate)
    {
        var timeoutSeconds = 60;
        var endTime = DateTime.UtcNow.AddSeconds(timeoutSeconds);
        var dbQueries = scope.GetService<DataBaseQueries>();
        while (DateTime.UtcNow < endTime)
        {
            var task = await dbQueries.TryGetFullTaskByPersonIdAsync(companyId, personId);

            if (await predicate(task))
            {
                return;
            }

            await Task.Delay(100);
        }

        Assert.Fail($"Task of person {personId} didn't reach the correct state after {timeoutSeconds} seconds.");
    }
    
    [Fact]
    public async Task InternalWarmTransfer_FromLiveAgentToIvr_TransferCompleted()
    {
        var context = await new TestData
        {
            Dialers = [new PredictiveDialer { Tag = "D1" }],
            Company = new Company { Name = _companyNameFixture.TestCompanyName },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys =
            [
                new Survey(_survey1)
                {
                    Tag = "S1", Assigns = "P1",
                    Interviews = 
                    [
                        new Interview {Tag = "S1.I1", RespondentName = "Osama bin laden" }, 
                        new Interview { Tag = "S1.I2" }
                    ]
                }
            ],
            Persons =
            [
                new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, AgentType = AgentType.LiveAgent },
                new Person { Tag = "P2", AgentType = AgentType.IvrAgent, MemberOfGroups = "PG1"}
            ],
            PersonGroups =
            [
                new PersonGroup{Tag = "PG1", Name = "IVR transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromTheSameSurvey}
            ]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();
        
        using (var initiatorScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
        using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            var dbQueries = initiatorScope.GetService<DataBaseQueries>();
            await dbQueries.SetDialerFeaturesAsync(_companyId, context.Dialers["D1"].Id, "CustomIvrPipeline", false);
            
            await SendScheduleNotification(scope2, context);
            
            initiatorScope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected)
                .SetupOutcome("D1", "P1,S1.I2", CallOutcome.Connected);

            var liveInterviewer = initiatorScope.GetService<IInterviewerApi>();

            await liveInterviewer.WaitConfiguringTelephonyStateAsync();
            await liveInterviewer.Commands().ConfigureTelephonyAsync();
            await liveInterviewer.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
            await liveInterviewer.PutIntentsLogoutAsync();
            await liveInterviewer.Commands().StartInternalWarmTransferAsync(context.PersonGroups["PG1"].Data.Name);
            
            await CheckIsInterviewInSelectedState(scope2, context.Persons["P2"].Id, InterviewState.INCOMING_TRANSFER);
            
            await liveInterviewer.Commands().CompleteTransferAsync();
            await liveInterviewer.WaitLoggedOutStateAsync();
            
            await CheckIsInterviewing(scope2, context, consoleStateService, "I1", "P2");
                    
            await CheckIsNoCalls(scope2, context.Persons["P2"].Id); 
                
            var queries = scope2.GetService<DataBaseQueries>();
            var lastInterviewHistory = queries.TryGetLastInterviewHistory(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, lastInterviewHistory.ITS ?? -1);
        }
    }
    
    [Fact]
    public async Task InternalWarmTransfer_FromIvrAgentToLive_TransferCompleted()
    {
        var context = await new TestData
        {
            Dialers = [new PredictiveDialer { Tag = "D1" }],
            Company = new Company { Name = _companyNameFixture.TestCompanyName },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys =
            [
                new Survey
                {
                    DialingMode = DialingMode.Automatic, 
                    OneQuestionPerPage = true,
                    Questions =
                    [
                        new SingleQuestion { Name = "q1", Precodes = "1,2,3", VariableType = VariableDataType.Normal },
                        new InternalTransferAction { Name = "t1", TransferResource = "PG1" },
                        new SingleQuestion { Name = "q2", Precodes = "1,2,3", VariableType = VariableDataType.Normal  },
            
                    ],
                    Tag = "S1", Assigns = "P2",
                    Interviews = 
                    [
                        new Interview { Tag = "S1.I1", RespondentName = "Osama bin laden" }
                    ]
                }
            ],
            Persons =
            [
                new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, AgentType = AgentType.LiveAgent, MemberOfGroups = "PG1" },
                new Person { Tag = "P2", AgentType = AgentType.IvrAgent }
            ],
            PersonGroups =
            [
                new PersonGroup { Tag = "PG1", Name = "Live transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey }
            ]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();
        
        using (var targetScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
        using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            var dbQueries = targetScope.GetService<DataBaseQueries>();
            await dbQueries.SetDialerFeaturesAsync(_companyId, context.Dialers["D1"].Id, "CustomIvrPipeline", false);
            
            var liveInterviewer = targetScope.GetService<IInterviewerApi>();
            
            await SendScheduleNotification(scope2, context);
            
            targetScope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);

            await CheckIsInterviewInSelectedState(scope2, context.Persons["P2"].Id, InterviewState.OUTGOING_TRANSFER);
            
            await liveInterviewer.WaitConfiguringTelephonyStateAsync();
            await liveInterviewer.Commands().ConfigureTelephonyAsync();
            
            await liveInterviewer.WaitInterviewingStateAsync(context.Interviews["S1.I1"]);
            await liveInterviewer.PutIntentsLogoutAsync();
            
            await CheckIsNoCalls(scope2, context.Persons["P2"].Id);
            
            await liveInterviewer.Commands().CompleteInterviewAsync();
            await liveInterviewer.WaitLoggedOutStateAsync();
            
            var queries = scope2.GetService<DataBaseQueries>();
            var lastInterviewHistory = queries.TryGetLastInterviewHistory(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, lastInterviewHistory.ITS ?? -1);
        }
    }

    [Fact]
    public async Task InternalWarmTransfer_DoubleTransferFromIvrAgentToLive_NoLiveAgents_TransferCanceledTwice_InterviewCompleted()
    {
        var context = await new TestData
        {
            Dialers = [new PredictiveDialer { Tag = "D1" }],
            Company = new Company { Name = _companyNameFixture.TestCompanyName },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
                { "Ivr.TransferTimeout", "0000.00:00:05" },
                { "Toggle.UseNewDialerApi", true }
            },
            Surveys =
            [
                new Survey
                {
                    DialingMode = DialingMode.Automatic, 
                    OneQuestionPerPage = true,
                    Questions =
                    [
                        new SingleQuestion { Name = "q1", Precodes = "1,2,3", VariableType = VariableDataType.Normal },
                        new InternalTransferAction { Name = "t1", TransferResource = "PG1" },
                        new InternalTransferAction { Name = "t2", TransferResource = "PG1" },
                        new SingleQuestion { Name = "q2", Precodes = "1,2,3", VariableType = VariableDataType.Normal  },
            
                    ],
                    Tag = "S1", Assigns = "P1",
                    Interviews = 
                    [
                        new Interview { Tag = "S1.I1", RespondentName = "Osama bin laden" }
                    ]
                }
            ],
            Persons =
            [
                new Person { Tag = "P1", AgentType = AgentType.IvrAgent },
                new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Automatic, AgentType = AgentType.LiveAgent, MemberOfGroups = "PG1" }
            ],
            PersonGroups =
            [
                new PersonGroup { Tag = "PG1", Name = "Live transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey }
            ]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();
        
        using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P2"))
        {
            var dbQueries = scope.GetService<DataBaseQueries>();
            
            try
            {
                await dbQueries.SetDialerFeaturesAsync(_companyId, context.Dialers["D1"].Id, "CustomIvrPipeline", false);
                scope.GetService<DialerService>()
                    .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                    .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);
                
                using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
                {
                    await SendScheduleNotification(scope2, context);
                    await CheckIsInterviewing(scope2, context, consoleStateService, "I1");
                    
                    await Task.Delay(TimeSpan.FromSeconds(60));
                    
                    await CheckIsNoCalls(scope, context.Persons["P1"].Id);

                    var queries = scope2.GetService<DataBaseQueries>();
                    var lastInterviewHistory = queries.TryGetLastInterviewHistory(context.Company.Id,
                        context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

                    Assert.Equal((int)Its.Completed, lastInterviewHistory.ITS ?? -1);
                }
            }
            finally
            {
                await dbQueries.RemoveSettingAsync(context.Company.Id, "Ivr.TransferTimeout");
                await dbQueries.RemoveSettingAsync(context.Company.Id, "Ivr.UseNewDialerApi");
            }
        }
    }

    [Fact]
    public async Task InboundDial_IvrAgent_InterviewIsCompleted()
    {
        var context = await new TestData
        {
            Dialers =
            [
                new PredictiveDialer { Tag = "D1", DdiNumbers = [new DdiNumber { Survey = "S1", Number = "11-11-11" }] }
            ],
            Company = new Company { Name = _companyNameFixture.TestCompanyName },
            Surveys =
            [
                new Survey(_survey1)
                {
                    Tag = "S1", Assigns = "P1", InboundBehavior = InboundSurveyBehavior.CreateOnly, SchedulingScript = "SS1"
                }
            ],
            SchedulingScripts = [new SchedulingScript { Tag = "SS1", Action = new Action(Action.Operation.AcceptInboundCall) }],
            Persons = 
            [
                new Person { Tag = "P1", Password = "CorrectPassword", AgentType = AgentType.IvrAgent },
                new Person { Tag = "P2", AgentType = AgentType.LiveAgent }
            ],
            SystemSettings = new Dictionary<string, object>
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
                { "Toggle.EnableInbound", true },
                { "Toggle.EnableInboundForPreviewInPredictiveMode", true },
            }

        }.CreateAsync(Fixture);
        
        _companyId = context.Company.Id;
        var personId = context.Persons["P1"].Id;

        using (var scope2 = await Fixture.CreateConsoleScopeAsync(context, "P2", "D00001"))
        using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            var dbQueries = scope2.GetService<DataBaseQueries>();
            await dbQueries.SetDialerFeaturesAsync(_companyId, context.Dialers["D1"].Id, "CustomIvrPipeline", false);

            await SendScheduleNotification(scope, context);
            await CheckIsNoCalls(scope, personId);
            
            var dialer = scope2.GetService<DialerService>();
            dialer.CreateInboundCall("D1", "11-11-11", "22-22-22");

            await CheckIsInterviewInSelectedState(scope, personId, InterviewState.INTERVIEWING);
            await CheckIsNoCalls(scope, personId); 
            
            Assert.Equal((int)Its.Completed, (await dbQueries.GetInterviewByTelehoneAsync("S1", "22-22-22")).TransientState);
        }
    }
    
    [Fact]
    public async Task InternalWarmTransfer_FromIvrAgentToLive_CallIsDroppedByRespondentReceived_InterviewIsInDroppedByRespondentState()
    {
        var context = await new TestData
        {
            Dialers = [new PredictiveDialer { Tag = "D1" }],
            Company = new Company { Name = _companyNameFixture.TestCompanyName },
            SystemSettings = new Dictionary<string, object>()
            {
                { "Toggle.EnableIVR", true },
                { "Toggle.CatiAgent.IvrThread", true },
            },
            Surveys =
            [
                new Survey
                {
                    DialingMode = DialingMode.Automatic, 
                    OneQuestionPerPage = true,
                    Questions =
                    [
                        new SingleQuestion { Name = "q1", Precodes = "1,2,3", VariableType = VariableDataType.Normal },
                        new InternalTransferAction { Name = "t1", TransferResource = "PG1" },
                        new SingleQuestion { Name = "q2", Precodes = "1,2,3", VariableType = VariableDataType.Normal  },
            
                    ],
                    Tag = "S1", Assigns = "P2",
                    Interviews = 
                    [
                        new Interview { Tag = "S1.I1", RespondentName = "Osama bin laden" }
                    ]
                }
            ],
            Persons =
            [
                new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Automatic, AgentType = AgentType.LiveAgent, MemberOfGroups = "PG1" },
                new Person { Tag = "P2", AgentType = AgentType.IvrAgent }
            ],
            PersonGroups =
            [
                new PersonGroup { Tag = "PG1", Name = "Live transfer group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey }
            ]
        }.CreateAsync(Fixture);
        _companyId = context.Company.Id;
        var consoleStateService = new ConsoleStateService();
        
        using (var targetScope = await Fixture.CreateConsoleScopeAsync(context, "P1", "D00001"))
        using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
        {
            var dbQueries = targetScope.GetService<DataBaseQueries>();
            await dbQueries.SetDialerFeaturesAsync(_companyId, context.Dialers["D1"].Id, "CustomIvrPipeline", false);
            
            await SendScheduleNotification(scope2, context);
            await CheckIsInterviewing(scope2, context, consoleStateService, "I1", "P2");
            
            targetScope.GetService<DialerService>()
                .Setup("D1", "P1", DialerGenerators.Notifications.CallOutcome.Delay, "0")
                .SetupOutcome("D1", "P1,S1.I1", CallOutcome.Connected);

            await CheckIsInterviewInSelectedState(scope2, context.Persons["P2"].Id, InterviewState.OUTGOING_TRANSFER);
            
            var queries = scope2.GetService<DataBaseQueries>();
            var callId = await queries.GetCallIdBySurveyIdAndInterviewIdAsync(context.Company.Id,
                context.Surveys["S1"].SurveyId,
                context.Interviews["S1.I1"].Id);
            var response = await scope2.GetService<INotifications>().CallDroppedByRespondentAsync(new CallDroppedByRespondentNotificationData()
            {
                CompanyId = _companyId,
                PersonId = context.Persons["P2"].Id,
                DialerId = context.Dialers["D1"].Id,
                CampaignId = long.Parse(context.Surveys["S1"].ProjectId.TrimStart('p')),
                CallId = callId
            });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode); 
            
            await CheckIsNoCalls(scope2, context.Persons["P2"].Id);
            
            var lastInterviewHistory = queries.TryGetLastInterviewHistory(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.DroppedByRespondent, lastInterviewHistory.ITS ?? -1);
        }
    }
}
