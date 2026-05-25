using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Commands
{
    public class ClearMessageStateTests
    {
        public ClearMessageStateTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task GetErrorMessage_ClearMessageState_GetEmptyMessage()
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
                        },
                        IsRespondentsDynamicCreationAllowed = false
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Password = "Pwd", TaskChoice = TaskChoiceMode.Manual } }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole("P1").LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            var projectId = context.Surveys["S1"].ProjectId;
            consoleData = await console.CreateInterviewAsync(projectId).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.DynamicRespondentsCreationFeatureDisabled, consoleData.Message.Message);
            Assert.Equal(projectId, consoleData.Message.Parameters["projectId"]);

            consoleData = await console.ClearMessageStateAsync().WaitAsync().GetStateAsync();
            Assert.Null(consoleData.Message);
        }
    }
}
