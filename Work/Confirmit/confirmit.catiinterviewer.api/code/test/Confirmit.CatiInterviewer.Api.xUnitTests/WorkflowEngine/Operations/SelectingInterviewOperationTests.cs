using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Net;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CATI.Monitoring.Common.StateData;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class SelectingInterviewOperationTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public SelectingInterviewOperationTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task PersonSetLogoutIntentDuringSelectingInterview_Logout()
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
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            consoleData = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();

            Assert.Null(consoleData);
        }

        [Fact]
        public async Task PersonSetBreakIntentDuringSelectingInterview_Break_ReturnFromBreak_StartSelectingInterview_ChooseInterview_InterviewStarted()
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
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();
            var etag1 = consoleData.ETag;

            Assert.True(etag1 > 0);
            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            var breakType = context.BreakTypes["BT1"];
            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            var etag2 = consoleData.ETag;

            Assert.Equal(OperationType.Break, consoleData.Operation.Type);
            Assert.True(etag2 > etag1);

            consoleData = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            var etag3 = consoleData.ETag;

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);
            Assert.True(etag3 > etag2);

            var projectId = context.Surveys["S1"].ProjectId;
            var interviewId = context.Interviews["S1.I1"].Id;
            consoleData = await console.SelectInterviewAsync("S1.I1").WaitAsync().GetStateAsync();
            var etag4 = consoleData.ETag;

            Assert.True(etag4 > etag3);
            Assert.Equal(1, console.LanguageService.GetSurveyLanguagesRequestsCount);
            var operation = consoleData.Operation as InterviewingOperationData;

            Assert.Equal(projectId, operation.ProjectId);
            Assert.Equal(interviewId, operation.InterviewId);
        }

        [Fact]
        public async Task TryToStartInterviewInClosedSurvey()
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
                        },
                        Open = false
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            var projectId = context.Surveys["S1"].ProjectId;
            consoleData = await console.SelectInterviewAsync("S1.I1").WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.SurveyIsClosed, consoleData.Message.Message);
            Assert.Equal(projectId, consoleData.Message.Parameters["projectId"]);
        }

        [Fact]
        public async Task TryToStartNonexistentInterview_SelectingInterviewAgain()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1"
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "User1", TaskChoice = TaskChoiceMode.Manual, Password = "Password1"
                    }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            consoleData = await console.SelectInterviewAsync(context.Surveys["S1"].ProjectId, 123).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);
        }

        [Fact]
        public async Task CommandsFromCurrentOperationAreOnlyValidForCurrentOperation()
        {
            var context = new TestData
            {
                Surveys = new[]
                {
                    new Survey { Tag = "S1", Assigns = "P1" }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", TaskChoice = TaskChoiceMode.Manual, Password = "Password1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            var selectInterviewCommand = consoleData.Commands.First(x => x.Name == "SelectInterview");

            await console.ExecuteCommandAsync(selectInterviewCommand,
                    new SelectInterviewEvent { ProjectId = context.Surveys["S1"].ProjectId, InterviewId = 123 }).WaitAsync()
                .GetStateAsync();

            consoleData = await console.ExecuteCommandAsync(selectInterviewCommand,
                    new SelectInterviewEvent { ProjectId = context.Surveys["S1"].ProjectId, InterviewId = 123 }, (int)HttpStatusCode.Conflict).WaitAsync()
                .GetStateAsync();

            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);
        }

        [Fact]
        public async Task TryToStartInterviewsWithTelephoneNumberInBlacklist()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample, TelephoneNumber = "123"},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample, TelephoneNumber = "456"}
                        },
                        IsTelephoneBlacklistSupported = true
                    }
                },
                Persons = new[]
                {
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Password = "CorrectPassword" }},
                BlacklistItems = new[]
                {
                    new BlacklistItem {Tag = "BLI1", TelephoneNumber = "123", Type = BlacklistPatternType.Equal},
                    new BlacklistItem {Tag = "BLI2", TelephoneNumber = "4", Type = BlacklistPatternType.StartWith},
                }
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            var interviewQueries = services.GetService<MemoryInterviewQueries>();
            var callQueries = services.GetService<MemoryCallQueries>();

            //try to start first interview
            consoleData = await console.SelectInterviewAsync("S1.I1").WaitAsync().GetStateAsync();
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.TelephoneNumberInBlacklist, consoleData.Message.Message);
            Assert.Equal(CallOutcome.Blacklist, interviewQueries.Interviews.Single(x => x.InterviewId == context.Interviews["S1.I1"].Id).TransientState);
            Assert.Equal(CallState.ToBeDeleted, callQueries.Calls.Single(x => x.Value.InterviewId == context.Interviews["S1.I1"].Id && x.Value.SurveyId == context.Surveys["S1"].SurveyId).Value.CallState);

            consoleData = await console.GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);

            //try to start second interview
            consoleData = await console.SelectInterviewAsync("S1.I2").WaitAsync().GetStateAsync();
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.TelephoneNumberInBlacklist, consoleData.Message.Message);
            Assert.Equal(CallOutcome.Blacklist, interviewQueries.Interviews.Single(x => x.InterviewId == context.Interviews["S1.I2"].Id).TransientState);
            Assert.Equal(CallState.ToBeDeleted, callQueries.Calls.Single(x => x.Value.InterviewId == context.Interviews["S1.I2"].Id && x.Value.SurveyId == context.Surveys["S1"].SurveyId).Value.CallState);


            consoleData = await console.GetStateAsync();
            Assert.Equal(OperationType.SelectingInterview, consoleData.Operation.Type);
        }
    }
}
