using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using System.Threading.Tasks;
using Xunit;
using OperationStatus = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationStatus;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Commands
{
    public class PreviewRedialingTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public PreviewRedialingTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task Redial_Command_Exists()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Redial");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "Redial");
        }

        [Fact]
        public async Task Redial_EmptyNumber_PhoneFromInterview()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1", TelephoneNumber = "777-77-77" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            await console.RedialAsync("").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    var subOpr = x.Operation.As<RedialCompletedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                    subOpr.PhoneNumber.Should().Be("777-77-77");
                });

        }

        [Fact]
        public async Task Redial_CorrectNumber_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            await console.RedialAsync("999-99-99").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    var subOpr = x.Operation.As<RedialCompletedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                    subOpr.PhoneNumber.Should().Be("999-99-99");
                });
        }

        [Fact]
        public async Task Redial_IntermediateStatusDialing_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x => x.Redial.Init());

            await console.RedialAsync("555-55-55").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connecting);
                    var subOpr = x.Operation.As<SubOperationData>();
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Running);
                });

            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");

            await console.WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    var subOpr = x.Operation.As<RedialCompletedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                    subOpr.PhoneNumber.Should().Be("555-55-55");
                });

            //Waiting confirm - no Hangup available
            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Redial_RespondentNotAnswered_Disconnected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x => x.Redial.Init());

            await console.RedialAsync("555-55-55").WaitAsync();

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.NoReply);

            await console.CheckOperationAsync<InterviewingOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Interviewing);
                x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                var subOpr = x.Operation.As<RedialCompletedOperationData>();
                subOpr.Type.Should().Be(OperationType.Redialing);
                subOpr.Status.Should().Be(OperationStatus.Completed);
                subOpr.Outcome.Should().Be((int)CallOutcome.NoReply);
                subOpr.PhoneNumber.Should().Be("555-55-55");
            });

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Redial_Confirm_Success()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            await console.RedialAsync("999-99-99").WaitAsync();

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
        public async Task Redial_Confirm_Hangup()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            await console.RedialAsync("999-99-99").WaitAsync();

            await console.ConfirmSubOperationAsync().WaitAsync()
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
        public async Task Redial_TelephonyError_ErrorState_ErrorClear()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var redialError = DialerErrorCode.Exception;

            services.GetDialerSimulator().Configure(x =>
                x.Redial.Init((s, a) => Task.FromResult((int)redialError)));

            await console.RedialAsync("555-55-55").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    var subOpr = x.Operation.As<RedialFailedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Failed);
                    subOpr.ErrorCode.Should().Be((int)redialError);
                    subOpr.ErrorName.Should().Be("Exception");
                });

            var state = await console.GetStateAsync();

            var internalState = await console.GetInternalStateAsync();
            internalState.Telephony.Error.Should().Be(redialError);

            state.Message.Message.Should().Be(MessageCode.TelephonyProblem);
            state.Message.Parameters["code"].Should().Be(redialError.ToString());

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");

            await console.WaitInterviewAsync().CompleteInterviewAsync().WaitAsync();
            internalState = await console.GetInternalStateAsync();
            internalState.Telephony.Error.Should().Be(DialerErrorCode.Success);
        }

        [Fact]
        public async Task Redial_HangupDuringRedialing_Cancelled()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Redial.Init();
                x.Hangup.Init();
            });

            await console.RedialAsync("555-55-55").WaitAsync();

            await console.HangupAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    var subOpr = x.Operation.Should().BeOfType<RedialOperationData>().Subject;
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Running);
                });

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.DialingInterrupted);

            await console.WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    var subOpr = x.Operation.Should().BeOfType<RedialCompletedOperationData>().Subject;
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.DialingInterrupted);
                });

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "Hangup");
        }

        [Fact]
        public async Task Redial_HangupDuringRedialing_ConnectedOutcomeFromDialer_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Redial.Init();
                x.Hangup.Init();
            });

            await console.RedialAsync("555-55-55").WaitAsync();

            await console.HangupAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    var subOpr = x.Operation.Should().BeOfType<RedialOperationData>().Subject;
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Running);
                });

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Interviewing);
                x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                var subOpr = x.Operation.As<RedialCompletedOperationData>();
                subOpr.Type.Should().Be(OperationType.Redialing);
                subOpr.Status.Should().Be(OperationStatus.Completed);
                subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                subOpr.PhoneNumber.Should().Be("555-55-55");
            });
        }

        [Fact]
        public async Task RedialWithAlternativeNumberDifferentFromInterviewNumber_AlternativeNumberIsSaved()
        {
            var context = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1", TelephoneNumber = "123" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Redial.Init();
            });

            await console.RedialAsync("555-55-55").WaitAsync();

            var alternativeNumber = await console.MemoryMultimodeManagementService.GetInterviewVariableValueAsync(context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id, "AlternativeNumber");

            Assert.NotNull(alternativeNumber);
            Assert.Equal("555-55-55", alternativeNumber);
        }

        [Fact]
        public async Task RedialWithSameAlternativeNumber_AlternativeNumberIsNotSaved()
        {
            var telephoneNumber = "123";
            var context = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1", TelephoneNumber = telephoneNumber } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync(telephoneNumber).WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Redial.Init();
            });

            await console.RedialAsync(telephoneNumber).WaitAsync();

            var alternativeNumber = await console.MemoryMultimodeManagementService.GetInterviewVariableValueAsync(context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id, "AlternativeNumber");

            Assert.Null(alternativeNumber);
        }

        [Fact]
        public async Task Redialing_ConnectedOutcomeDuringHangup_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Redial.Init();
                x.Hangup.Init();
            });

            await console.RedialAsync("555-55-66").WaitAsync();

            console.Tasks.BeforeTriggers.Add("Hangup", async (name) => { await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected); });

            await console.HangupAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    var subOpr = x.Operation.Should().BeOfType<RedialCompletedOperationData>().Subject;
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                    subOpr.PhoneNumber.Should().Be("555-55-66");
                });

            dialer.Hangup.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task Redialing_HangupDuringOutcomeProcessing_Connected()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.Redial.Init();
                x.Hangup.Init();
            });

            await console.RedialAsync("555-55-66").WaitAsync();

            console.Tasks.BeforeTriggers.Add("ProcessRedialOutcome", (name) => console.HangupAsync());

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitAsync().CheckOperationAsync<InterviewingOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Interviewing);
                var subOpr = x.Operation.Should().BeOfType<RedialCompletedOperationData>().Subject;
                subOpr.Type.Should().Be(OperationType.Redialing);
                subOpr.Status.Should().Be(OperationStatus.Completed);
                x.Type.Should().Be(OperationType.Interviewing);
                x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                subOpr.Type.Should().Be(OperationType.Redialing);
                subOpr.Status.Should().Be(OperationStatus.Completed);
                subOpr.Outcome.Should().Be((int)CallOutcome.Connected);
                subOpr.PhoneNumber.Should().Be("555-55-66");
            });

            dialer.Hangup.History.Count.Should().Be(0);
        }
    }
}
