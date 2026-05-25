using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using FluentAssertions;
using Xunit;

using OperationStatus = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationStatus;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class OutgoingTransferTests
    {
        public OutgoingTransferTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task StartTransfer_PreviewInterviewIsNotDialed_CommandUnavailable()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);


            var state = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1").GetStateAsync();

            state.Commands.Should().NotContain(x => x.Name == "TransferStart");
        }

        [Fact]
        public async Task StartInternalColdTransfer_PreviewInterviewIsConnected_GroupNotExists()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartInternalColdTransferAsync("unknownGroup").WaitInterviewAsync("S1.I1");

            var state = await console.GetStateAsync();
            var operation = await console.GetOperationAsync<InterviewingOperationData>();

            operation.Operation.Type.Should().Be(OperationType.Transfering);
            operation.Operation.Status.Should().Be(OperationStatus.Failed);

            state.Message.Should().NotBeNull();
            state.Message.Severity.Should().Be(Severity.Error);
            state.Message.Message.Should().Be(MessageCode.InterviewerGroupNotFound);
            state.Message.Parameters.Should().Contain("groupName", "unknownGroup");
            
            await console.CompleteInterviewAsync().WaitAsync();
            dialer.CompleteCall.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task StartInternalColdTransfer_PreviewInterviewIsConnectedButCallTransferIsNotEnabledForBbcc_StartTransferCommandIsNotAvailable()
        {
            var services = new TestData
            {
                SystemSettings = { { "Toggle.BBCC.EnableCallTransfer", "False" } },
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            (await console.GetStateAsync()).Commands.SingleOrDefault(x => x.Name == "TransferStart").Should().BeNull();
        }

        [Fact]
        public async Task StartInternalColdTransfer_PreviewInterviewIsConnectedButCallTransferIsEnabledForBbcc_StartTransferCommandIsAvailable()
        {
            var services = new TestData
            {
                SystemSettings = { { "Toggle.BBCC.EnableCallTransfer", "True" } },
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            (await console.GetStateAsync()).Commands.SingleOrDefault(x => x.Name == "TransferStart").Should().NotBeNull();
        }

        [Fact]
        public async Task StartInternalColdTransfer_PreviewInterviewIsConnected_TransferIsCompleted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartInternalColdTransferAsync("Internal group").WaitInterviewAsync("S1.I2");

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(0);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.TransferStart.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferStart.History[0].AgentId.Should().Be(context.Persons["P1"].Id);
            dialer.TransferStart.History[0].TransferId.Should().NotBeNullOrWhiteSpace();
            dialer.TransferStart.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferStart.History[0].TransferType.Should().Be(MultimideManagmentService.TransferType.InternalCold);

            dialer.TransferSetConnectionState.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetConnectionState.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetConnectionState.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetConnectionState.History[0].State.Should().Be(MultimideManagmentService.ConnectionState.TargetToRespondent);

            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
            dialer.CompleteCall.History[0].BreakName.Should().BeNull();
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be((int)CallOutcome.InternalTransfer);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("InternalTransfer");

            console.CallQueries.Calls["S1.I1"].CallState.Should().Be(CallState.Scheduled);
            console.CallQueries.Calls["S1.I1"].ResourceType.Should().Be(CallExplicitType.PersonOrPersonGroup);
            console.CallQueries.Calls["S1.I1"].Resource.Should().Be(context.PersonGroups["PG1"].Id);
            console.CallQueries.Calls["S1.I1"].Priority.Should().Be(2000);
        }

        [Fact]
        public async Task StartInternalColdTransfer_PredictiveInterviewIsConnected_TransferIsCompleted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync();
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1").StartInternalColdTransferAsync("Internal group").WaitAsync().CheckOperationAsync<SimpleOperationData>(
                operation =>
                {
                    operation.Type.Should().Be(OperationType.Waiting);
                    operation.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
                });

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(1);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.TransferStart.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferStart.History[0].AgentId.Should().Be(context.Persons["P1"].Id);
            dialer.TransferStart.History[0].TransferId.Should().NotBeNullOrWhiteSpace();
            dialer.TransferStart.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferStart.History[0].TransferType.Should().Be(MultimideManagmentService.TransferType.InternalCold);

            dialer.TransferSetTarget.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetTarget.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetTarget.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetTarget.History[0].TargetType.Should().Be(MultimideManagmentService.TargetType.AgentGroup);
            dialer.TransferSetTarget.History[0].TargetResource.Should().Be(console.Context.PersonGroups["PG1"].Id.ToString());
            dialer.TransferSetTarget.History[0].BorrowAgentsFromAllCampaigns.Should().Be(false);

            dialer.TransferSetConnectionState.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetConnectionState.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetConnectionState.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetConnectionState.History[0].State.Should().Be(MultimideManagmentService.ConnectionState.TargetToRespondent);

            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
            dialer.CompleteCall.History[0].BreakName.Should().BeNull();
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be((int)CallOutcome.InternalTransfer);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("InternalTransfer");

            console.CallQueries.Calls["S1.I1"].CallState.Should().Be(CallState.LoadedToDialerPredictively);
            console.CallQueries.Calls["S1.I1"].ResourceType.Should().Be(CallExplicitType.PersonOrPersonGroup);
            console.CallQueries.Calls["S1.I1"].Resource.Should().Be(context.PersonGroups["PG1"].Id);
            console.CallQueries.Calls["S1.I1"].Priority.Should().Be(2000);
        }

        [Fact]
        public async Task StartInternalColdTransfer_TransferOnGroup_TransferIsCompleted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group", TransferBehavior = TransferGroupBehavior.DeliverCallsFromOtherSurvey } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync();
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1").StartInternalColdTransferAsync("Internal group").WaitAsync().CheckOperationAsync<SimpleOperationData>(
                operation =>
                {
                    operation.Type.Should().Be(OperationType.Waiting);
                    operation.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
                });

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(1);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.TransferSetTarget.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetTarget.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetTarget.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetTarget.History[0].TargetType.Should().Be(MultimideManagmentService.TargetType.AgentGroup);
            dialer.TransferSetTarget.History[0].TargetResource.Should().Be(console.Context.PersonGroups["PG1"].Id.ToString());
            dialer.TransferSetTarget.History[0].BorrowAgentsFromAllCampaigns.Should().Be(true);
        }

        [Fact]
        public async Task StartExternalColdTransfer_PreviewInterviewIsConnected_TransferIsCompleted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartExternalColdTransferAsync("10-20-30").WaitAsync();

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                var operation = x.Operation.Should().BeOfType<OutgoingTransferCompletedOperationData>().Subject;
                operation.Should().NotBeNull();
                operation.Type.Should().Be(OperationType.Transfering);
                operation.Status.Should().Be(OperationStatus.Completed);
                operation.Options.Type.Should().Be(TransferType.ExternalCold);
                operation.Options.Resource.Should().Be("10-20-30");
                operation.Options.Initiator.Should().Be(TransferInitiator.Manual);
            });

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(1);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(1);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(0);

            dialer.TransferStart.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferStart.History[0].AgentId.Should().Be(context.Persons["P1"].Id);
            dialer.TransferStart.History[0].TransferId.Should().NotBeNullOrWhiteSpace();
            dialer.TransferStart.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferStart.History[0].TransferType.Should().Be(MultimideManagmentService.TransferType.ExternalCold);

            dialer.TransferSetTarget.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetTarget.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetTarget.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetTarget.History[0].TargetType.Should().Be(MultimideManagmentService.TargetType.External);
            dialer.TransferSetTarget.History[0].TargetResource.Should().Be("10-20-30");
            dialer.TransferSetTarget.History[0].BorrowAgentsFromAllCampaigns.Should().Be(false);

            dialer.TransferSetConnectionState.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetConnectionState.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetConnectionState.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetConnectionState.History[0].State.Should().Be(MultimideManagmentService.ConnectionState.TargetToRespondent);

            dialer.TransferComplete.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferComplete.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferComplete.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
        }

        [Fact]
        public async Task StartInternalWarmTransfer_PreviewInterviewIsConnected_TransferIsStarted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Respondent name" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartInternalWarmTransferAsync("Internal group").WaitAsync();

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                var operation = x.Operation.Should().BeOfType<OutgoingTransferOperationData>().Subject;

                operation.Type.Should().Be(OperationType.Transfering);
                operation.Status.Should().Be(OperationStatus.Running);
                operation.Initialized.Should().Be(true);
                operation.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);

                operation.Options.Type.Should().Be(TransferType.InternalWarm);
                operation.Options.Resource.Should().Be("Internal group");
                operation.Options.Initiator.Should().Be(TransferInitiator.Manual);

                operation.Initiator.ParticipantType.Should().Be(ParticipantType.Agent);
                operation.Initiator.Resource.Should().Be("Initiator name");
                operation.Initiator.DialingState.Should().Be(DialingState.Connected);
                operation.Initiator.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

                operation.Respondent.ParticipantType.Should().Be(ParticipantType.External);
                operation.Respondent.Resource.Should().Be("Respondent name");
                operation.Respondent.DialingState.Should().Be(DialingState.Connected);
                operation.Respondent.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

                operation.Target.ParticipantType.Should().Be(ParticipantType.AgentGroup);
                operation.Target.Resource.Should().Be("Internal group");
                operation.Target.DialingState.Should().Be(DialingState.Waiting);
                operation.Target.DialingStateOutcome.Should().Be(DialingStateOutcome.NotDefined);
            });

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(0);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(0);

            dialer.TransferStart.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferStart.History[0].AgentId.Should().Be(context.Persons["P1"].Id);
            dialer.TransferStart.History[0].TransferId.Should().NotBeNullOrWhiteSpace();
            dialer.TransferStart.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferStart.History[0].TransferType.Should().Be(MultimideManagmentService.TransferType.InternalWarm);

            dialer.TransferSetConnectionState.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetConnectionState.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetConnectionState.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetConnectionState.History[0].State.Should().Be(MultimideManagmentService.ConnectionState.InitiatorToTarget);
        }

        [Fact]
        public async Task ConfigureInternalWarmTransfer_PreviewInterviewIsConnected_TransferIsConfigured()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Respondent name" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartInternalWarmTransferAsync("Internal group").WaitAsync();
            await console.ConfigureTransferAsync(ConnectionState.Conference).WaitAsync();

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                var operation = x.Operation.Should().BeOfType<OutgoingTransferOperationData>().Subject;

                operation.Type.Should().Be(OperationType.Transfering);
                operation.Status.Should().Be(OperationStatus.Running);

                operation.Options.Type.Should().Be(TransferType.InternalWarm);
                operation.Options.Resource.Should().Be("Internal group");
                operation.Options.Initiator.Should().Be(TransferInitiator.Manual);
            });

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(0);
            dialer.TransferSetConnectionState.History.Count.Should().Be(2);
            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(0);

            dialer.TransferSetConnectionState.History[1].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetConnectionState.History[1].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetConnectionState.History[1].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetConnectionState.History[1].State.Should().Be(MultimideManagmentService.ConnectionState.Conference);
        }

        [Fact]
        public async Task CancelInternalWarmTransfer_PreviewInterviewIsConnected_TransferIsCanceled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Respondent name" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartInternalWarmTransferAsync("Internal group").WaitAsync().CancelTransferAsync().WaitAsync();

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                var operation = x.Operation.Should().BeOfType<OutgoingTransferCompletedOperationData>().Subject;

                operation.Type.Should().Be(OperationType.Transfering);
                operation.Status.Should().Be(OperationStatus.Canceled);

                operation.Options.Type.Should().Be(TransferType.InternalWarm);
                operation.Options.Resource.Should().Be("Internal group");
                operation.Options.Initiator.Should().Be(TransferInitiator.Manual);
            });

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(0);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(0);

            dialer.TransferCancel.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferCancel.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferCancel.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
        }

        [Fact]
        public async Task CompleteInternalWarmTransfer_PreviewInterviewIsConnected_TransferIsCompleted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Respondent name" }, new Interview {Tag = "S1.I2"}  }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            
            console.CallQueries.Calls["S1.I1"].CallState.Should().Be(CallState.InterviewInProgress);
            console.CallQueries.Calls["S1.I1"].ResourceType.Should().Be(CallExplicitType.Survey);
            console.CallQueries.Calls["S1.I1"].Resource.Should().Be(context.Surveys["S1"].SurveyId);
            console.CallQueries.Calls["S1.I1"].Priority.Should().Be(0);
            
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartInternalWarmTransferAsync("Internal group").WaitAsync();
            
            console.CallQueries.Calls["S1.I1"].CallState.Should().Be(CallState.Scheduled);
            console.CallQueries.Calls["S1.I1"].ResourceType.Should().Be(CallExplicitType.PersonOrPersonGroup);
            console.CallQueries.Calls["S1.I1"].Resource.Should().Be(context.PersonGroups["PG1"].Id);
            console.CallQueries.Calls["S1.I1"].Priority.Should().Be(2000);
            
            await console.CompleteTransferAsync().WaitInterviewAsync("S1.I2");

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(0);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.TransferStart.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferStart.History[0].AgentId.Should().Be(context.Persons["P1"].Id);
            dialer.TransferStart.History[0].TransferId.Should().NotBeNullOrWhiteSpace();
            dialer.TransferStart.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferStart.History[0].TransferType.Should().Be(MultimideManagmentService.TransferType.InternalWarm);

            dialer.TransferSetConnectionState.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetConnectionState.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetConnectionState.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetConnectionState.History[0].State.Should().Be(MultimideManagmentService.ConnectionState.InitiatorToTarget);//????

            dialer.CompleteCall.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.CompleteCall.History[0].AgentId.Should().Be(context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
            dialer.CompleteCall.History[0].BreakName.Should().BeNull();
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be((int)CallOutcome.InternalTransfer);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("InternalTransfer");

            console.CallQueries.Calls["S1.I1"].CallState.Should().Be(CallState.InterviewInProgress);
            console.CallQueries.Calls["S1.I1"].ResourceType.Should().Be(CallExplicitType.Survey);
            console.CallQueries.Calls["S1.I1"].Resource.Should().Be(context.Surveys["S1"].SurveyId);
            console.CallQueries.Calls["S1.I1"].Priority.Should().Be(0);
        }

        [Fact]
        public async Task CompleteExternalWarmTransfer_PreviewInterviewIsConnected_TransferIsCompleted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Respondent name" }, new Interview {Tag = "S1.I2"}  }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name", DisplayName = "Display Name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } },
                ExternalNumbers = new[]
                {
                    new ExternalNumber(){ Tag = "EN1", Phone="11-22-33", Description = "Desc for 111111", Hidden = true, Assigns =  "S1" },
                }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartExternalWarmTransferAsync("11-22-33").WaitAsync();
            await console.CompleteTransferAsync().WaitInterviewAsync("S1.I1");

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                var operation = x.Operation.Should().BeOfType<OutgoingTransferCompletedOperationData>().Subject;
                operation.Should().NotBeNull();
                operation.Type.Should().Be(OperationType.Transfering);
                operation.Status.Should().Be(OperationStatus.Completed);
                operation.Options.Type.Should().Be(TransferType.ExternalWarm);
                operation.Options.Resource.Should().Be("11-22-33");
                operation.Options.Initiator.Should().Be(TransferInitiator.Manual);
            });

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(1);
            dialer.TransferSetConnectionState.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(1);
            dialer.TransferCancel.History.Count.Should().Be(0);
            dialer.CompleteCall.History.Count.Should().Be(0);

            dialer.TransferStart.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferStart.History[0].AgentId.Should().Be(context.Persons["P1"].Id);
            dialer.TransferStart.History[0].TransferId.Should().NotBeNullOrWhiteSpace();
            dialer.TransferStart.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferStart.History[0].TransferType.Should().Be(MultimideManagmentService.TransferType.ExternalWarm);

            dialer.TransferSetTarget.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetTarget.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetTarget.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetTarget.History[0].TargetType.Should().Be(MultimideManagmentService.TargetType.External);
            dialer.TransferSetTarget.History[0].TargetResource.Should().Be("11-22-33");
            dialer.TransferSetTarget.History[0].BorrowAgentsFromAllCampaigns.Should().Be(false);

            dialer.TransferSetConnectionState.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetConnectionState.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
            dialer.TransferSetConnectionState.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetConnectionState.History[0].State.Should().Be(MultimideManagmentService.ConnectionState.InitiatorToTarget);

            dialer.TransferComplete.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferComplete.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferComplete.History[0].TransferId.Should().Be(dialer.TransferStart.History[0].TransferId);
        }
        
        [Fact]
        public async Task StartExternalWarmTransfer_ExternalNumberNotFound_ExpectedErrorWasReturned()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Respondent name" }, new Interview {Tag = "S1.I2"}  }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Initiator name" } },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            
            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("111").WaitAsync().ConfirmSubOperationAsync().WaitAsync().StartExternalWarmTransferAsync("11-22-33-44-33-22-11").WaitAsync();
            
            var state = await console.GetStateAsync();
            var operation = await console.GetOperationAsync<InterviewingOperationData>();

            operation.Operation.Type.Should().Be(OperationType.Transfering);
            operation.Operation.Status.Should().Be(OperationStatus.Failed);

            state.Message.Should().NotBeNull();
            state.Message.Severity.Should().Be(Severity.Error);
            state.Message.Message.Should().Be(MessageCode.ExternalNumberNotFound);
            state.Message.Parameters.Should().Contain("externalNumber", "11-22-33-44-33-22-11");
            
            await console.CompleteInterviewAsync().WaitAsync();
            dialer.CompleteCall.History.Count.Should().Be(1);
        }
    }
}
