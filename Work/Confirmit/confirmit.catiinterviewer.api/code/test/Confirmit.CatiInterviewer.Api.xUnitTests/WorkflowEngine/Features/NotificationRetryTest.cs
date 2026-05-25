using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class NotificationRetryTest
    {
        public NotificationRetryTest(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task AutomaticDial_SendTwoNotifyOutcomeRequestsWithTheSameId_SecondRequestIsIgnored()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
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

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x => x.Type.Should().Be(OperationType.Waiting));

            dialer.FixNotificationId();

            dialer.CompleteCall.History.Count.Should().Be(0);

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy);
            await console.WaitAsync();

            dialer.CompleteCall.History.Count.Should().Be(1);

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I2", CallOutcome.Busy);
            await console.WaitAsync();

            dialer.CompleteCall.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task PreviewInPredictive_SendTwoScreenPopRequestsWithTheSameId_SecondRequestIsIgnored()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", ProjectId = "p12345", DialingMode = DialingMode.Predictive, Interviews = new[]
                        {
                            new Interview { Tag = "S1.I1", DialingMode = DialingMode.Preview }
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitAsync();
            dialer.Login.History[0].IsPredictive.Should().BeTrue();

            dialer.FixNotificationId();

            await dialer.SendScreenPopForPreviewDialingModeForNonExistCallAsync("D1", "P1", "S1", "S1.I1", 1);

            await dialer.SendScreenPopForPreviewDialingModeAsync("D1", "P1", "S1", "S1.I1");

            var state = await console.GetStateAsync();

            state.Operation.Should().BeOfType<SimpleOperationData>();
        }

        [Fact]
        public async Task Dial_SendTwoCallDroppedByRespondentRequestsWithTheSameId_SecondRequestIsIgnored()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[]
                        {
                            new Interview { Tag = "S1.I1" },
                            new Interview { Tag = "S1.I2" }
                        }
                    }
                },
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

            var dialer = services.GetDialerSimulator();
            dialer.FixNotificationId();

            await services.GetDialerSimulator().SendCallDroppedByRespondentAsync("P1", "D1", "S1", "S1.I1");

            await console.WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    x.Operation.Should().BeNull();
                });

            await console.CompleteInterviewAsync().WaitInterviewAsync("S1.I2");

            await console.DialAsync("555-55-55").WaitAsync();

            await services.GetDialerSimulator().SendCallDroppedByRespondentAsync("P1", "D1", "S1", "S1.I2");

            await console.WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                });

        }
    }
}
