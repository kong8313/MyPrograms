using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using System.Collections.Generic;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Controllers
{
    public class ConsoleMessageControllerTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public ConsoleMessageControllerTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task NewMessageNotificationSent_NoMessagingSetting_State_NotUpdated()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                    },
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } },
                SystemSettings = new Dictionary<string, object>()
                {
                    { "Console.EnableMessageFormToolbarButton", false },
                }
            }.Create();

            var person = context.Persons["P1"];
            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            await console.NotifySupervisorMessageAsync(new int[] { person.Id }, "SupervisorName", "SupervisorText").WaitAsync();

            consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(0, consoleData.UnreadMessageCount);
            Assert.Null(consoleData.SupervisorMessage);
        }

        [Fact]
        public async Task NewMessageNotificationSent_SupervisorMessage_And_UnreadCount_Updated()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                    },
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } }
            }.Create();

            var person = context.Persons["P1"];
            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            await console.NotifySupervisorMessageAsync(new int[] { person.Id }, "SupervisorName", "SupervisorText").WaitAsync();

            consoleData = await console.GetStateAsync();

            Assert.Equal(1, consoleData.UnreadMessageCount);
            Assert.Equal("SupervisorName", consoleData.SupervisorMessage.SupervisorName);
            Assert.Equal("SupervisorText", consoleData.SupervisorMessage.Message);
        }

        [Fact]
        public async Task ClearSupervisorMessageCommand_SupervisorMessageRemoved()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                    },
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } }
            }.Create();

            var person = context.Persons["P1"];
            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            await console.NotifySupervisorMessageAsync(new int[] { person.Id }, "SupervisorName", "SupervisorText").WaitAsync();

            consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.NotNull(consoleData.SupervisorMessage);

            consoleData = await console.ClearSupervisorMessageAsync().WaitAsync().GetStateAsync();

            Assert.Null(consoleData.SupervisorMessage);
        }

        [Fact]
        public async Task OnMultipleLogin_UnreadMessagesUpdatedCorrectly()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                    },
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } },
                Messages = new[] { new Message() { Tag = "M1", SupervisorName = "Supervisor", Body = "Message", IsSeen = false, OneWayMessage = true } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            consoleData = await console.LoginAsync().WaitAsync().GetStateAsync();

            Assert.Equal(1, consoleData.UnreadMessageCount);
        }
    }
}
