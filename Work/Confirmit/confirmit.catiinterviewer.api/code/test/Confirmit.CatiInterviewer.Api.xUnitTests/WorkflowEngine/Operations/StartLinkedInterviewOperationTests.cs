using System.Linq;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Xunit;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class StartLinkedInterviewOperationTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public StartLinkedInterviewOperationTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task SetLinkedInterview_LinkedInterviewStarted_HistoryRecordCorrect()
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
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "TestRespondent1"}
                        }
                    },
                    new Survey
                    {
                        Tag = "S2",
                        ProjectId = "p12346",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", RespondentName = "TestRespondent1"}
                        }
                    }
                },
                Persons = new[]
                    {new Person {Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment}}
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            //start first interview and check fields for linked interviews
            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("777-77-77").WaitAsync();
            var internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedCallId);
            Assert.Null(internalState.Task.LinkedChain);

            //set linked interview for the for the current interview
            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S2.I1");
            internalState = await console.GetInternalStateAsync();
            Assert.NotNull(internalState.Task.LinkedCallId);
            var operation = (await console.GetStateAsync()).Operation as InterviewingOperationData;
            Assert.False(operation.IsLinkedInterview);

            //complete first interview and check that second linked interview started
            await console.CompleteInterviewAsync().WaitInterviewAsync("S2.I1");
            await console.DialAsync("555-55-55").WaitAsync();
            internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedCallId);
            Assert.NotNull(internalState.Task.LinkedChain);
            Assert.Single(internalState.Task.LinkedChain);
            var item = internalState.Task.LinkedChain.First();
            Assert.Equal(context.Interviews["S1.I1"].Id, item.InterviewId);
            Assert.Equal(context.Surveys["S1"].SurveyId, item.SurveyId);
            dialer.CompleteCall.History.Count.Should().Be(0);
            dialer.SetNextInterview.History.Count.Should().Be(1);
            operation = (await console.GetStateAsync()).Operation as InterviewingOperationData;
            Assert.True(operation.IsLinkedInterview);

            //complete linked interview
            await console.CompleteInterviewAsync().WaitAsync();
            internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedCallId);
            Assert.Null(internalState.Task.LinkedChain);
            Assert.Null(internalState.Task.LinkedInterviewSessionId);
            dialer.CompleteCall.History.Count.Should().Be(1);

            //check history records
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.Equal(1, interviewHistory.LinkedInterviewSessionId);

            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S2"].ProjectId, context.Interviews["S2.I1"].Id);
            Assert.Equal(1, interviewHistory.LinkedInterviewSessionId);
        }

        [Fact]
        public async Task SetLinkedInterview_LinkedInterviewCompletedWithCustomCode_CorrectStatusNameExpected()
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
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "TestRespondent1"}
                        }
                    },
                    new Survey
                    {
                        Tag = "S2",
                        ProjectId = "p12346",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", RespondentName = "TestRespondent1"}
                        }
                    }
                },
                Persons = new[]
                    {new Person {Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment}}
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            //start first interview and check fields for linked interviews
            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("777-77-77").WaitAsync();
            var internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedCallId);
            Assert.Null(internalState.Task.LinkedChain);

            //set linked interview for the for the current interview
            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S2.I1");
            internalState = await console.GetInternalStateAsync();
            Assert.NotNull(internalState.Task.LinkedCallId);
            var operation = (await console.GetStateAsync()).Operation as InterviewingOperationData;
            Assert.False(operation.IsLinkedInterview);

            //complete first interview and check that second linked interview started
            await console.CompleteInterviewAsync().WaitInterviewAsync("S2.I1");
            await console.DialAsync("555-55-55").WaitAsync();
            internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedCallId);
            Assert.NotNull(internalState.Task.LinkedChain);
            Assert.Single(internalState.Task.LinkedChain);
            var item = internalState.Task.LinkedChain.First();
            Assert.Equal(context.Interviews["S1.I1"].Id, item.InterviewId);
            Assert.Equal(context.Surveys["S1"].SurveyId, item.SurveyId);
            dialer.CompleteCall.History.Count.Should().Be(0);
            dialer.SetNextInterview.History.Count.Should().Be(1);

            operation = (await console.GetStateAsync()).Operation as InterviewingOperationData;
            Assert.True(operation.IsLinkedInterview);

            //complete linked interview
            await console.CompleteInterviewAsync(35).WaitAsync();
            internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedCallId);
            Assert.Null(internalState.Task.LinkedChain);
            Assert.Null(internalState.Task.LinkedInterviewSessionId);
            dialer.CompleteCall.History.Count.Should().Be(1);
            dialer.CompleteCall.History[0].InterviewStatusCode.Should().Be(35);
            dialer.CompleteCall.History[0].InterviewStatusName.Should().Be("Custom5");

            //check history records
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.Equal(1, interviewHistory.LinkedInterviewSessionId);

            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S2"].ProjectId, context.Interviews["S2.I1"].Id);
            Assert.Equal(1, interviewHistory.LinkedInterviewSessionId);
        }

        [Fact]
        public async Task LinkedInterviewChain_StartOneLinkedInterview_ReturnToPrevious_StartAnotherLinkedInterview_ReturnToPrevious_LinkedChainCorrect()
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
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "TestRespondent1"}
                        }
                    },
                    new Survey
                    {
                        Tag = "S2",
                        ProjectId = "p12346",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", RespondentName = "TestRespondent2"},
                            new Interview {Tag = "S2.I2", RespondentName = "TestRespondent3"}
                        }
                    }
                },
                Persons = new[]
                    {new Person {Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment}}
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();

            console.MemoryMultimodeManagementService.OnCompleteInterviewFunc =
                (companyId, interviewId, parameters) => false;

            //start master interview
            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync()
                .WaitInterviewAsync("S1.I1");

            //set linked interview
            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S2.I1");
            var internalState = await console.GetInternalStateAsync();

            //complete master interview and start linked interview
            await console.CompleteInterviewAsync().WaitInterviewAsync("S2.I1");
            internalState = await console.GetInternalStateAsync();
            Assert.Single(internalState.Task.LinkedChain);

            //set previous(master) interview as linked
            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S1.I1");

            //complete linked interview and start master again
            await console.CompleteInterviewAsync().WaitInterviewAsync("S1.I1");
            internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedChain);

            //set next linked interview and complete master interview
            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S2.I2");
            await console.CompleteInterviewAsync().WaitInterviewAsync("S2.I2");
            internalState = await console.GetInternalStateAsync();
            Assert.Single(internalState.Task.LinkedChain);

            //set previous(master) interview as linked
            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S1.I1");
            await console.CompleteInterviewAsync().WaitInterviewAsync("S1.I1");
            internalState = await console.GetInternalStateAsync();
            Assert.Null(internalState.Task.LinkedChain);
        }

        [Fact]
        public async Task LinkedInterviewChain_TelephoneConnectionStatePreserved()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        ProjectId = "p12345",
                        DialingMode = DialingMode.Automatic,
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "TestRespondent1"}
                        }
                    },
                    new Survey
                    {
                        Tag = "S2",
                        ProjectId = "p12346",
                        DialingMode = DialingMode.Automatic,
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", RespondentName = "TestRespondent2"}
                        }
                    }
                },
                Persons = new[]
                    {new Person {Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1"}}
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.Dialing);
                });
            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S2.I1");

            console.MemoryMultimodeManagementService.OnCompleteInterviewFunc =
                (companyId, interviewId, parameters) => false;

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            dialer.Configure(x => x.Redial.Init());

            await console.RedialAsync("555-55-55").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(Api.Controllers.Dto.OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connecting);
                    var subOpr = x.Operation.As<SubOperationData>();
                    subOpr.Type.Should().Be(Api.Controllers.Dto.OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Running);
                });

            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy);

            await console.CompleteInterviewAsync().WaitInterviewAsync("S2.I1");

            var internalState = await console.GetInternalStateAsync();

            var operation = (internalState.Workflow as InterviewingWorkflowController.State).Operation as InterviewingOperationController.State;

            Assert.False(internalState.ConnectionState.Connected);
            Assert.Equal(CallOutcome.Busy, operation.CallOutcome);
        }

        [Fact]
        public async Task LinkedInterviewsChain_TryToStartBreak_BreakStartedAfterChainOfLinkedInterviews()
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
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", RespondentName = "TestRespondent1"}
                        }
                    },
                    new Survey
                    {
                        Tag = "S2",
                        ProjectId = "p12346",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", RespondentName = "TestRespondent1"}
                        }
                    }
                },
                Persons = new[]
                    {new Person {Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment}},
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();

            await console.LoginAsync().WaitAsync().SelectSurveyAsync(context.Surveys["S1"].ProjectId).EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            await console.DialAsync("777-77-77").WaitAsync();

            await console.TaskQueries.SetLinkedInterviewToTask("P1", "S2.I1");

            await console.UpdateBreakIntentAsync("BT1").WaitAsync();

            await console.CompleteInterviewAsync().WaitInterviewAsync("S2.I1");
            await console.DialAsync("555-55-55").WaitAsync();

            await console.CompleteInterviewAsync().WaitBreakAsync("BT1");
        }
    }
}
