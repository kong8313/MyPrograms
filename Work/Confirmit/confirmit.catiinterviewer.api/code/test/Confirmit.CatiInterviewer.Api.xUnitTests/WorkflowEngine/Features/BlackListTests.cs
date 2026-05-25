using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class BlackListTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public BlackListTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task DialBlacklistedNumber_BlacklistedCalloutcomeReturned()
        {
            var blacklistedNumber = "12345";
            var services = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", TelephoneNumber = "123"},
                        },
                        IsTelephoneBlacklistSupported = true,
                        DialingMode = DialingMode.Preview
                    }
                },
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1"}},
                BlacklistItems = new[]
                {
                    new BlacklistItem {Tag = "BLI1", TelephoneNumber = blacklistedNumber, Type = BlacklistPatternType.Equal},
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            await console.LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync(blacklistedNumber).WaitAsync().ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    x.Operation.Should().BeNull();
                });
            var internalState = await console.GetInternalStateAsync();
            var operation = (internalState.Workflow as InterviewingWorkflowController.State).Operation as InterviewingOperationController.State;
            Assert.Equal(CallOutcome.Blacklist, operation.CallOutcome);
        }

        [Fact]
        public async Task RedialBlacklistedNumber_BlacklistedCalloutcomeReturned()
        {
            var blacklistedNumber = "12345";
            var services = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", TelephoneNumber = "123"},
                        },
                        IsTelephoneBlacklistSupported = true,
                        DialingMode = DialingMode.Preview
                    }
                },
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1"}},
                BlacklistItems = new[]
                {
                    new BlacklistItem {Tag = "BLI1", TelephoneNumber = blacklistedNumber, Type = BlacklistPatternType.Equal},
                }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();

            await console.RedialAsync(blacklistedNumber).WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    var subOpr = x.Operation.As<RedialCompletedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Completed);
                    subOpr.Outcome.Should().Be((int)CallOutcome.Blacklist);
                    subOpr.PhoneNumber.Should().Be(blacklistedNumber);
                });
        }
    }
}
