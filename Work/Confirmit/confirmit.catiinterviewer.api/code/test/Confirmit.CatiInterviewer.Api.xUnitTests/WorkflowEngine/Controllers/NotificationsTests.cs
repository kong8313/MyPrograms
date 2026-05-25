using Confirmit.NetCore.Cati.TestFramework;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Xunit;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Controllers
{
    public class NotificationsTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public NotificationsTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task SelectSurvey_AutomaticIdChanged_FinishInterview_NewInterviewAssigned()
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
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } }
            }.Create();

            var person = context.Persons["P1"];
            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            var firstProjectId = context.Surveys["S1"].ProjectId;
            consoleData = await console.SelectSurveyAsync(firstProjectId).WaitAsync().GetStateAsync();

            var operation = consoleData.Operation as InterviewingOperationData;

            Assert.Equal(firstProjectId, operation.ProjectId);
            Assert.NotNull(operation);

            var secondSurvey = context.Surveys["S2"];

            await console.NotifyAutomaticSurveyChangedAsync(person.Id, secondSurvey.SurveyId).WaitAsync();

            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            operation = consoleData.Operation as InterviewingOperationData;

            Assert.NotNull(operation);
            Assert.Equal(secondSurvey.ProjectId, operation.ProjectId);
        }

        [Fact]
        public async Task AutomaticIdChanged_FinishInterview_NewInterviewAssigned_NotificationMessageSent()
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
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1", Password = "CorrectPassword" } }
            }.Create();

            var person = context.Persons["P1"];
            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);

            var secondSurvey = context.Surveys["S2"];

            await console.NotifyAutomaticSurveyChangedAsync(person.Id, secondSurvey.SurveyId).WaitAsync();

            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            var operation = consoleData.Operation as InterviewingOperationData;

            Assert.NotNull(operation);
            Assert.Equal(secondSurvey.ProjectId, operation.ProjectId);
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.SurveySwitchNotification, consoleData.Message.Message);
        }

        [Fact]
        public async Task AutomaticIdChanged_ChangeTaskChoice_NotificationMessageNotSent_BackToSurveyAssignment_NewSurveyAssigned_NotificationMessageNotSent()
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
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample}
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
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Choice, TaskChoicePermissions = TaskChoicePermissions.SurveyAssignment | TaskChoicePermissions.Automatic, AutomaticSurvey = "S1", Password = "CorrectPassword" } }
            }.Create();

            var person = context.Persons["P1"];
            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingTaskChoice, consoleData.Operation.Type);

            await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync();
            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();

            var secondSurvey = context.Surveys["S2"];

            await console.NotifyAutomaticSurveyChangedAsync(person.Id, secondSurvey.SurveyId).WaitAsync();

            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingTaskChoice, consoleData.Operation.Type);

            consoleData = await console.SelectTaskChoiceAsync(TaskChoiceMode.Automatic).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Null(consoleData.Message);


            await console.UpdateSelectTaskChoiceIntentAsync(true).WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();
            consoleData = await console.SelectTaskChoiceAsync(TaskChoiceMode.SurveyAssignment).WaitAsync().GetStateAsync();

            var operation = consoleData.Operation as InterviewingOperationData;

            Assert.NotNull(operation);
            Assert.Equal(secondSurvey.ProjectId, operation.ProjectId);
        }

    }
}
