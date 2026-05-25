using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using Xunit;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class SelectTaskChoiceTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public SelectTaskChoiceTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task OperationIsSelectingTaskChoiceModeAfterLogin_If_PersonHasModesToChoseFrom()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                    }
                }},
                // adding TaskChoicePermissions fot person
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);
        }
        [Fact]
        public async Task ReturnsValidAllowedTaskChoiceOptionsToClient()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                    }
                }},
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(new TaskChoiceMode[] { TaskChoiceMode.Automatic, TaskChoiceMode.Manual }, consoleState.Person.TaskChoicePermissions);
        }
        [Fact]
        public async Task IfOnlyOneTaskChoiceAllowed_PrefernceShouldBeSetAndSelectingOperationSkipped()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                    }
                }},
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoicePermissions = TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(TaskChoicePermissions.Manual.ToString(), consoleState.Preferences.SelectedTaskChoiceMode);
            Assert.NotEqual(OperationType.SelectingTaskChoice, consoleState.Operation.Type);
        }

        [Fact]
        public async Task TaskChoiceIsSetToSurveyAssignment_SelectedChoice_SelectingSurvey()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    },
                    new Survey()
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "Person name", TaskChoicePermissions = TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Automatic, Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync();

            var consoleState = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);
            //select task choice mode
            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();

            // Currently commented logic in ConsoleOperationCOntroller, line 141

            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);

            // select first survey and check that we start interview in first survey
            var firstProjectId = context.Surveys["S1"].ProjectId;
            consoleState = await console.SelectSurveyAsync(firstProjectId).WaitAsync().GetStateAsync();
            var operation = consoleState.Operation as InterviewingOperationData;
            Assert.Equal(firstProjectId, operation.ProjectId);

            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);


        }

        [Fact]
        public async Task SwitchingTaskChoice_TaskChoiceIntentDeactivated()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                    }
                }},
                Persons = new[] { new Person { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoicePermissions = TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);

            state = await console.SelectTaskChoiceAsync(TaskChoiceMode.Manual).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);

            state = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);

            state = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, state.Operation.Type);

            Assert.False(state.Intents.SelectTaskChoice);
        }

        [Fact]
        public async Task SwitchTaskChoiceAndSurveyWithPredictiveAndNotPredictiveDialingMode()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", DialingMode = DialingMode.Predictive, ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample},
                        }
                    },
                    new Survey
                    {
                        Tag = "S2", Assigns = "P1", ProjectId = "p12346",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S2.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", Password = "CorrectPassword",
                        TaskChoicePermissions = TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual
                    }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();
            var dialer = services.GetDialerSimulator();

            await console.LoginAsync().WaitAsync().SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync();

            var firstProjectId = context.Surveys["S1"].ProjectId;
            var firstInterviewId = context.Interviews["S1.I2"].Id;

            //start interview in survey assignment mode in predictive survey, set ChangeTaskChoiceIntent and complete interview
            await console.SelectSurveyAsync(firstProjectId).EnableTelephonyAsync().WaitAsync().GetStateAsync();
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            await console.WaitInterviewAsync("S1.I1");
            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();
            var state = await console.WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, state.Operation.Type);
            dialer.Login.History.Count.Should().Be(1);
            dialer.Logout.History.Count.Should().Be(0);

            //select manual task choice and successfully complete interview in not predictive survey
            state = await console.SelectTaskChoiceAsync(TaskChoiceMode.Manual).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);
            var secondProjectId = context.Surveys["S2"].ProjectId;
            var secondInterviewId = context.Interviews["S2.I1"].Id;
            await console.SelectInterviewAsync(secondProjectId, secondInterviewId).WaitInterviewAsync("S2.I1").GetStateAsync();
            await console.CompleteInterviewAsync().WaitAsync();
            dialer.Login.History.Count.Should().Be(2);
            dialer.Logout.History.Count.Should().Be(1);

            //try to start interview in predictive survey in manual mode
            await console.SelectInterviewAsync(firstProjectId, firstInterviewId).WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.PredictiveDialingAvailableOnlyInSurveySelectionMode);
                operation.Incident.Should().Be(Incidents.IncompatibleTaskChoiceAndSurveyDialingMode);
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.ContinueWithoutDialer, ConfirmOption.Cancel });
            });

            //continue without dialer
            state = await console.ConfirmAsync(ConfirmOption.ContinueWithoutDialer).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);
            Assert.False(state.Telephony.LoggedInToDialer);
            dialer.Login.History.Count.Should().Be(2);
            dialer.Logout.History.Count.Should().Be(2);
        }

        [Fact]
        public async Task StartInterviewInManualModeFromPredictiveSurveyAfterLoginToDialer_ContinueWithoutDialerSuccessful()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", DialingMode = DialingMode.Predictive, ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", Password = "CorrectPassword",
                        TaskChoice = TaskChoiceMode.Manual
                    }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();

            await console.LoginAsync().WaitAsync();
            var firstProjectId = context.Surveys["S1"].ProjectId;
            var firstInterviewId = context.Interviews["S1.I1"].Id;

            //try to start interview in predictive survey in manual mode
            await console.SelectInterviewAsync(firstProjectId, firstInterviewId).WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.PredictiveDialingAvailableOnlyInSurveySelectionMode);
                operation.Incident.Should().Be(Incidents.IncompatibleTaskChoiceAndSurveyDialingMode);
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.ContinueWithoutDialer, ConfirmOption.Cancel });
            });

            //continue without dialer
            var state = await console.ConfirmAsync(ConfirmOption.ContinueWithoutDialer).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);
            Assert.False(state.Telephony.LoggedInToDialer);
        }

        [Fact]
        public async Task StartInterviewInManualModeFromPredictiveSurvey_CancelSuccessful()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", DialingMode = DialingMode.Predictive, ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", Password = "CorrectPassword",
                        TaskChoicePermissions = TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual
                    }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");
            var context = services.GetContext();

            await console.LoginAsync().WaitAsync().SelectTaskChoiceAsync(TaskChoiceMode.Manual).WaitAsync().GetStateAsync();
            var firstSurvey = context.Surveys["S1"];
            var firstInterviewId = context.Interviews["S1.I1"].Id;

            //try to start interview in predictive survey in manual mode
            await console.SelectInterviewAsync(firstSurvey.ProjectId, firstInterviewId).WaitAsync().CheckOperationAsync<ConfirmOperationData>(operation =>
            {
                operation.Message.Message.Should().Be(MessageCode.PredictiveDialingAvailableOnlyInSurveySelectionMode);
                operation.Incident.Should().Be(Incidents.IncompatibleTaskChoiceAndSurveyDialingMode);
                operation.Options.Should().BeEquivalentTo(new[] { ConfirmOption.ContinueWithoutDialer, ConfirmOption.Cancel });
            });

            var call = console.CallQueries.GetCallEntity(firstSurvey.SurveyId, firstInterviewId);
            Assert.Equal(CallState.InterviewInProgress, call.CallState);

            //continue with cancel option
            var state = await console.ConfirmAsync(ConfirmOption.Cancel).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);

            call = console.CallQueries.GetCallEntity(firstSurvey.SurveyId,
                firstInterviewId);
            Assert.Equal(CallState.Scheduled, call.CallState);
        }
        
        [Fact]
        public async Task EnforceManualSelectionForCellPhonePerson_SkipsTaskChoiceIfManualDialType()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1", DialingMode = DialingMode.Predictive, ProjectId = "p12345",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", Password = "CorrectPassword",
                        DialType = DialType.Manual,
                        TaskChoicePermissions = TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Automatic
                    }
                },
                SystemSettings = new Dictionary<string, object>
                {
                    { "Console.EnforceManualSelectionForCellPhonePerson", true }
                }
            }.Create().InitializeServices(_outputHelper);

            var console = services.GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, state.Operation.Type);
        }
    }
}
