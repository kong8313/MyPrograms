using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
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
    public class SelectingSurveyOperationTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public SelectingSurveyOperationTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task TwoSurveysWithInterviews_PersonWithSurveyAssignmentTaskChoice_SelectFirstSurvey_NoCallAfterComplete2InterviewsFromChosenSurvey()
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
                Persons = new[] { new Person { Tag = "P1", Name = "Person name", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            await console.LoginAsync().WaitAsync();

            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            //select first survey and check that we start interview in first survey
            var firstProjectId = context.Surveys["S1"].ProjectId;
            consoleData = await console.SelectSurveyAsync(firstProjectId).WaitAsync().GetStateAsync();
            Assert.Equal(1, console.LanguageService.GetSurveyLanguagesRequestsCount);

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);

            var operation = consoleData.Operation as InterviewingOperationData;

            Assert.Equal(firstProjectId, operation.ProjectId);

            //complete interview from first survey and check operation
            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            operation = consoleData.Operation as InterviewingOperationData;
            Assert.Equal(firstProjectId, operation.ProjectId);

            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.NoCalls, consoleData.Operation.Type);
        }

        [Fact]
        public async Task TwoSurveysWithInterview_PersonWithSurveyAssignmentTaskChoiceAndAutomaticSurvey_StartInterviewAfterLogin_NoCallsAfterCompleteInterview()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P2",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    },
                    new Survey()
                    {
                        Tag = "S2", Assigns = "P2",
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
                        Tag = "P2", TaskChoice = TaskChoiceMode.SurveyAssignment,  Password = "Password", AutomaticSurvey = "S2"
                    }

                }
            }.Create();

            var secondProjectId = context.Surveys["S2"].ProjectId;

            var console = context.InitializeServices(_outputHelper).GetConsole("P2");

            await console.LoginAsync().WaitAsync();

            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);

            var operation = consoleData.Operation as InterviewingOperationData;

            Assert.Equal(secondProjectId, operation.ProjectId);

            //complete interview and check operation
            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.NoCalls, consoleData.Operation.Type);
        }

        [Fact]
        public async Task PersonWithSurveyAssignmentTaskChoice_PersonSetLogoutIntent_Logout()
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
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        DialType = DialType.Manual, Password = "CorrectPassword"
                    }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            consoleData = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();

            Assert.Null(consoleData);
        }

        [Fact]
        public async Task PersonWithSurveyAssignmentTaskChoice_PersonGoToBreakDuringSelectingSurvey_PersonGoToBreakAndReturnFromBreak_SelectingSurveyOperationStartedAgain()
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
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", TaskChoice = TaskChoiceMode.SurveyAssignment,
                        DialType = DialType.Manual, Password = "CorrectPassword"
                    }
                },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            var breakType = consoleData.Settings.BreakTypes.First();
            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Break, consoleData.Operation.Type);

            consoleData = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);
        }

        [Fact]
        public async Task PersonWithSurveyAssignmentTaskChoice_PersonSelectSurveyAndUpdateBreakIntentDuringInterview_PersonGoToBreakAndReturnFromBreak_InterviewingOperationStarted()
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
                    }
                },
                Persons = new[]
                {
                    new Person
                    {
                        Tag = "P1", Name = "Person name", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword"
                    }
                },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            consoleData = await console.SelectSurveyAsync(context.Surveys["S1"].ProjectId).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);

            var breakType = consoleData.Settings.BreakTypes.First();
            await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync();

            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Break, consoleData.Operation.Type);

            consoleData = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
        }

        [Fact]
        public async Task SelectingSurvey_CompleteInterviewWithChangeSurveyIntent_StartBreak_ReturnFromBreak_SelectingSurveyOperationStarted()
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
                        }
                    },
                    new Survey
                    {
                        Tag = "S2", Assigns = "P1",
                        Interviews = new[] {new Interview {Tag = "S2.I1"} }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            await console.SelectSurveyAsync(context.Surveys["S2"].ProjectId);

            await console.UpdateSelectTaskChoiceIntentAsync(true);

            await console.CompleteInterviewAsync();

            consoleData = await console.GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            var breakType = consoleData.Settings.BreakTypes.First();
            await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync();

            await console.UpdateBreakIntentAsync((int?)null).WaitAsync();

            consoleData = await console.GetStateAsync();
            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);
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
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            await console.LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            var projectId = context.Surveys["S1"].ProjectId;
            var interviewId = context.Interviews["S1.I1"].Id;
            consoleData = await console.SelectSurveyAsync(projectId).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);
            Assert.Equal(CatiInterviewer.WorkflowEngine.Common.MessageCode.SurveyIsClosed, consoleData.Message.Message);
            Assert.Equal(projectId, consoleData.Message.Parameters["projectId"]);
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
                    new Person { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, Password = "CorrectPassword" }},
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
            Assert.Equal(OperationType.SelectingSurvey, consoleData.Operation.Type);

            var interviewQueries = services.GetService<MemoryInterviewQueries>();
            var callQueries = services.GetService<MemoryCallQueries>();

            var projectId = context.Surveys["S1"].ProjectId;
            consoleData = await console.SelectSurveyAsync(projectId).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.NoCalls, consoleData.Operation.Type);
            Assert.Equal(CallOutcome.Blacklist,
                interviewQueries.Interviews.Single(x => x.InterviewId == context.Interviews["S1.I1"].Id)
                    .TransientState);
            Assert.Equal(CallState.ToBeDeleted,
                callQueries.Calls.Single(x =>
                    x.Value.InterviewId == context.Interviews["S1.I1"].Id &&
                    x.Value.SurveyId == context.Surveys["S1"].SurveyId).Value.CallState);
            Assert.Equal(CallOutcome.Blacklist,
                interviewQueries.Interviews.Single(x => x.InterviewId == context.Interviews["S1.I2"].Id)
                    .TransientState);
            Assert.Equal(CallState.ToBeDeleted,
                callQueries.Calls.Single(x =>
                    x.Value.InterviewId == context.Interviews["S1.I2"].Id &&
                    x.Value.SurveyId == context.Surveys["S1"].SurveyId).Value.CallState);

        }
    }
}
