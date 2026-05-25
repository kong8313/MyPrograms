using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using FluentAssertions;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using MultimideManagmentService;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{

    public class AutomaticDialingTest
    {
        public AutomaticDialingTest(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task AutomaticDial_FirstInterviewIsConnected_FirstInterviewIsDelivered(bool useCatiDialerApi)
        {
            var context = new TestData {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] { new Interview { Tag = "S1.I1", TelephoneNumber = "111-222-333" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } },
                SystemSettings = new Dictionary<string, object>() {
                    { "Dialer.RespondentVariablesToSend", "Gender,Age" },
                    { "Toggle.UseNewDialerApi", useCatiDialerApi }
                }
            }.Create();
            var services = context.InitializeServices(_outputHelper);

            var respondentQueries = (MemoryRespondentQueries)services.GetService<IRespondentQueries>();
            respondentQueries.InitRespondentColumns(new List<string>() { "Gender", "Age" });
            respondentQueries.InitRespondentVariables(context.Interviews["S1.I1"].Id, new Dictionary<string, object>() {
                { "Gender", "AttackHelicopter" },
                { "Age", 21 }
            });
            
            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());
            var callQueries = services.GetService<MemoryCallQueries>();
            var survey = services.GetContext().Surveys["S1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            dialer.SendNumberToAgent.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(0);
            dialer.SendNumberToAgent.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.SendNumberToAgent.History[0].CampaignId.Should()
                .Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.SendNumberToAgent.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.SendNumberToAgent.History[0].DialingMode.Should().Be(MultimideManagmentService.DialingMode.Automatic);
            dialer.SendNumberToAgent.History[0].ContactId.Should().Be(console.Context.Interviews["S1.I1"].Id);
            dialer.SendNumberToAgent.History[0].CallId.Should().Be(callQueries.Calls["S1.I1"].Id);
            dialer.SendNumberToAgent.History[0].PhoneNumber.Should().Be("111-222-333");
            dialer.SendNumberToAgent.History[0].IsRecording.Should().Be(survey.Data.IsWholeInterviewRecordingEnabled);
            dialer.SendNumberToAgent.History[0].CallerId.Should().Be(null);
            dialer.SendNumberToAgent.History[0].RespondentVariables.Count.Should().Be(2);
            dialer.SendNumberToAgent.History[0].RespondentVariables["Age"].Should().Be(21);
            dialer.SendNumberToAgent.History[0].RespondentVariables["Gender"].Should().Be("AttackHelicopter");
            
            services.GetService<MemoryRecordingQueries>().Records.Count.Should().Be(0);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");

            await console.WaitInterviewAsync("S1.I1");
            services.GetService<MemoryRecordingQueries>().Records.Count.Should().Be(1);
            await console.CompleteInterviewAsync().WaitAsync();

            dialer.SendNumberToAgent.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(1);

            dialer.CompleteCall.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Completed");
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);
        }

        [Fact]
        public async Task AutomaticDial_FirstInterviewIsNotConnected_SecondInterviewIsDelivered()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1", Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", TelephoneNumber = "111-222-333"},
                            new Interview {Tag = "S1.I2", TelephoneNumber = "444-555-666"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());
            var callQueries = services.GetService<MemoryCallQueries>();
            var survey = services.GetContext().Surveys["S1"];

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            dialer.SendNumberToAgent.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(0);
            dialer.SendNumberToAgent.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.SendNumberToAgent.History[0].CampaignId.Should()
                .Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.SendNumberToAgent.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.SendNumberToAgent.History[0].DialingMode.Should().Be(MultimideManagmentService.DialingMode.Automatic);
            dialer.SendNumberToAgent.History[0].ContactId.Should().Be(console.Context.Interviews["S1.I1"].Id);
            dialer.SendNumberToAgent.History[0].CallId.Should().Be(callQueries.Calls["S1.I1"].Id);
            dialer.SendNumberToAgent.History[0].PhoneNumber.Should().Be("111-222-333");
            dialer.SendNumberToAgent.History[0].IsRecording.Should().Be(survey.Data.IsWholeInterviewRecordingEnabled);
            dialer.SendNumberToAgent.History[0].CallerId.Should().Be(null);

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy);

            await console.WaitAsync();

            dialer.SendNumberToAgent.History.Count.Should().Be(2);
            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.SendNumberToAgent.History[1].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.SendNumberToAgent.History[1].CampaignId.Should()
                .Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.SendNumberToAgent.History[1].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.SendNumberToAgent.History[1].DialingMode.Should().Be(MultimideManagmentService.DialingMode.Automatic);
            dialer.SendNumberToAgent.History[1].ContactId.Should().Be(console.Context.Interviews["S1.I2"].Id);
            dialer.SendNumberToAgent.History[1].CallId.Should().Be(callQueries.Calls["S1.I2"].Id);
            dialer.SendNumberToAgent.History[1].PhoneNumber.Should().Be("444-555-666");
            dialer.SendNumberToAgent.History[1].IsRecording.Should().Be(survey.Data.IsWholeInterviewRecordingEnabled);
            dialer.SendNumberToAgent.History[1].CallerId.Should().Be(null);

            dialer.CompleteCall.History[0].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.CompleteCall.History[0].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[0].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.CompleteCall.History[0].BreakName.Should().Be(null);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(2);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Busy");
            dialer.CompleteCall.History[0].MakeAgentReady.Should().Be(true);

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I2");

            await console.WaitInterviewAsync("S1.I2").CompleteInterviewAsync().WaitAsync();

            dialer.SendNumberToAgent.History.Count.Should().Be(2);
            dialer.CompleteCall.History.Count.Should().Be(2);

            dialer.CompleteCall.History[1].DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            dialer.CompleteCall.History[1].AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            dialer.CompleteCall.History[1].CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            dialer.CompleteCall.History[1].BreakName.Should().Be(null);
            dialer.CompleteCall.History[1].InterviewStatusCode.Should().Be(13);
            dialer.CompleteCall.History[1].InterviewStatusName.Should().Be("Completed");
            dialer.CompleteCall.History[1].MakeAgentReady.Should().Be(true);
        }

        [Fact]
        public async Task AutomaticDial_FirstInterviewIsNotConnected_CallAttemptsAreCorrect()
        {
            var services = new TestData {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1", Interviews = new[] {
                            new Interview { Tag = "S1.I1", TelephoneNumber = "111-222-333" },
                            new Interview { Tag = "S1.I2", TelephoneNumber = "444-555-666" }
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.Dialing, x.InternalType);
                });

            var interviewQueries = services.GetService<MemoryInterviewQueries>();

            var schedulingScriptOptions = new List<SchedulingScriptExecutionParameters>();
            console.MemoryMultimodeManagementService.OnCompleteInterviewFunc =
                (companyId, interviewId, parameters) =>
                {
                    schedulingScriptOptions.Add(parameters);
                    // Ensure that CallAttemptCount field is incremented before scheduling script execution
                    var respondentStubs = interviewQueries.Respondents;
                    if (respondentStubs.ContainsKey("S1.I1") && interviewId == respondentStubs["S1.I1"].InterviewId)
                    {
                        Assert.Equal(1, respondentStubs["S1.I1"].CallAttempt);
                        Assert.Equal(1, respondentStubs["S1.I1"].TotalAttempt);
                    }

                    return false;
                };

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy, "callerId2", 20, new Dictionary<string, string>() {
                { "custom2", "456" }
            });

            await console.WaitAsync();

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I2", "callerId1", 25, new Dictionary<string, string>() {
                { "custom1", "123" }
            });

            await console.WaitInterviewAsync("S1.I2").CompleteInterviewAsync().WaitAsync();

            var respondents = interviewQueries.Respondents;
            Assert.Equal(1, respondents["S1.I1"].CallAttempt);
            Assert.Equal(1, respondents["S1.I1"].TotalAttempt);
            Assert.Equal(0, respondents["S1.I2"].CallAttempt);
            Assert.Equal(0, respondents["S1.I2"].TotalAttempt);

            Assert.Equal(2, schedulingScriptOptions.Count);

            Assert.Equal((int)CallOutcome.Busy, schedulingScriptOptions[0].ITS);
            Assert.Equal("callerId2", schedulingScriptOptions[0].DialingAttempts[0].DialerCallerId);
            Assert.Equal("111-222-333", schedulingScriptOptions[0].DialingAttempts[0].TelephoneNumber);
            Assert.Equal((int)CallOutcome.Busy, schedulingScriptOptions[0].DialingAttempts[0].DialerCallOutcome);
            Assert.Equal(20, schedulingScriptOptions[0].DialingAttempts[0].RingTime);
            Assert.Equal("456", schedulingScriptOptions[0].DialingAttempts[0].CallOutcomeMetadata["custom2"]);

            Assert.Equal((int)CallOutcome.Completed, schedulingScriptOptions[1].ITS);
            Assert.Equal("callerId1", schedulingScriptOptions[1].DialingAttempts[0].DialerCallerId);
            Assert.Equal("444-555-666", schedulingScriptOptions[1].DialingAttempts[0].TelephoneNumber);
            Assert.Equal((int)CallOutcome.Connected, schedulingScriptOptions[1].DialingAttempts[0].DialerCallOutcome);
            Assert.Equal(25, schedulingScriptOptions[1].DialingAttempts[0].RingTime);
            Assert.Equal("123", schedulingScriptOptions[1].DialingAttempts[0].CallOutcomeMetadata["custom1"]);
        }

        [Fact]
        public async Task AutomaticDial_SetPendingBreak_ConsoleOnABreak()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1", Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", TelephoneNumber = "111-222-333"}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            dialer.SendNumberToAgent.History.Count.Should().Be(1);

            await console.UpdateBreakIntentAsync("BT1").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy);

            await console.WaitAsync().CheckOperationAsync<BreakOperationData>();

            dialer.SendNumberToAgent.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task AutomaticDial_SetPendingLogout_ConsoelIsLogouted()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]{ new Survey { Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1", Interviews = new[] {
                            new Interview {Tag = "S1.I1", TelephoneNumber = "111-222-333"}
                } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            dialer.SendNumberToAgent.History.Count.Should().Be(1);

            await console.SetPendingLogoutAsync().WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy);

            (await console.WaitAsync().GetStateAsync()).Should().BeNull();

            dialer.SendNumberToAgent.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task AutomaticDial_UpdateSelectTaskChoice_ConsoleIsOnSelectTaskChoice()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]{ new Survey { Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1", Interviews = new[] {
                    new Interview {Tag = "S1.I1", TelephoneNumber = "111-222-333"}
                } } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().SelectSurveyAsync(services.GetContext().Surveys["S1"].ProjectId).WaitAsync()
                .EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            dialer.SendNumberToAgent.History.Count.Should().Be(1);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy);

            await console.WaitAsync().CheckOperationAsync<SimpleOperationData>(x => x.Type.Should().Be(OperationType.SelectingSurvey));

            dialer.SendNumberToAgent.History.Count.Should().Be(1);
            dialer.CompleteCall.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task AutomaticDial_ErrorOnSendNumberToAgent_ErrorState()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]{ new Survey { Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1", Interviews = new[] {
                    new Interview {Tag = "S1.I1", TelephoneNumber = "111-222-333"}
                } } },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init((s, a) => Task.FromResult((int)DialerErrorCode.Exception)));

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().SelectSurveyAsync(services.GetContext().Surveys["S1"].ProjectId).WaitAsync()
                .EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<ErrorOperationData>(x =>
                {
                    x.Incident.Should().Be(Incidents.WorkingWithTelephony);
                    x.Message.Severity.Should().Be(Severity.Error);
                    x.Message.Message.Should().Be(MessageCode.TelephonyProblem);
                    x.Message.Parameters.Should().ContainKey("code").WhoseValue.Should().Be(DialerErrorCode.Exception.ToString());
                });
        }
    }
}
