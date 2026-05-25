using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class PredictiveLookupInterviewTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public PredictiveLookupInterviewTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task PredictiveDialing_GoToBreak_ReturnFromBreak_StartInterviewFromDialerOutcome()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey
                {
                    Tag = "S1",
                    ProjectId = "p12345",
                    Interviews = new[] { new Interview { Tag = "S1.I1", RespondentName = "TestRespondent"} }, DialingMode = DialingMode.Predictive,
                    Languages = new[]
                    {
                        new Language { Id = 1, Name = "English", IsDefault = true }
                    }
                } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].IsPredictive.Should().BeTrue();
            dialer.Login.History[0].IsLocal.Should().BeFalse();
            dialer.GoReady.History.Count.Should().Be(1);
            dialer.GoReady.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoReady.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.GoReady.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());

            dialer.GoReady.History.Count.Should().Be(1);

            var breakType = (await console.GetStateAsync()).Settings.BreakTypes.First();
            await console.UpdateBreakIntentAsync("BT1").WaitBreakAsync("BT1");
            dialer.GoNotReady.History.Count.Should().Be(1);
            dialer.GoNotReady.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoNotReady.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.GoNotReady.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.GoNotReady.History[0].BreakName.Should().Be(breakType.Name);

            var internalState = await console.GetInternalStateAsync();
            Assert.False(internalState.Telephony.IsAgentAvailableForInterviewing);

            await console.UpdateBreakIntentAsync((int?)null).WaitAsync();
            dialer.GoReady.History.Count.Should().Be(2);
            dialer.GoReady.History[1].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoReady.History[1].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.GoReady.History[1].AgentId.Should().Be(context.Persons["P1"].Id.ToString());

            internalState = await console.GetInternalStateAsync();
            Assert.True(internalState.Telephony.IsAgentAvailableForInterviewing);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1");
            internalState = await console.GetInternalStateAsync();
            CheckInterviewProperties(internalState);
        }

        [Fact]
        public async Task PredictiveDialing_GoToBreakDuringInterviewing_CompleteInterview_GoToBreak_StartNextInterview()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } }, DialingMode = DialingMode.Predictive } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].IsPredictive.Should().BeTrue();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(1);

            var internalState = await console.GetInternalStateAsync();
            Assert.True(internalState.Telephony.IsAgentAvailableForInterviewing);
            internalState.ActiveOperation().Type.Should()
                .Be(CatiInterviewer.WorkflowEngine.Common.OperationType.PredictiveLookupInterview);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1");

            var breakType = (await console.GetStateAsync()).Settings.BreakTypes.First();
            await console.UpdateBreakIntentAsync("BT1").WaitAsync();
            dialer.GoNotReady.History.Count.Should().Be(0);

            var state = await console.GetStateAsync();
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            await console.CompleteInterviewAsync().WaitBreakAsync("BT1");
            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(false);
            dialer.CompleteCall.History[0].BreakName.Should().Be(breakType.Name);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
            dialer.GoReady.History.Count.Should().Be(1);
            dialer.GoReady.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoReady.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.GoReady.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());

            internalState = await console.GetInternalStateAsync();
            Assert.False(internalState.Telephony.IsAgentAvailableForInterviewing);

            await console.UpdateBreakIntentAsync((int?)null).WaitAsync();
            dialer.GoReady.History.Count.Should().Be(2);
            dialer.GoReady.History[1].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.GoReady.History[1].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.GoReady.History[1].AgentId.Should().Be(context.Persons["P1"].Id.ToString());

            internalState = await console.GetInternalStateAsync();
            Assert.True(internalState.Telephony.IsAgentAvailableForInterviewing);
            internalState.ActiveOperation().Type.Should().Be(CatiInterviewer.WorkflowEngine.Common.OperationType.PredictiveLookupInterview);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I2");
            await console.WaitInterviewAsync("S1.I2");
        }

        [Fact]
        public async Task PredictiveDialing_SendNotifyOutcomeDuringCompletePreviousInterview_Startinterview()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } }, DialingMode = DialingMode.Predictive } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator().Configure(x => x.CompleteCall.Init((s, a) => x.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I2")));

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync();

            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.Login.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.Login.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.Login.History[0].AgentName.Should().Be("PersonName");
            dialer.Login.History[0].AgentType.Should().Be(MultimideManagmentService.AgentType.LiveAgent);
            dialer.Login.History[0].IsPredictive.Should().BeTrue();
            dialer.Login.History[0].IsLocal.Should().BeFalse();

            dialer.GoReady.History.Count.Should().Be(1);

            var internalState = await console.GetInternalStateAsync();
            Assert.True(internalState.Telephony.IsAgentAvailableForInterviewing);
            internalState.ActiveOperation().Type.Should().Be(CatiInterviewer.WorkflowEngine.Common.OperationType.PredictiveLookupInterview);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1");
            await console.CompleteInterviewAsync().WaitInterviewAsync("S1.I2");
            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
        }

        [Fact]
        public async Task PreviewInPredictive()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S1.I1", DialingMode = DialingMode.Preview } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync();
            dialer.Login.History[0].IsPredictive.Should().BeTrue();

            await dialer.SendScreenPopForPreviewDialingModeAsync("D1", "P1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connecting);
                    var subOpr = x.Operation.As<SubOperationData>();
                    subOpr.Type.Should().Be(OperationType.Dialing);
                    subOpr.Status.Should().Be(OperationStatus.Running);
                });

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");

            dialer.CompletePreview.History.Count.Should().Be(1);
            dialer.CompletePreview.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompletePreview.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompletePreview.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            var internalState = await console.GetInternalStateAsync();
            var innerInterviewingState = internalState.ActiveOperation() as InterviewingOperationController.State;
            dialer.CompletePreview.History[0].CallId.Should().Be(innerInterviewingState.Call.Id);
            dialer.CompletePreview.History[0].ContactId.Should().Be(context.Interviews["S1.I1"].Id);
            dialer.CompletePreview.History[0].IsRecording.Should().Be(false);
            dialer.CompletePreview.History[0].PhoneNumber.Should().Be("555-55-55");

            await console.WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    var subOpr = x.Operation.As<DialCompletedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Dialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                    subOpr.PhoneNumber.Should().Be("555-55-55");
                });
        }

        [Fact]
        public async Task PreviewInPredictive_SendScreenPopNotInPredictiveLookupOperation_InterviewFromScreenPopStarted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S1.I1", DialingMode = DialingMode.Preview } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync();
            var innerState = await console.GetInternalStateAsync();
            Assert.Null(innerState.Telephony.LastDialerScreenPopEvent);
            var state = await console.GetStateAsync();
            Assert.Equal(OperationType.ConfiguringTelephony, state.Operation.Type);

            await dialer.SendScreenPopForPreviewDialingModeAsync("D1", "P1", "S1", "S1.I1");
            innerState = await console.GetInternalStateAsync();
            Assert.NotNull(innerState.Telephony.LastDialerScreenPopEvent);

            await console.EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            innerState = await console.GetInternalStateAsync();
            Assert.Null(innerState.Telephony.LastDialerScreenPopEvent);
        }

        [Fact]
        public async Task PredictiveDialing_2PredictiveSurveys_WaitInterviewInFirst_SetChangeSurveyIntent_ChooseSecondSurvey_StartInterviewFromSecondSurvey()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        ProjectId = "p12345",
                        DialingMode = DialingMode.Predictive
                    },
                    new Survey
                    {
                        Tag = "S2",
                        ProjectId = "p54321",
                        Interviews = new[] {new Interview {Tag = "S2.I1", RespondentName = "TestRespondent"}},
                        DialingMode = DialingMode.Predictive
                    },
                },
                Persons = new[]
                    {new Person {Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment}}
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync();
            dialer.GoNotReady.History.Count.Should().Be(0);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().SelectSurveyAsync(context.Surveys["S2"].ProjectId).WaitAsync();
            dialer.GoNotReady.History.Count.Should().Be(1);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S2", "S2.I1");
            await console.WaitInterviewAsync("S2.I1");
            dialer.GoNotReady.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task PreviewInPredictive_CallFromScreenPopNotExist_CompleteCallAndWaitForNextInterview()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S1.I1", DialingMode = DialingMode.Preview } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync();

            await dialer.SendScreenPopForPreviewDialingModeForNonExistCallAsync("D1", "P1", "S1", "S1.I1", 1);

            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompletePreview.History.Count.Should().Be(0);

            var internalState = await console.WaitAsync().GetInternalStateAsync();
            var innerOperationState = internalState.ActiveOperation() as PredictiveLookupInterviewOperationController.State;
        }

        [Fact]
        public async Task PreviewInPredictive_CallFromScreenPopIsLocked_CompleteCallAndWaitForNextInterview()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S1.I1", DialingMode = DialingMode.Preview } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync();

            console.ServiceProvider.GetLocalService<MemoryCallQueries>().LockCallForInterview("S1.I1");

            await dialer.SendScreenPopForPreviewDialingModeAsync("D1", "P1", "S1", "S1.I1");

            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompletePreview.History.Count.Should().Be(0);

            var internalState = await console.WaitAsync().GetInternalStateAsync();
            var innerOperationState = internalState.ActiveOperation() as PredictiveLookupInterviewOperationController.State;
        }

        [Fact]
        public async Task PreviewInPredictive_CallFromScreenPopStatusIsToBeDelete_CompleteCallAndWaitForNextInterview()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S1.I1", DialingMode = DialingMode.Preview } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync();

            console.ServiceProvider.GetLocalService<MemoryCallQueries>().DeleteCallForInterview("S1.I1");

            await dialer.SendScreenPopForPreviewDialingModeAsync("D1", "P1", "S1", "S1.I1");

            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompletePreview.History.Count.Should().Be(0);

            var internalState = await console.WaitAsync().GetInternalStateAsync();
            var innerOperationState = internalState.ActiveOperation() as PredictiveLookupInterviewOperationController.State;
        }

        [Fact]
        public async Task PreviewInPredictive_ManualTaskChoice_ManualDialer_UserWithManualType_StartPreviewInterview()
        {
            var services = new TestData
            {
                Dialers = new Dialer[] { new ManualDialer { Tag = "D1", }, new PredictiveDialer() { Tag = "D2" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[] { new Interview { Tag = "S1.I1", DialingMode = DialingMode.Preview, DialType = DialType.Manual } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.Manual, DialType = DialType.Manual } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            await console.SelectInterviewAsync("S1.I1").WaitAsync().GetStateAsync();
            await console.EnableTelephonyAsync().WaitAsync();

            var dialerId = context.Dialers["D1"].Id;
            dialer.Login.History.Count.Should().Be(1);
            dialer.Login.History[0].DialerId.Should().Be(dialerId);

            consoleData = await console.GetStateAsync();
            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            var operation = consoleData.Operation as InterviewingOperationData;
            Assert.Equal(DialConnectionState.NotConnectedYet, operation.TelephoneConnection);

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    x.Operation.Should().BeNull();
                });

            dialer.SendNumberToAgent.History[0].DialerId.Should().Be(dialerId);
            await console.CompleteInterviewAsync().WaitAsync();
            dialer.CompleteCall.History[0].DialerId.Should().Be(dialerId);
        }
        
        [Fact]
        public async Task PredictiveDialingWithSendGoNotReadyImmediately_BreakIntent_AgentNotReady_NoBreakIntent_AgentReady()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", ProjectId = "p12345", Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } }, DialingMode = DialingMode.Predictive } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Toggle.SendGoNotReadyImmediately", true },
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitAsync();

            dialer.Login.History.Count.Should().Be(1);

            dialer.GoReady.History.Count.Should().Be(1);
            dialer.GoNotReady.History.Count.Should().Be(0);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1");

            await console.UpdateBreakIntentAsync("BT1").WaitAsync();
            dialer.GoReady.History.Count.Should().Be(1);
            dialer.GoNotReady.History.Count.Should().Be(1);

            await console.UpdateBreakIntentAsync((int?)null).WaitAsync();
            dialer.GoReady.History.Count.Should().Be(2);
            dialer.GoNotReady.History.Count.Should().Be(1);
            
            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();
            dialer.GoReady.History.Count.Should().Be(2);
            dialer.GoNotReady.History.Count.Should().Be(2);
            
            await console.UpdateBreakIntentAsync("BT1").WaitAsync();
            dialer.GoReady.History.Count.Should().Be(2);
            dialer.GoNotReady.History.Count.Should().Be(2);
            await console.UpdateBreakIntentAsync((int?)null).WaitAsync();
            dialer.GoReady.History.Count.Should().Be(2);
            dialer.GoNotReady.History.Count.Should().Be(2);
            
            await console.UpdateSelectTaskChoiceIntentAsync(false).WaitAsync();
            dialer.GoReady.History.Count.Should().Be(3);
            dialer.GoNotReady.History.Count.Should().Be(2);

            await console.SetPendingLogoutAsync();
            dialer.GoReady.History.Count.Should().Be(3);
            dialer.GoNotReady.History.Count.Should().Be(3);
            
            await console.UpdateBreakIntentAsync("BT1").WaitAsync();
            dialer.GoReady.History.Count.Should().Be(3);
            dialer.GoNotReady.History.Count.Should().Be(3);
        }

        private static void CheckInterviewProperties(ConsoleState state)
        {
            var operation = (state.Workflow as InterviewingWorkflowController.State).Operation as InterviewingOperationController.State;
            Assert.Equal("http://testcati/interviewurl?l=1", operation.InterviewUrl);
            Assert.NotEqual(0, operation.RecordingId);
            Assert.Equal(1, operation.Language.Id);
            Assert.Equal("TestRespondent", operation.Interview.RespondentName);
            Assert.Equal(1, operation.Interview.TimezoneId);
            Assert.Equal("01234567890", operation.Interview.PhoneNumber);
            Assert.NotNull(state.ActiveCall);
        }
    }
}
