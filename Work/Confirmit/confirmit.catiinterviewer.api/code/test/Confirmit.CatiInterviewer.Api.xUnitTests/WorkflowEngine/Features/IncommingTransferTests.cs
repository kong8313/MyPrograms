using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class IncomingTransferTests
    {
        public IncomingTransferTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task IncomingColdTransfer_CompleteTransfer_InterviewIsReceived()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" },
                    new Person { Tag = "P2.Target", Name = "Target name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                                    AutomaticSurvey = "S1", MemberOfGroups = "PG1" }
                },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group", Memberships = "P2.Target" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1").StartInternalColdTransferAsync("Internal group").WaitInterviewAsync("S1.I2");

            dialer.TransferSetTarget.History.Count.Should().Be(0);
            dialer.TransferComplete.History.Count.Should().Be(0);

            var target = await services.GetConsole("P2.Target").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1");

            var state = await target.GetStateAsync();
            state.Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<IncomingTransferCompletedOperationData>();
            ((InterviewingOperationData)state.Operation).InterviewUrl.Should()
                .Contain(InterviewUrlBuilder.ReloadParameter);

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(1);

            var transferId = dialer.TransferStart.History[0].TransferId;

            dialer.TransferSetTarget.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetTarget.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetTarget.History[0].TargetType.Should().Be(MultimideManagmentService.TargetType.Agent);
            dialer.TransferSetTarget.History[0].TargetResource.Should().Be(context.Persons["P2.Target"].Id.ToString());
            dialer.TransferSetTarget.History[0].BorrowAgentsFromAllCampaigns.Should().Be(false);
            dialer.TransferSetTarget.History[0].TransferId.Should().Be(transferId);

            dialer.TransferComplete.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferComplete.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferComplete.History[0].TransferId.Should().Be(transferId);
        }

        [Fact]
        public async Task IncomingWarmTransfer_StartTransferIncoming_TransferIsReceived()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Name="Test survey name", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Test respondent name" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" },
                    new Person { Tag = "P2.Target", Name = "Target name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                                    AutomaticSurvey = "S1", MemberOfGroups = "PG1" }
                },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group", Memberships = "P2.Target" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1").StartInternalWarmTransferAsync("Internal group").WaitAsync();

            var outgoing = (await initiator.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<OutgoingTransferOperationData>().Subject;

            outgoing.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);

            outgoing.Initiator.ParticipantType.Should().Be(ParticipantType.Agent);
            outgoing.Initiator.Resource.Should().Be("Initiator name");
            outgoing.Initiator.DialingState.Should().Be(DialingState.Connected);
            outgoing.Initiator.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

            outgoing.Target.ParticipantType.Should().Be(ParticipantType.AgentGroup);
            outgoing.Target.Resource.Should().Be("Internal group");
            outgoing.Target.DialingState.Should().Be(DialingState.Waiting);
            outgoing.Target.DialingStateOutcome.Should().Be(DialingStateOutcome.NotDefined);

            outgoing.Respondent.ParticipantType.Should().Be(ParticipantType.External);
            outgoing.Respondent.Resource.Should().Be("Test respondent name");
            outgoing.Respondent.DialingState.Should().Be(DialingState.Connected);
            outgoing.Respondent.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);


            dialer.TransferSetTarget.History.Count.Should().Be(0);
            dialer.TransferComplete.History.Count.Should().Be(0);

            var target = await services.GetConsole("P2.Target").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1");

            var state = await target.GetStateAsync();
            var incoming = state.Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<IncomingTransferOperationData>().Subject;
            ((InterviewingOperationData)state.Operation).InterviewUrl.Should()
                .Contain(InterviewUrlBuilder.ReloadParameter);

            incoming.Initialized.Should().Be(true);
            incoming.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);

            incoming.Initiator.ParticipantType.Should().Be(ParticipantType.Agent);
            incoming.Initiator.Resource.Should().Be("Initiator name");
            incoming.Initiator.DialingState.Should().Be(DialingState.Connected);
            incoming.Initiator.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

            incoming.Target.ParticipantType.Should().Be(ParticipantType.Agent);
            incoming.Target.Resource.Should().Be("Target name");
            incoming.Target.DialingState.Should().Be(DialingState.Connected);
            incoming.Target.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

            incoming.Respondent.ParticipantType.Should().Be(ParticipantType.External);
            incoming.Respondent.Resource.Should().Be("Test respondent name");
            incoming.Respondent.DialingState.Should().Be(DialingState.Connected);
            incoming.Respondent.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

            dialer.TransferStart.History.Count.Should().Be(1);
            dialer.TransferSetTarget.History.Count.Should().Be(1);
            dialer.TransferComplete.History.Count.Should().Be(0);

            var transferId = dialer.TransferStart.History[0].TransferId;

            dialer.TransferSetTarget.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferSetTarget.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferSetTarget.History[0].TargetType.Should().Be(MultimideManagmentService.TargetType.Agent);
            dialer.TransferSetTarget.History[0].TargetResource.Should().Be(context.Persons["P2.Target"].Id.ToString());
            dialer.TransferSetTarget.History[0].BorrowAgentsFromAllCampaigns.Should().Be(false);
            dialer.TransferSetTarget.History[0].TransferId.Should().Be(transferId);
        }

        [Fact]
        public async Task IncomingWarmTransfer_ConfigureTransfer_TransferIsReconfigured()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Name="Test survey name", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", RespondentName = "Test respondent name" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" },
                    new Person { Tag = "P2.Target", Name = "Target name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                                    AutomaticSurvey = "S1", MemberOfGroups = "PG1" }
                },
                PersonGroups = new[] { new PersonGroup() { Tag = "PG1", Name = "Internal group", Memberships = "P2.Target" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1").StartInternalWarmTransferAsync("Internal group").WaitAsync();

            var target = await services.GetConsole("P2.Target").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1");

            var outgoing = (await initiator.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<OutgoingTransferOperationData>().Subject;
            var incoming = (await target.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<IncomingTransferOperationData>().Subject;

            outgoing.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);
            incoming.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);

            await initiator.ConfigureTransferAsync(ConnectionState.Conference).WaitAsync();
            await target.WaitAsync();

            outgoing = (await initiator.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<OutgoingTransferOperationData>().Subject;
            incoming = (await target.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<IncomingTransferOperationData>().Subject;

            outgoing.ConnectionState.Should().Be(ConnectionState.Conference);
            incoming.ConnectionState.Should().Be(ConnectionState.Conference);

            dialer.TransferComplete.History.Count.Should().Be(0);
        }

        [Fact]
        public async Task IncomingWarmTransfer_CompleteTransfer_InterviewIsReceived()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Name = "Test survey name", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "Test respondent name"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1"
                    },
                    new Person
                    {
                        Tag = "P2.Target", Name = "Target name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1", MemberOfGroups = "PG1"
                    }
                },
                PersonGroups = new[]
                    {new PersonGroup() {Tag = "PG1", Name = "Internal group", Memberships = "P2.Target"}}
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1").StartInternalWarmTransferAsync("Internal group").WaitAsync();

            var target = await services.GetConsole("P2.Target").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1");

            var outgoing = (await initiator.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<OutgoingTransferOperationData>().Subject;
            var incoming = (await target.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<IncomingTransferOperationData>().Subject;

            outgoing.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);
            incoming.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);

            await initiator.CompleteTransferAsync().WaitInterviewAsync("S1.I2");
            await target.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                var complete = operation.Operation.Should().BeOfType<IncomingTransferCompletedOperationData>().Subject;
                complete.Type.Should().Be(OperationType.IncomingTransfer);
                complete.Status.Should().Be(OperationStatus.Completed);

                complete.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);

                complete.Initiator.ParticipantType.Should().Be(ParticipantType.Agent);
                complete.Initiator.Resource.Should().Be("Initiator name");
                complete.Initiator.DialingState.Should().Be(DialingState.Connected);
                complete.Initiator.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

                complete.Target.ParticipantType.Should().Be(ParticipantType.Agent);
                complete.Target.Resource.Should().Be("Target name");
                complete.Target.DialingState.Should().Be(DialingState.Connected);
                complete.Target.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

                complete.Respondent.ParticipantType.Should().Be(ParticipantType.External);
                complete.Respondent.Resource.Should().Be("Test respondent name");
                complete.Respondent.DialingState.Should().Be(DialingState.Connected);
                complete.Respondent.DialingStateOutcome.Should().Be(DialingStateOutcome.Connected);

                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });

            var transferId = dialer.TransferStart.History.Single().TransferId;

            dialer.TransferComplete.History.Count.Should().Be(1);
            dialer.TransferCancel.History.Count.Should().Be(0);

            dialer.TransferComplete.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferComplete.History[0].CampaignId.Should()
                .Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferComplete.History[0].TransferId.Should().Be(transferId);

            await target.ConfirmSubOperationAsync().WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.Operation.Should().BeNull();
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task IncomingWarmTransfer_CancelTransfer_NextInterviewIsReceived()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Name = "Test survey name", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "Test respondent name"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1"
                    },
                    new Person
                    {
                        Tag = "P2.Target", Name = "Target name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1", MemberOfGroups = "PG1"
                    }
                },
                PersonGroups = new[]
                    {new PersonGroup() {Tag = "PG1", Name = "Internal group", Memberships = "P2.Target"}}
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator();
            var context = services.GetContext();

            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1").StartInternalWarmTransferAsync("Internal group").WaitAsync();

            var target = await services.GetConsole("P2.Target").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1");

            var outgoing = (await initiator.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<OutgoingTransferOperationData>().Subject;
            var incoming = (await target.GetStateAsync()).Operation.Should().BeOfType<InterviewingOperationData>()
                .Subject.Operation.Should().BeOfType<IncomingTransferOperationData>().Subject;

            outgoing.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);
            incoming.ConnectionState.Should().Be(ConnectionState.InitiatorToTarget);

            await initiator.CancelTransferAsync().WaitAsync();
            await target.WaitInterviewAsync("S1.I2");
            await initiator.CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                var complete = operation.Operation.Should().BeOfType<OutgoingTransferCompletedOperationData>().Subject;
                complete.Type.Should().Be(OperationType.Transfering);
                complete.Status.Should().Be(OperationStatus.Canceled);

                complete.Options.Type.Should().Be(TransferType.InternalWarm);
                complete.Options.Initiator.Should().Be(TransferInitiator.Manual);
                complete.Options.Resource.Should().Be("Internal group");

                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });

            var transferId = dialer.TransferStart.History.Single().TransferId;

            dialer.TransferComplete.History.Count.Should().Be(0);
            dialer.TransferCancel.History.Count.Should().Be(1);

            dialer.TransferCancel.History[0].DialerId.Should().Be(context.Dialers["D1"].Id);
            dialer.TransferCancel.History[0].CampaignId.Should()
                .Be(Converter.ProjectId2CampaingId(context.Surveys["S1"].ProjectId));
            dialer.TransferCancel.History[0].TransferId.Should().Be(transferId);

            await initiator.ConfirmSubOperationAsync().WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.Operation.Should().BeNull();
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task IncomingWarmTransfer_CompleteTransfer_HistoryAreCorrect()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Name = "Test survey name", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "Test respondent name"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1"
                    },
                    new Person
                    {
                        Tag = "P2.Target", Name = "Target name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1", MemberOfGroups = "PG1"
                    }
                },
                PersonGroups = new[]
                    {new PersonGroup() {Tag = "PG1", Name = "Internal group", Memberships = "P2.Target"}}
            }.Create();
            var services = context.InitializeServices(_outputHelper);

            var formatter = services.GetFormatter();
            var timeService = services.GetFrozenTimeService("2021-02-15 10:00:00");

            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            timeService.Shift("00:01:00");
            await initiator.StartInternalWarmTransferAsync("Internal group").WaitAsync();
            
            var call = initiator.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            Assert.Equal(CallState.Scheduled ,call.CallState);
            Assert.Equal(2000 ,call.Priority);
            Assert.Equal(CallExplicitType.PersonOrPersonGroup, call.ResourceType);
            Assert.Equal(context.PersonGroups["PG1"].Id, call.Resource);
            
            timeService.Shift("00:01:00");
            var target = await services.GetConsole("P2.Target").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1");
            timeService.Shift("00:01:00");
            await initiator.CompleteTransferAsync().WaitInterviewAsync("S1.I2");
            await target.WaitInterviewAsync("S1.I1");
            
            call = initiator.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            Assert.Equal(CallState.InterviewInProgress ,call.CallState);
            Assert.Equal(0, call.Priority);
            Assert.Equal(CallExplicitType.Survey, call.ResourceType);
            Assert.Equal(context.Surveys["S1"].SurveyId, call.Resource);
            
            timeService.Shift("00:01:00");
            await target.CompleteInterviewAsync();

            target.InterviewHistoryQueries.Histories.Select(x => new
            {
                SurveyId = x.InterviewHistory.SurveyId,
                InterviewId = x.InterviewHistory.InterviewId,
                FiredTime = x.InterviewHistory.FiredTime,
                ITS = x.InterviewHistory.ITS,
                TelephoneNumber = x.InterviewHistory.TelephoneNumber,
                WaitingTime = x.InterviewHistory.WaitingTime,
                DisplayTime = x.InterviewHistory.DisplayTime,
                Duration = x.InterviewHistory.Duration,
                _____PersonSID = x.InterviewHistory.PersonSID
            }).AssertTable(formatter, @"
 SurveyId InterviewId          FiredTime  ITS TelephoneNumber WaitingTime DisplayTime Duration _____PersonSID
     {S1}     {S1.I1} 2/15/2021 10:03:00 1010     01234567890           0           0      180 {P1.Initiator}
     {S1}     {S1.I1} 2/15/2021 10:04:00   13     01234567890           0           0      120    {P2.Target}");
        }

        [Fact]
        public async Task IncomingWarmTransfer_CancelTransfer_HistoryAreCorrect()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Name = "Test survey name", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "Test respondent name"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1"
                    },
                    new Person
                    {
                        Tag = "P2.Target", Name = "Target name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1", MemberOfGroups = "PG1"
                    }
                },
                PersonGroups = new[]
                    {new PersonGroup() {Tag = "PG1", Name = "Internal group", Memberships = "P2.Target"}}
            }.Create().InitializeServices(_outputHelper);

            var formatter = services.GetFormatter();
            var timeService = services.GetFrozenTimeService("2021-02-15 10:00:00");

            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            timeService.Shift("00:01:00");
            await initiator.StartInternalWarmTransferAsync("Internal group").WaitAsync();
            timeService.Shift("00:01:00");
            var target = await services.GetConsole("P2.Target").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync()
                .WaitInterviewAsync("S1.I1");
            timeService.Shift("00:01:00");
            await initiator.CancelTransferAsync().WaitInterviewAsync("S1.I1");
            await target.WaitInterviewAsync("S1.I2");
            timeService.Shift("00:01:00");
            await initiator.CompleteInterviewAsync();

            target.InterviewHistoryQueries.Histories.Select(x => new
            {
                SurveyId = x.InterviewHistory.SurveyId,
                InterviewId = x.InterviewHistory.InterviewId,
                FiredTime = x.InterviewHistory.FiredTime,
                ITS = x.InterviewHistory.ITS,
                TelephoneNumber = x.InterviewHistory.TelephoneNumber,
                WaitingTime = x.InterviewHistory.WaitingTime,
                Duration = x.InterviewHistory.Duration,
                _____PersonSID = x.InterviewHistory.PersonSID
            }).AssertTable(formatter, @"
 SurveyId InterviewId          FiredTime  ITS TelephoneNumber WaitingTime Duration _____PersonSID
     {S1}     {S1.I1} 2/15/2021 10:03:00 1012     01234567890           0       60    {P2.Target}
     {S1}     {S1.I1} 2/15/2021 10:04:00   13     01234567890           0      240 {P1.Initiator}");
        }
        
         [Fact]
        public async Task IncomingWarmTransfer_CancelTransfer_CallAttributesReset()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Name = "Test survey name", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "Test respondent name"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1.Initiator", Name = "Initiator name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        AutomaticSurvey = "S1"
                    }
                },
                PersonGroups = new[]
                    {new PersonGroup() {Tag = "PG1", Name = "Internal group", Memberships = "P2.Target"}}
            }.Create();
            var services = context.InitializeServices(_outputHelper);
           
            var initiator = await services.GetConsole("P1.Initiator").LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            
            var call = initiator.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            Assert.Equal(CallState.InterviewInProgress ,call.CallState);
            Assert.Equal(0, call.Priority);
            Assert.Equal(CallExplicitType.Survey, call.ResourceType);
            Assert.Equal(context.Surveys["S1"].SurveyId, call.Resource);
            
            await initiator.StartInternalWarmTransferAsync("Internal group").WaitAsync();
           
            call = initiator.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            Assert.Equal(CallState.Scheduled ,call.CallState);
            Assert.Equal(2000 ,call.Priority);
            Assert.Equal(CallExplicitType.PersonOrPersonGroup, call.ResourceType);
            Assert.Equal(context.PersonGroups["PG1"].Id, call.Resource);
            
            await initiator.CancelTransferAsync().WaitInterviewAsync("S1.I1");
            
            call = initiator.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            Assert.Equal(CallState.InterviewInProgress ,call.CallState);
            Assert.Equal(0, call.Priority);
            Assert.Equal(CallExplicitType.Survey, call.ResourceType);
            Assert.Equal(context.Surveys["S1"].SurveyId, call.Resource);
            
            await initiator.CompleteInterviewAsync();
        }
    }
}
