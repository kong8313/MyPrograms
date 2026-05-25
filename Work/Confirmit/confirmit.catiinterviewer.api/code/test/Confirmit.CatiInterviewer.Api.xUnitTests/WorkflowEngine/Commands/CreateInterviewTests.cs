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
    public class CreateInterviewTests
    {
        public CreateInterviewTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task SurveyWithDisabledDynamicRespondentsCreation_ErrorInState_SelectingOperationAgain_SuccessfullyStartChosenInterview()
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
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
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

            var interviewId = context.Interviews["S1.I1"].Id;
            consoleData = await console.SelectInterviewAsync("S1.I1").WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);

            var operation = consoleData.Operation as InterviewingOperationData;
            Assert.Equal(interviewId, operation.InterviewId);
            Assert.Equal(projectId, operation.ProjectId);
        }

        [Fact]
        public async Task TryToCreateInterviewInNonexistentSurvey_ErrorInState()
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
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Password = "Pwd", TaskChoice = TaskChoiceMode.Manual } }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole("P1").LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            var projectId = "WrongProjectId";
            consoleData = await console.CreateInterviewAsync(projectId).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.SurveyIsNotFound, consoleData.Message.Message);
            Assert.Equal(projectId, consoleData.Message.Parameters["projectId"]);
        }

        [Fact]
        public async Task TryToCreateInterviewInClosedSurvey_ErrorInState()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        },
                        Open = false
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
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.SurveyIsClosed, consoleData.Message.Message);
            Assert.Equal(projectId, consoleData.Message.Parameters["projectId"]);
        }

        [Fact]
        public async Task TryToCreateInterview_AddingRespondentsIsNotSuccessfulInRespondentsService_SelectingInterviewOperationAgain()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"}
                        },
                        IsAddingRespondentsSuccessfulInRespondentsService = false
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
        }
    }
}
