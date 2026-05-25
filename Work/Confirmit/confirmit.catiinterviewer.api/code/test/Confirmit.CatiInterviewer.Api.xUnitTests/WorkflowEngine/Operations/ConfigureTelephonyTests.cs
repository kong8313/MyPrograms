using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class ConfigureTelephonyTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public ConfigureTelephonyTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task EnableTelephony_SurveySelectionTaskChoice_Login2DialerIsSuccesed()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].AgentExtension.Should().Be("123extNum");
            dialer.Login.History[0].IsPredictive.Should().BeFalse();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitInterviewAsync("S1.I1");
            dialer.SetGroups.History.Count.Should().Be(0);
            dialer.GoReady.History.Count.Should().Be(1);
            dialer.GoReady.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoReady.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.GoReady.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();
        }

        [Fact]
        public async Task EnableTelephony_SurveySelectionTaskChoice_PredicitveLogin2DialerIsSuccesed()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1" }, new PersonGroup() { Tag = "PG2" }, new PersonGroup() { Tag = "PG3" } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1", MemberOfGroups = "PG1,PG3" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(12345);
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].AgentExtension.Should().Be("123extNum");
            dialer.Login.History[0].IsPredictive.Should().BeTrue();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitAsync();

            dialer.SetGroups.History.Count.Should().Be(1);
            dialer.GoReady.History.Count.Should().Be(1);
            dialer.SetGroups.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.SetGroups.History[0].CampaignId.Should().Be(12345);
            dialer.SetGroups.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.SetGroups.History[0].Groups.Should().BeEquivalentTo(new[]{
                context.PersonGroups["PG1"].Id,
                context.PersonGroups["PG3"].Id
            });
            dialer.GoReady.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoReady.History[0].CampaignId.Should().Be(12345);
            dialer.GoReady.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");

            await console.WaitInterviewAsync("S1.I1");
            dialer.SetGroups.History.Count.Should().Be(1);
            dialer.GoReady.History.Count.Should().Be(1);

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();
        }

        [Fact]
        public async Task EnableTelephony_IsDynamicExtensionNumberIsNotAllowed_Login2DialerIsSuccesedWithExtensionNumberFromStationId()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsDynamicExtensionNumberAllowedForRemoteAgents = false } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync("D00123").WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeFalse();
                });

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].AgentExtension.Should().Be("123");
            dialer.Login.History[0].IsPredictive.Should().BeFalse();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitInterviewAsync("S1.I1");

            dialer.GoReady.History.Count.Should().Be(1);
            dialer.SetGroups.History.Count.Should().Be(0);

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();
        }

        [Fact]
        public async Task EnableTelephony_AutomaticTaskChoice_Login2DialerIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey { Tag = "S1", Assigns = "P1", Interviews = new[] { new Interview { Tag = "S1.I1" } } },
                    new Survey { Tag = "S2", Assigns = "P1", Interviews = new[] { new Interview { Tag = "S2.I1" } } }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].AgentExtension.Should().Be("123extNum");
            dialer.Login.History[0].IsPredictive.Should().BeFalse();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitInterviewAsync("S1.I1");

            dialer.GoReady.History.Count.Should().Be(1);

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();
        }

        /// <summary>
        /// Invade dialer send AgentState.NotReady when starting the Login process and then AgentState.LoggedIn when login has been completed.
        /// </summary>
        [Fact]
        public async Task EnableTelephony_AutomaticTaskChoice_SimulateInvadeDialerLoginNotifications_LoginCompletedAfterLoggedInState()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey { Tag = "S1", Assigns = "P1", Interviews = new[] { new Interview { Tag = "S1.I1" } } },
                    new Survey { Tag = "S2", Assigns = "P1", Interviews = new[] { new Interview { Tag = "S2.I1" } } }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x =>
                x.Login.Init(async (s, a) =>
                {
                    await s.SendAgentStateAsync(a, AgentState.NOTREADY);
                    return (int)DialerErrorCode.Success;
                }));

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            var dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.NOT_LOGGED_IN);
            dbTask.DialerId.Should().Be(0);

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGING_IN);
            dbTask.DialerId.Should().Be(context.Dialers["D1"].Id);

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].AgentExtension.Should().Be("123extNum");
            dialer.Login.History[0].IsPredictive.Should().BeFalse();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync("P1", AgentState.LOGGEDIN);

            await console.WaitInterviewAsync("S1.I1");

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.DiallingMode.Should().Be((int)DialingMode.Preview);
            dbTask.DialerId.Should().Be(context.Dialers["D1"].Id);
        }
        
        
        /// <summary>
        /// Invade dialer can assign another dialerId when logging in interviewer, updated dialerId it is returned in NotifyAgentState
        /// </summary>
        [Fact]
        public async Task EnableTelephony_AutomaticTaskChoice_SimulateInvadeDialerLoginNotificationsWithUpdatedDialerId_SuppliedDialerIdIsUsed()
        {
            var services = new TestData
            {
                Dialers = new[]
                {
                    new Dialer { Tag = "D1", Id = 1, DialType = DialType.Automatic},
                    new Dialer { Tag = "D2", Id = 2, DialType = DialType.Automatic },
                    new Dialer { Tag = "D3", Id = 3, DialType = DialType.Automatic }
                },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, 
                    Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" }
                }
            }.Create().InitializeServices(_outputHelper);

            const int dialerIdChosenByDialer = 2;
            
            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x =>
                x.Login.Init(async (s, a) =>
                {
                    await s.SendAgentStateAsync(dialerIdChosenByDialer, int.Parse(a.AgentId), a.CampaignId, AgentState.NOTREADY);
                    return (int)DialerErrorCode.Success;
                }));

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            var dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.NOT_LOGGED_IN);
            dbTask.DialerId.Should().Be(0);

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGING_IN);
            
            var campaignId = Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId);

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync(dialerIdChosenByDialer, context.Persons["P1"].Id, campaignId, AgentState.LOGGEDIN);
            
            await console.WaitAsync();
            
            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.DiallingMode.Should().Be((int)DialingMode.Predictive);
            dbTask.DialerId.Should().Be(dialerIdChosenByDialer);
            
            dialer.SetGroups.History.Count.Should().Be(1);
            dialer.SetGroups.History[0].DialerId.Should().Be(dialerIdChosenByDialer);
        }
        
        [Fact]
        public async Task EnableTelephony_AutomaticTaskChoice_SimulateInvadeDialerLoginNotificationsWithWrongUpdatedDialerId_DialerIdIsNotChanged()
        {
            var services = new TestData
            {
                Dialers = new[]
                {
                    new Dialer { Tag = "D1", Id = 1, DialType = DialType.Automatic},
                    new Dialer { Tag = "D2", Id = 2, DialType = DialType.Automatic },
                    new Dialer { Tag = "D3", Id = 3, DialType = DialType.Automatic }
                },
                Surveys = new[]
                {
                    new Survey { Tag = "S1", Assigns = "P1", Interviews = new[] { new Interview { Tag = "S1.I1" } } },
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create().InitializeServices(_outputHelper);

            const int dialerIdChosenByDialer = 200;
            
            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x =>
                x.Login.Init(async (s, a) =>
                {
                    await s.SendAgentStateAsync(dialerIdChosenByDialer, int.Parse(a.AgentId), a.CampaignId, AgentState.NOTREADY);
                    return (int)DialerErrorCode.Success;
                }));

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            var dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.NOT_LOGGED_IN);
            dbTask.DialerId.Should().Be(0);

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGING_IN);
            
            var campaignId = Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId);

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync(dialerIdChosenByDialer, context.Persons["P1"].Id, campaignId, AgentState.LOGGEDIN);

            await console.WaitInterviewAsync("S1.I1");

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.DiallingMode.Should().Be((int)DialingMode.Preview);
            dbTask.DialerId.Should().Be(1);
        }
        
        [Fact]
        public async Task EnableTelephony_AutomaticTaskChoice_SimulateInvadeDialerLoginNotificationsWithDialerIdWithInvalidDialType_DialerIdIsNotChanged()
        {
            var services = new TestData
            {
                Dialers = new[]
                {
                    new Dialer { Tag = "D1", Id = 1, DialType = DialType.Automatic},
                    new Dialer { Tag = "D2", Id = 2, DialType = DialType.Automatic },
                    new Dialer { Tag = "D3", Id = 3, DialType = DialType.Manual }
                },
                Surveys = new[]
                {
                    new Survey { Tag = "S1", Assigns = "P1", Interviews = new[] { new Interview { Tag = "S1.I1" } } },
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create().InitializeServices(_outputHelper);

            const int dialerIdChosenByDialer = 3;
            
            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x =>
                x.Login.Init(async (s, a) =>
                {
                    await s.SendAgentStateAsync(dialerIdChosenByDialer, int.Parse(a.AgentId), a.CampaignId, AgentState.NOTREADY);
                    return (int)DialerErrorCode.Success;
                }));

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            var dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.NOT_LOGGED_IN);
            dbTask.DialerId.Should().Be(0);

            await console.EnableTelephonyAsync("123extNum").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.LoginToDialer);
                });

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGING_IN);
            
            var campaignId = Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId);

            dialer.GoReady.History.Count.Should().Be(0);

            await dialer.SendAgentStateAsync(dialerIdChosenByDialer, context.Persons["P1"].Id, campaignId, AgentState.LOGGEDIN);

            await console.WaitInterviewAsync("S1.I1");

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeTrue();
            state.Telephony.IsDialerAvailable.Should().BeTrue();

            dbTask = await console.GetDbTaskAsync();
            dbTask.StatusLogout.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.LoggedInToDialerState.Should().Be((byte)LoginState.LOGGED_IN);
            dbTask.DiallingMode.Should().Be((int)DialingMode.Preview);
            dbTask.DialerId.Should().Be(1);
        }

        [Fact]
        public async Task EnableTelephony_AutomaticTaskChoiceAndNoSurveysWithTelephony_TelephonyConfigurationPhaseIsSkipped()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey { Tag = "S1", DialingMode = DialingMode.Manual, Interviews = new[] { new Interview { Tag = "S1.I1" } } },
                    new Survey { Tag = "S2", DialingMode = DialingMode.Manual, Interviews = new[] { new Interview { Tag = "S2.I1" } } }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Automatic } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitInterviewAsync("S1.I1");

            dialer.Login.History.Count.Should().Be(0);

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeFalse();
            state.Telephony.IsDialerAvailable.Should().BeFalse();
        }

        [Fact]
        public async Task DisableTelephony_SurveySelectionTaskChoice_Login2DialerIsNotCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init());

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            await console.DisableTelephonyAsync().WaitInterviewAsync("S1.I1");

            dialer.Login.History.Count.Should().Be(0);
            dialer.GoReady.History.Count.Should().Be(0);

            var state = await console.GetStateAsync();
            state.Telephony.LoggedInToDialer.Should().BeFalse();
            state.Telephony.IsDialerAvailable.Should().BeTrue();

        }

        [Fact]
        public async Task EnableTelephony_ExceptionErrorOnDialerLogin_GoBackToEditConfigurationStateWithErrorMessage()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init((s, a) => Task.FromResult((int)DialerErrorCode.Exception)));

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            var state = await console.EnableTelephonyAsync("123extNum").WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>().GetStateAsync();

            state.Message.Severity.Should().Be(Severity.Error);
            state.Message.Message.Should().Be(MessageCode.TelephonyProblem);
            state.Message.Parameters.Should().Contain("code", "Exception");

            dialer.Login.History.Count.Should().Be(1);
            dialer.GoReady.History.Count.Should().Be(0);

            state.Telephony.LoggedInToDialer.Should().BeFalse();
            state.Telephony.IsDialerAvailable.Should().BeFalse();
        }

        [Fact]
        public async Task EnableTelephony_AgentAlreadyLoggedInOnDialerLogin_LoginIsContinuedWithGoReadyCallAndWarningMessage()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.Login.Init((s, a) => Task.FromResult((int)DialerErrorCode.AgentAlreadyLoggedIn)));

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            await console.EnableTelephonyAsync("123extNum").WaitInterviewAsync("S1.I1");

            var state = await console.GetStateAsync();

            state.Message.Severity.Should().Be(Severity.Warning);
            state.Message.Message.Should().Be(MessageCode.AgentAlreadyLoggedInToDialer);
            state.Message.Parameters.Should().Contain("dialerId", context.Dialers["D1"].Id.ToString());

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].AgentExtension.Should().Be("123extNum");
            dialer.Login.History[0].IsPredictive.Should().BeFalse();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(1);
            dialer.GoReady.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoReady.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.GoReady.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());

        }

        [Fact]
        public async Task EnableTelephony_ExceptionErrorOnGoReadyDuringLoginToDialerProcess_GoBackToEditConfigurationStateWithErrorMessage()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Login.Init((s, a) => Task.FromResult((int)DialerErrorCode.AgentAlreadyLoggedIn));
                x.GoReady.Init((s, a) => Task.FromResult((int)DialerErrorCode.Forbidden));
            });

            await console.LoginAsync().WaitAsync()
                .CheckOperationAsync<ConfiguringTelephonyOperationData>(x =>
                {
                    x.IsExtensionNumberEditable.Should().BeTrue();
                });

            var state = await console.EnableTelephonyAsync("123extNum").WaitAsync().CheckOperationAsync<ConfiguringTelephonyOperationData>().GetStateAsync();

            state.Message.Severity.Should().Be(Severity.Error);
            state.Message.Message.Should().Be(MessageCode.TelephonyProblem);
            state.Message.Parameters.Should().Contain("code", "Forbidden");

            dialer.Login.History.Count.Should().Be(1);
            dialer.GoReady.History.Count.Should().Be(1);

            state.Telephony.LoggedInToDialer.Should().BeFalse();
            state.Telephony.IsDialerAvailable.Should().BeFalse();
        }

        [Fact]
        public async Task ChangeSurvey_DialerDoesnotSupportChangeCampaign_ReloginToDialerIsExecuted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = true } },
                Surveys = new[] { new Survey { Tag = "S1" }, new Survey { Tag = "S2", Interviews = new[] { new Interview { Tag = "S2.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().SelectSurveyAsync(context.Surveys["S2"].ProjectId).WaitInterviewAsync("S2.I1");

            dialer.Login.History.Count.Should().Be(2);
            dialer.Logout.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task ChangeSurvey_DialerSupportsChangeCampaign_SetCampaignIsExecuted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = false } },
                Surveys = new[] { new Survey { Tag = "S1" }, new Survey { Tag = "S2", Interviews = new[] { new Interview { Tag = "S2.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);
            dialer.SetCampaign.History.Count.Should().Be(0);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().SelectSurveyAsync(context.Surveys["S2"].ProjectId).WaitInterviewAsync("S2.I1");

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);
            dialer.SetCampaign.History.Count.Should().Be(1);

            dialer.SetCampaign.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.SetCampaign.History[0].AgentId.Should().Be(context.Persons["P1"].Id);
            dialer.SetCampaign.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S2"].ProjectId));
        }

        [Fact]
        public async Task ChangeSurvey_DialerSupportsChangeCampaignButDialingModeIsChangedToPredicitve_ReloginToDialerIsExecuted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = false } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview }, new Survey { Tag = "S2", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S2.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().SelectSurveyAsync(context.Surveys["S2"].ProjectId);
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S2", "S2.I1");
            await console.WaitInterviewAsync("S2.I1");

            dialer.Login.History.Count.Should().Be(2);
            dialer.Logout.History.Count.Should().Be(1);

            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Logout.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[1].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S2"].ProjectId));
        }

        [Fact]
        public async Task ChangeSurveyWithErrorOnSetCampaign_DialerSupportsChangeCampaign_ErrorState()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = false } },
                Surveys = new[] { new Survey { Tag = "S1" }, new Survey { Tag = "S2", Interviews = new[] { new Interview { Tag = "S2.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x =>
           {
               x.SetCampaign.Init((s, a) => Task.FromResult((int)DialerErrorCode.Forbidden));
           });

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);
            dialer.SetCampaign.History.Count.Should().Be(0);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().SelectSurveyAsync(context.Surveys["S2"].ProjectId).WaitErrorAsync(Incidents.ConfigureTelephony, MessageCode.TelephonyProblem);

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);
            dialer.SetCampaign.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task ChangeSurveyWithErrorOnLogout_DialerSupportsChangeCampaignButDialingModeIsChangedToPredicitve_ErrorState()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = false } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview }, new Survey { Tag = "S2", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S2.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Logout.Init((s, a) => Task.FromResult((int)DialerErrorCode.Forbidden));
            });

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().SelectSurveyAsync(context.Surveys["S2"].ProjectId).WaitErrorAsync(Incidents.ConfigureTelephony, MessageCode.TelephonyProblem);

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task ChangeSurveyWithErrorOnRelogin_DialerSupportsChangeCampaignButDialingModeIsChangedToPredicitve_ErrorState()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = false } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview }, new Survey { Tag = "S2", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S2.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Login.Init((s, a) => x.Login.History.Count == 1 ? s.SendReadyAgentStateAsync(a) : Task.FromResult((int)DialerErrorCode.Forbidden));
            });

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().SelectSurveyAsync(context.Surveys["S2"].ProjectId).WaitErrorAsync(Incidents.ConfigureTelephony, MessageCode.TelephonyProblem);

            dialer.Login.History.Count.Should().Be(2);
            dialer.Logout.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task LoginToDialer_InterviewerEnterWrongExtensionNumber_DialerReturnLoggedOut()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            services.GetDialerSimulator().Configure(x => x.Login.Init((s, a) => s.SendLoggedOutAgentStateAsync(a)));

            var state = await console.LoginAsync().WaitAsync().GetInternalStateAsync();
            state.ActiveOperation().Type.Should().Be(CatiInterviewer.WorkflowEngine.Common.OperationType.EditTelephonyConfiguration);

            state = await console.EnableTelephonyAsync("WrongExtensionNumber").WaitAsync().GetInternalStateAsync();
            state.ActiveOperation().Type.Should().Be(CatiInterviewer.WorkflowEngine.Common.OperationType.EditTelephonyConfiguration);
            Assert.Equal("wrongExtensionOrTelephoneNumber", state.Message.MessageCode);

            state = await console.EnableTelephonyAsync("WrongExtensionNumber").WaitAsync().GetInternalStateAsync();
            state.ActiveOperation().Type.Should().Be(CatiInterviewer.WorkflowEngine.Common.OperationType.EditTelephonyConfiguration);
            Assert.Equal("wrongExtensionOrTelephoneNumber", state.Message.MessageCode);
        }
    }
}
