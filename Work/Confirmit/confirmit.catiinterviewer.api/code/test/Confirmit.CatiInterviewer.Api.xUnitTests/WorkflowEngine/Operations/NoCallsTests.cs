using System;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.NetCore.Cati.Framework.Common;
using FluentAssertions;
using Xunit;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class NoCallsTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public NoCallsTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task SetPendingLogout_NoCalls_InterviewerIsLoggedOut()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey() { Tag = "S1", Assigns = "P1"}
                },
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.UtcNow = DateTime.Today;

            await console.LoginAsync().WaitAsync();

            var state = await console.GetStateAsync();
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift(TimeSpan.FromMinutes(20));
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            var person = context.Persons["P1"];
            var history = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, person.Id);
            Assert.NotNull(history);
            Assert.True(history.Id > 0);
            Assert.Equal(context.Company.Id, history.CompanyId);
            Assert.Equal(person.Id, history.InterviewerId);
            Assert.Equal(DateTime.Today, history.LoginTime);
            Assert.True(history.LogoutTime.HasValue);
            Assert.Equal(DateTime.Today + TimeSpan.FromMinutes(20), history.LogoutTime);
        }

        [Fact]
        public async Task ScheduleCalls_NoCalls_InterviewIsNotDeliveredAndLookupInterviewProcessIsExecuted()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey() { Tag = "S1", Assigns = "P1"}
                },
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create();

            var lookupInterviewCallsCount = 0;

            var console = await context.InitializeServices(_outputHelper).GetConsole("P1").LoginAsync().WaitAsync();

            Assert.Equal(OperationType.NoCalls, (await console.GetStateAsync()).Operation.Type);
            console.Tasks.BeforeTriggers["InterviewLookup"] = (name) => { lookupInterviewCallsCount++; return Task.CompletedTask; };

            await console.ScheduleCallsAsync().WaitAsync();

            var state = await console.GetStateAsync();
            Assert.Equal(OperationType.NoCalls, (await console.GetStateAsync()).Operation.Type);
            Assert.Equal(1, lookupInterviewCallsCount);
        }

        [Fact]
        public async Task ScheduleCalls_InterviewExist_InterviewIsDelivered()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey() { Tag = "S1", Assigns = "P1"}
                },
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create();

            var console = await context.InitializeServices(_outputHelper).GetConsole("P1").LoginAsync().WaitAsync();

            Assert.Equal(OperationType.NoCalls, (await console.GetStateAsync()).Operation.Type);

            console.InterviewQueries.AddInterview("S1", new Interview() { Tag = "S1.I1" });

            await console.ScheduleCallsAsync().WaitAsync();

            var state = await console.GetStateAsync();
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            var interviewing = state.Operation as InterviewingOperationData;
            Assert.NotNull(interviewing);
            Assert.Equal(context.Interviews["S1.I1"].Id, interviewing.InterviewId);
            Assert.Equal(context.Interviews["S1.I1"].Survey.ProjectId, interviewing.ProjectId);
        }
        [Fact]
        public async Task AutomaticSurveyClosedDuringInterview_FinishInterview_NoCallsWithReason()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1",
                        Assigns = "P1",

                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1", ITS = (int) Its.FreshSample},
                            new Interview {Tag = "S1.I2", ITS = (int) Its.FreshSample}
                        },
                    }
                },
                Persons = new[] { new Person() { Tag = "P1", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");

            var state = await console.LoginAsync().WaitAsync().GetStateAsync();
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.InterviewQueries.RemoveCallForInterview("S1.I2");
            context.Surveys["S1"].Data.Open = false;

            await console.CompleteInterviewAsync().WaitAsync().CheckOperationAsync<NoCallsOperationData>(operation =>
            {
                operation.ReasonCode.Should().Be(CatiInterviewer.WorkflowEngine.Common.MessageCode.SurveyIsClosed);
            });
        }
    }
}
