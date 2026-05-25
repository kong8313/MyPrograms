using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class InboundTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public InboundTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task InboundCall_ReceiveInterviewFromAutomaticSurvey_ConnectInboundCallToAgentIsCalled()
        {
            var context = new TestData {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] { new Interview { Tag = "S1.I1" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } },
                SystemSettings = new Dictionary<string, object>() {
                    { "Dialer.RespondentVariablesToSend", "Gender,Age" }
                }
            }.Create();

            var services = context.InitializeServices(_outputHelper);

            var respondentQueries = (MemoryRespondentQueries)services.GetService<IRespondentQueries>();
            respondentQueries.InitRespondentColumns(new List<string>() { "Gender", "Age" });
            respondentQueries.InitRespondentVariables(context.Interviews["S1.I1"].Id, new Dictionary<string, object>() {
                { "Country", "Georgia" }
            });

            var dialer = services.GetDialerSimulator().Configure(x => x.ConnectInboundCallToAgent.Init());
            var person = services.GetContext().Persons["P1"];
            var survey = services.GetContext().Surveys["S1"];
            var interview = services.GetContext().Interviews["S1.I1"];

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(1);
            dialer.ConnectInboundCallToAgent.History[0].InboundCallId.Should().Be(dial.InboundCallId);
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.agentId.Should().Be(person.Id);
            dialer.ConnectInboundCallToAgent.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.callId.Should().Be(dial.CallId);
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.interviewId.Should().Be(interview.Id);
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.respondentVariables.Count.Should().Be(1);
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.respondentVariables["Country"].Should().Be("Georgia");

            await dialer.SendOutcomeAsync(dialer.ConnectInboundCallToAgent.History[0], CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task InboundCall_ReceivePreviewInterviewFromPredictiveSurvey_CompletePreviewIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1", DialingMode = DialingMode.Preview}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var simulator = services.GetDialerSimulator();
            var dialer = services.GetContext().Dialers["D1"];
            var person = services.GetContext().Persons["P1"];
            var survey = services.GetContext().Surveys["S1"];
            var interview = services.GetContext().Interviews["S1.I1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
                });

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");

            await simulator.SendScreenPopForPreviewDialingModeAsync("D1", "P1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.NotConnectedYet);
            });

            simulator.CompletePreview.History.Count.Should().Be(0);

            await console.DialAsync("111").WaitAsync();

            simulator.CompletePreview.History.Count.Should().Be(1);
            simulator.CompletePreview.History[0].DialerId.Should().Be(dialer.Id);
            simulator.CompletePreview.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            simulator.CompletePreview.History[0].AgentId.Should().Be(person.Id.ToString());
            simulator.CompletePreview.History[0].CallId.Should().Be(dial.CallId);
            simulator.CompletePreview.History[0].ContactId.Should().Be(interview.Id);
            simulator.CompletePreview.History[0].IsRecording.Should().Be(false);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.Operation.Type.Should().Be(OperationType.Dialing);
                operation.Operation.Status.Should().Be(OperationStatus.Running);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connecting);
            });

            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.Operation.Type.Should().Be(OperationType.Dialing);
                operation.Operation.Status.Should().Be(OperationStatus.Completed);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task InboundCall_ReceiveInterviewFromPredictiveSurvey_CompletePreviewIsCalled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var simulator = services.GetDialerSimulator().Configure(x => x.CompletePreview.Init());
            var dialer = services.GetContext().Dialers["D1"];
            var person = services.GetContext().Persons["P1"];
            var survey = services.GetContext().Surveys["S1"];
            var interview = services.GetContext().Interviews["S1.I1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
                });

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");

            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task InboundCall_ReceiveInterviewFromAnotherPredictiveSurvey_Success()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = false } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    },
                    new Survey
                    {
                        Tag = "S2", ProjectId = "p67890", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S2.I1"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var simulator = services.GetDialerSimulator().Configure(x => x.CompletePreview.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
                });

            var activeDialQueries = services.GetService<MemoryActiveDialQueries>();

            await activeDialQueries.CreateInboundDial("D1", "S1.I1");

            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });

            await console.CompleteInterviewAsync().WaitAsync();

            await activeDialQueries.CreateInboundDial("D1", "S2.I1");

            await simulator.SendOutcomeAsync("P1", "D1", "S2", "S2.I1", CallOutcome.Connected);

            await console.WaitInterviewAsync("S2.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task InboundCall_ReceiveInterviewFromAnotherPredictiveSurvey_SetCampaignFailsWithWrongState_NoError()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsReloginNeededOnCampaignChange = false } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    },
                    new Survey
                    {
                        Tag = "S2", ProjectId = "p67890", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S2.I1"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var simulator = services.GetDialerSimulator().Configure(x => x.CompletePreview.Init());
            simulator.Configure(x => x.SetCampaign.Init((s, a) => Task.FromResult((int)DialerErrorCode.WrongState)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
                });

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");

            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });

            await console.CompleteInterviewAsync().WaitAsync();

            await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S2.I1");

            await simulator.SendOutcomeAsync("P1", "D1", "S2", "S2.I1", CallOutcome.Connected);

            await console.WaitInterviewAsync("S2.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task InboundCall_ReceiveInterviewFromPreviewSurvey_ConnectInboundCallToAgentIsCalledOnDialCommand()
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
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.ConnectInboundCallToAgent.Init());
            var person = services.GetContext().Persons["P1"];
            var survey = services.GetContext().Surveys["S1"];
            var interview = services.GetContext().Interviews["S1.I1"];

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitInterviewAsync("S1.I1")
                .CheckOperationAsync<InterviewingOperationData>(operation =>
                {
                    operation.CallType.Should().Be(CallTypes.Inbound);
                    operation.TelephoneConnection.Should().Be(DialConnectionState.NotConnectedYet);
                });

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(0);

            await console.DialAsync("11").WaitAsync().CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.Operation.Type.Should().Be(OperationType.Dialing);
            });

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(1);
            dialer.ConnectInboundCallToAgent.History[0].InboundCallId.Should().Be(dial.InboundCallId);
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.agentId.Should().Be(person.Id);
            dialer.ConnectInboundCallToAgent.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.callId.Should().Be(dial.CallId);
            dialer.ConnectInboundCallToAgent.History[0].CallInfo.interviewId.Should().Be(interview.Id);

            await dialer.SendOutcomeAsync(dialer.ConnectInboundCallToAgent.History[0], CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });
        }

        [Fact]
        public async Task InboundCall_NextDialForPreviewInterview_SendNumberToAgentIsSendInNextDial()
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
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Hangup.Init((s, a) => x.SendOutcomeAsync(s.ConnectInboundCallToAgent.History.Single(),
                                CallOutcome.InterruptedByInterviewer));
            });
            var person = services.GetContext().Persons["P1"];
            var survey = services.GetContext().Surveys["S1"];
            var interview = services.GetContext().Interviews["S1.I1"];

            var dial = await services.GetService<MemoryActiveDialQueries>().CreateInboundDial("D1", "S1.I1");


            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitInterviewAsync("S1.I1")
                .CheckOperationAsync<InterviewingOperationData>(operation =>
                {
                    operation.CallType.Should().Be(CallTypes.Inbound);
                    operation.TelephoneConnection.Should().Be(DialConnectionState.NotConnectedYet);
                });

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(0);
            dialer.SendNumberToAgent.History.Count.Should().Be(0);

            await console.DialAsync("11").WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.Operation.Type.Should().Be(OperationType.Dialing);
                operation.Operation.Status.Should().Be(OperationStatus.Completed);
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            }).ConfirmSubOperationAsync();

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(1);
            dialer.SendNumberToAgent.History.Count.Should().Be(0);

            await console.HangupAsync().WaitAsync().DialAsync("11");

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.Operation.Type.Should().Be(OperationType.Dialing);
                operation.Operation.Status.Should().Be(OperationStatus.Completed);
                operation.CallType.Should().Be(CallTypes.Inbound);
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });

            dialer.ConnectInboundCallToAgent.History.Count.Should().Be(1);
            dialer.SendNumberToAgent.History.Count.Should().Be(1);
        }
    }
}
