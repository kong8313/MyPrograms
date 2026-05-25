using Confirmit.NetCore.Cati.TestFramework;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using System.Net;
using Confirmit.NetCore.Cati.Framework.Common;
using System.Linq;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Commands
{
    public class TaskChoiceTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public TaskChoiceTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task CommandOnlyAvailableIfTaskChoicePermissionsNotEmptyAndOperationIsSelectingTaskChoice()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2" }
                    }
                }},
                Persons = new[] { new Person() { Tag = "P1", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);
            Assert.Contains(consoleState.Commands, command => command.Name == "SelectTaskChoice");
            Assert.DoesNotContain(consoleState.Commands, command => command.Name == "ReturnFromTaskChoice");
            Assert.DoesNotContain(consoleState.Commands, command => command.Name == "UpdateTaskChoiceIntent");

            //select task choice to pass through selecting choice operation
            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.Automatic).WaitAsync().GetStateAsync();
            // interviewing operation
            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);
            Assert.DoesNotContain(consoleState.Commands, command => command.Name == "SelectTaskChoice");
            Assert.Contains(consoleState.Commands, command => command.Name == "UpdateTaskChoiceIntent");
        }
        [Fact]
        public async Task SelectingTaskChoiceUpdatesPreferences()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2" }
                    }
                }},
                Persons = new[] { new Person() { Tag = "P1", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            // No preferences yet set
            Assert.Equal("", consoleState.Preferences.SelectedTaskChoiceMode);
            //select task choice
            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.Manual).WaitAsync().GetStateAsync();

            Assert.Equal(TaskChoicePermissions.Manual.ToString(), consoleState.Preferences.SelectedTaskChoiceMode);
        }
        [Fact]
        public async Task UpdatesTaskChoiceIntentDuringInterview()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2" }
                    }
                }},
                Persons = new[] { new Person() { Tag = "P1", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync();
            //select task choice to pass through selecting choice operation
            var consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.Automatic).WaitAsync().GetStateAsync();
            // interviewing operation
            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);

            //sending intention to change task choice
            consoleState = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
            Assert.True(consoleState.Intents.SelectTaskChoice);
        }
        [Fact]
        public async Task UpdatesBreakIntentDuringChoiceSelection()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2" }
                    }
                }},
                Persons = new[] { new Person() { Tag = "P1", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();

            //execute command to start break
            var breakType = consoleState.Settings.BreakTypes.First();
            consoleState = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(consoleState.Intents.BreakTypeId);

            //select task choice to pass through selecting choice operation
            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.Manual).WaitAsync().GetStateAsync();
            // break operation
            Assert.Equal(OperationType.Break, consoleState.Operation.Type);
        }

        [Fact]
        public async Task IfTaskChoiceIntentSet_OperationShouldChangeToSelectingTaskChoiceOperationAfterInterviewFinished()
        {
            var context = new TestData()
            {
                Surveys = new[]{ new Survey() { Tag = "S1", Assigns = "P1", Interviews = new[] {
                        new Interview() {Tag = "S1.I2" }
                    }
                }},
                Persons = new[] { new Person() { Tag = "P1", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync();
            //select task choice to pass through selecting choice operation
            var consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.Automatic).WaitAsync().GetStateAsync();
            // interviewing operation
            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);

            //sending intention to change task choice
            consoleState = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
            Assert.True(consoleState.Intents.SelectTaskChoice);

            //complete interview
            consoleState = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);
        }
        [Fact]
        public async Task CanOnlySelectTaskChoiceModeFromAllowedList()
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
                            new Interview() {Tag = "S1.I1" },
                            new Interview() {Tag = "S1.I2" }
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } },
                BreakTypes = new BreakType[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole(personTag: "P1").LoginAsync().WaitAsync();

            //SurveyAssignment is not allowed, passing 409 http code as expected response from server
            var consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment, (int)HttpStatusCode.Conflict).WaitAsync().GetStateAsync();

            Assert.NotEqual(TaskChoicePermissions.SurveyAssignment.ToString(), consoleState.Preferences.SelectedTaskChoiceMode);
            // still in selecting task choice operation
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);
        }

        [Fact]
        public async Task Login_SelectTaskChoiceScreen_Logout()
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
                            new Interview() {Tag = "S1.I1" },
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.Manual } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);
            consoleState = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(consoleState);
        }

        [Fact]
        public async Task SelectSurveySelection_SetTaskChoiceIntent_TaskChoiceSelectionScreen()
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
                            new Interview() {Tag = "S1.I1" },
                        }
                    },
                    new Survey()
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview() {Tag = "S2.I1" },
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);

            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);

            consoleState = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);
        }

        [Fact]
        public async Task SelectSurveyOnly_SelectSurvey_ChangeTaskChoiceAvailable()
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
                            new Interview() {Tag = "S1.I1" },
                        },
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);

            //select first survey and check that we start interview in first survey
            var firstProjectId = context.Surveys["S1"].ProjectId;
            consoleState = await console.SelectSurveyAsync(firstProjectId).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
            //complete interview
            consoleState = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);
        }
        [Fact]
        public async Task SurveySelection_SelectSurvey_SetTaskChoiceIntent_FinishInterview_ReselectSurvey()
        {
            var context = new TestData()
            {
                Surveys = new[]{
                    new Survey() {
                        Tag = "S1",
                        Assigns = "P1",
                        Interviews = new[] {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", Name = "Person name", Password = "CorrectPassword", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);
            //select first survey and check that we start interview in first survey
            var firstProjectId = context.Surveys["S1"].ProjectId;
            consoleState = await console.SelectSurveyAsync(firstProjectId).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();

            //complete interview from first survey and check operation
            consoleState = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);
            consoleState = await console.SelectSurveyAsync(firstProjectId).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);
        }

        [Fact]
        public async Task SelectSurveyAssignment_GoBreak_ReturnBreak_SurveySelectionOperation()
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
                            new Interview() {Tag = "S1.I1" },
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);

            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);

            var breakType = consoleState.Settings.BreakTypes.First();
            await console.UpdateBreakIntentAsync(breakType.Id).WaitBreakAsync();

            consoleState = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);
        }

        [Fact]
        public async Task SelectSurveyAssignment_FinishInterview_SelectSurveyAssignment_GoOnBreak_FinishBreak_SurveySelectionOperation()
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
                            new Interview() {Tag = "S1.I1" },
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);

            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);

            var firstProjectId = context.Surveys["S1"].ProjectId;
            consoleState = await console.SelectSurveyAsync(firstProjectId).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, consoleState.Operation.Type);

            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();

            consoleState = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);

            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);

            var breakType = consoleState.Settings.BreakTypes.First();
            await console.UpdateBreakIntentAsync(breakType.Id).WaitBreakAsync();

            consoleState = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);
        }

        [Fact]
        public async Task SelectManual_ChangeTaskChoice_SelectSurveyAssignment_GoBreak_ReturnBreak_SurveySelectionOperation()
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
                            new Interview() {Tag = "S1.I1" },
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoicePermissions = TaskChoicePermissions.Automatic | TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Manual } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleState = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);

            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.Manual).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, consoleState.Operation.Type);

            consoleState = await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingTaskChoice, consoleState.Operation.Type);

            consoleState = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);

            var breakType = consoleState.Settings.BreakTypes.First();
            await console.UpdateBreakIntentAsync(breakType.Id).WaitBreakAsync();

            consoleState = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleState.Operation.Type);
        }
    }
}
