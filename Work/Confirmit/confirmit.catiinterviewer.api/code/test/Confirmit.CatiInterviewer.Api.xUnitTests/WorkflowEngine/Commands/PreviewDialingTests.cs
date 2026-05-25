using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Xunit;
using OperationStatus = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationStatus;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Commands
{
    public class PreviewDialingTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public PreviewDialingTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task Dial_Command_Exists()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "Dial");
        }

        [Fact]
        public async Task Dial_EmptyNumber_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    var subOpr = x.Operation.As<DialCompletedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Dialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                    subOpr.PhoneNumber.Should().Be("");
                });
        }

        [Fact]
        public async Task Dial_CorrectNumber_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync()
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
        public async Task Dial_SendNumberToAgent_Correct()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.NotConnectedYet);
                    x.Operation.Should().BeNull();
                });

            await console.DialAsync("555-55-55").WaitAsync();

            var dialer = services.GetDialerSimulator();
            var args = dialer.SendNumberToAgent.History[0];
            var survey = console.Context.Surveys["S1"];

            args.DialerId.Should().Be(console.Context.Dialers["D1"].Id);
            args.CampaignId.Should().Be(Converter.ProjectId2CampaingId(survey.ProjectId));
            args.AgentId.Should().Be(console.Context.Persons["P1"].Id.ToString());
            args.DialingMode.Should().Be(MultimideManagmentService.DialingMode.Automatic);
            args.ContactId.Should().Be(console.Context.Interviews["S1.I1"].Id);
            args.CallId.Should().Be(console.CallQueries.Calls["S1.I1"].Id);
            args.PhoneNumber.Should().Be("555-55-55");
            args.IsRecording.Should().Be(survey.Data.IsWholeInterviewRecordingEnabled);
            args.CallerId.Should().Be(null);
        }

        [Fact]
        public async Task Dial_IntermediateStatusDialing_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.NotConnectedYet);
                    x.Operation.Should().BeNull();
                });

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());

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

            //Waiting confirm - no Hangup available
            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Dial_RespondentNotAnswered_Disconnected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync("123extNum").WaitInterviewAsync("S1.I1");

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());

            await console.DialAsync("555-55-55").WaitAsync();

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.NoReply);

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Interviewing);
                x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                var subOpr = x.Operation.As<DialCompletedOperationData>();
                subOpr.Type.Should().Be(OperationType.Dialing);
                subOpr.Status.Should().Be(OperationStatus.Completed);
                subOpr.Outcome.Should().Be((int)CallOutcome.NoReply);
                subOpr.PhoneNumber.Should().Be("555-55-55");
            });

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Dial_Confirm_Success()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync();

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "ConfirmSubOperation");

            await console.ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    x.Operation.Should().BeNull();
                });

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Dial_Confirm_Hangup()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    x.Operation.Should().BeNull();
                });

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "Hangup");

            await console.HangupAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    x.Operation.Should().BeNull();
                });

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Dial_Confirm_CallDroppedByRespondent_Disconnected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync();

            await console.ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    x.Operation.Should().BeNull();
                });

            await services.GetDialerSimulator().SendCallDroppedByRespondentAsync("P1", "D1", "S1", "S1.I1");

            await console.WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    x.Operation.Should().BeNull();
                });

        }

        [Fact]
        public async Task Dial_TelephonyError_ErrorState()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            services.GetDialerSimulator().Configure(x =>
                x.SendNumberToAgent.Init((s, a) => Task.FromResult((int)DialerErrorCode.Exception)));

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync("123extNum").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync()
                .CheckOperationAsync<ErrorOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Error);
                    x.Message.Message.Should().Be(MessageCode.TelephonyProblem);
                    x.Message.Parameters["code"].Should().Be(DialerErrorCode.Exception.ToString());
                });

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Hangup_Command_Exists()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Dial_HangupDuringDialing_InterruptedByInterviewer()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());
            await console.DialAsync("555-55-55").WaitAsync();

            await console.HangupAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    var subOpr = x.Operation.As<DialCompletedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Dialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.InterruptedByInterviewer);
                });
        }

        [Fact]
        public async Task Dial_HangupDuringDialing_ConnectedOutcomeFromDialer_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.SendNumberToAgent.Init();
                x.Hangup.Init();
            });

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync();

            await console.HangupAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    var subOpr = x.Operation.Should().BeOfType<DialOperationData>().Subject;
                    subOpr.Type.Should().Be(OperationType.Dialing);
                    subOpr.Status.Should().Be(OperationStatus.Running);
                });

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>(x =>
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
        public async Task Dialing_ConnectedOutcomeDuringHangup_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.SendNumberToAgent.Init();
                x.Hangup.Init();
            });

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync();

            console.Tasks.BeforeTriggers.Add("Hangup", async (name) => { await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected); });

            await console.HangupAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    var subOpr = x.Operation.Should().BeOfType<DialCompletedOperationData>().Subject;
                    subOpr.Type.Should().Be(OperationType.Dialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    subOpr.Type.Should().Be(OperationType.Dialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                    subOpr.PhoneNumber.Should().Be("555-55-55");
                });

            dialer.Hangup.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task Dialing_HangupDuringOutcomeProcessing_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.SendNumberToAgent.Init();
                x.Hangup.Init();
            });

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync();

            console.Tasks.BeforeTriggers.Add("ProcessDialOutcome", (name) => console.HangupAsync());

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Interviewing);
                var subOpr = x.Operation.Should().BeOfType<DialCompletedOperationData>().Subject;
                subOpr.Type.Should().Be(OperationType.Dialing);
                subOpr.Status.Should().Be(OperationStatus.Completed);
                x.Type.Should().Be(OperationType.Interviewing);
                x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                subOpr.Type.Should().Be(OperationType.Dialing);
                subOpr.Status.Should().Be(OperationStatus.Completed);
                subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                subOpr.PhoneNumber.Should().Be("555-55-55");
            });

            dialer.Hangup.History.Count.Should().Be(0);
        }
    }
}
