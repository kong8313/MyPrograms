using System;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Linq;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Commands
{
    public class BreakTests
    {
        public BreakTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task ExecuteCommand_PersonWith2InterviewsHaveBreakAfterFirst_SecondInterviewStartsSuccessfullyAfterBreak()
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
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole(personTag: "P1").LoginAsync().WaitAsync();

            //check that interview started and there is no break intent in state
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);

            //execute UpdateBreakIntent command(start break)
            var breakType = consoleData.Settings.BreakTypes.First();
            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, consoleData.Intents.BreakTypeId);

            //complete interview
            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(OperationType.Break, consoleData.Operation.Type);

            //check break history
            var history = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.Equal(breakType.Id, history.BreakTypeId);
            Assert.False(history.Duration.HasValue);

            console.Time.Shift(TimeSpan.FromMinutes(10));

            //execute command to stop break
            consoleData = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);

            //check break history
            history = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.Equal(breakType.Id, history.BreakTypeId);
            Assert.True(history.Duration.HasValue);
            Assert.Equal(10 * 60, history.Duration);
        }

        [Fact]
        public async Task ExecuteCommand_PersonGoToBreakAndLogoutAtOneTimeDuringInterview_PersonIsLoggedOutnAfterCompleteInterview()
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
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole(personTag: "P1").LoginAsync().WaitAsync();

            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);

            //execute command to start break
            var breakType = consoleData.Settings.BreakTypes.First();
            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, consoleData.Intents.BreakTypeId);

            //set pending logout
            consoleData = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();

            Assert.True(consoleData.Intents.Logout);
            Assert.Null(consoleData.Intents.BreakTypeId);

            //execute complete interview command
            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.Null(consoleData);
        }

        [Fact]
        public async Task ExecuteCommand_PersonGoToBreakAndSendPendingLogoutDuringBreak_PersonLoggedOut()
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
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole(personTag: "P1").LoginAsync().WaitAsync();

            //check current operation - no calls (because there are no interviews) and empty break intent
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.NoCalls, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);

            //execute command to start break
            var breakType = consoleData.Settings.BreakTypes.First();
            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Break, consoleData.Operation.Type);
            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, consoleData.Intents.BreakTypeId);

            //send pending logout during break operation
            consoleData = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();

            Assert.Null(consoleData);
        }

        [Fact]
        public async Task ExecuteCommand_PersonChangeBreakTypeDuringInterview_IntentChangedAndOperationWillWithNewBreakTypeAfterCompleteInterview()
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
                            new Interview() {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
               {
                    new BreakType { Tag = "BT1" },
                    new BreakType { Tag = "BT2" }
               }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole(personTag: "P1").LoginAsync().WaitAsync();

            //check that interview started and there is no break intent in state
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);

            //execute UpdateBreakIntent command(start break)
            var breakType = consoleData.Settings.BreakTypes.First();

            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, consoleData.Intents.BreakTypeId);

            //execute UpdateBreakIntent with another break type
            breakType = consoleData.Settings.BreakTypes.Last();

            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, consoleData.Intents.BreakTypeId);

            //complete interview

            consoleData = await console.CompleteInterviewAsync().WaitAsync().GetStateAsync();

            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(OperationType.Break, consoleData.Operation.Type);

            var breakOperationData = consoleData.Operation as BreakOperationData;
            Assert.NotNull(breakOperationData);

            Assert.Equal(breakType.Name, breakOperationData.BreakType.Name);
            Assert.Equal(breakType.IsPaid, breakOperationData.BreakType.IsPaid);
            Assert.Equal(breakType.Id, breakOperationData.BreakType.Id);

            //check break history
            var history = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.Equal(breakType.Id, history.BreakTypeId);
            Assert.False(history.Duration.HasValue);
        }

        [Fact]
        public async Task ExecuteCommand_PersonChangeBreakTypeDuringBreak_IntentChangedButBreakStillOldAndIntentEmptyAfterStopBreak()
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
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1", RedThreshold = 2, YellowThreshold = 1 },
                    new BreakType { Tag = "BT2", RedThreshold = null, YellowThreshold = 3 }
                }
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var console = await serviceProvider.GetConsole(personTag: "P1").LoginAsync().WaitAsync();
            DateTime currentTime = DateTime.UtcNow;
            serviceProvider.GetService<FrozenTimeService>().UtcNow = currentTime;

            //check current operation - no calls (because there are no interviews) and empty break intent
            var consoleData = await console.GetStateAsync();

            Assert.Equal(OperationType.NoCalls, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);

            //execute command to start break
            var firstBreakType = consoleData.Settings.BreakTypes.First();

            consoleData = await console.UpdateBreakIntentAsync(firstBreakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.Break, consoleData.Operation.Type);
            Assert.NotNull(consoleData.Intents.BreakTypeId);
            Assert.Equal(firstBreakType.Id, consoleData.Intents.BreakTypeId);

            var breakOperationData = consoleData.Operation as BreakOperationData;
            Assert.NotNull(breakOperationData);

            Assert.Equal(firstBreakType.Name, breakOperationData.BreakType.Name);
            Assert.Equal(firstBreakType.IsPaid, breakOperationData.BreakType.IsPaid);
            Assert.Equal(firstBreakType.RedThresholdInSec, breakOperationData.BreakType.RedThresholdInSec);
            Assert.Equal(firstBreakType.YellowThresholdInSec, breakOperationData.BreakType.YellowThresholdInSec);
            Assert.Equal(currentTime, breakOperationData.StartTime);
            Assert.Equal(firstBreakType.Id, breakOperationData.BreakType.Id);

            //execute command to change break type during break with another break type
            var secondBreakType = consoleData.Settings.BreakTypes.Last();
            consoleData = await console.UpdateBreakIntentAsync(secondBreakType.Id).WaitAsync().GetStateAsync();

            Assert.Equal(secondBreakType.Id, consoleData.Intents.BreakTypeId);

            breakOperationData = consoleData.Operation as BreakOperationData;
            Assert.NotNull(breakOperationData);

            Assert.Equal(firstBreakType.Name, breakOperationData.BreakType.Name);
            Assert.Equal(firstBreakType.IsPaid, breakOperationData.BreakType.IsPaid);
            Assert.Equal(firstBreakType.RedThresholdInSec, breakOperationData.BreakType.RedThresholdInSec);
            Assert.Equal(firstBreakType.YellowThresholdInSec, breakOperationData.BreakType.YellowThresholdInSec);
            Assert.Equal(firstBreakType.Id, breakOperationData.BreakType.Id);

            //execute command to stop break
            consoleData = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();

            Assert.Equal(OperationType.NoCalls, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);
        }

        [Fact]
        public async Task BreakAnLogoutIntentsReplaceEachOtherDuringInterview()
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
                            new Interview() {Tag = "S1.I1", ITS = (int) Its.FreshSample}
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole(personTag: "P1").LoginAsync().WaitAsync();
            var consoleData = await console.GetStateAsync();

            //check that interview started and there is no break and logout intents in state
            Assert.Null(consoleData.Intents.BreakTypeId);
            Assert.False(consoleData.Intents.Logout);
            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);

            //execute UpdateBreakIntent command(start break) and check intents
            var breakType = consoleData.Settings.BreakTypes.First();
            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Equal(breakType.Id, consoleData.Intents.BreakTypeId);
            Assert.False(consoleData.Intents.Logout);

            //set logout intent and check intents
            consoleData = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Null(consoleData.Intents.BreakTypeId);
            Assert.True(consoleData.Intents.Logout);

            //execute UpdateBreakIntent command(start break) again and check intents
            breakType = consoleData.Settings.BreakTypes.First();
            consoleData = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, consoleData.Operation.Type);
            Assert.Equal(breakType.Id, consoleData.Intents.BreakTypeId);
            Assert.False(consoleData.Intents.Logout);
        }
    }
}
