using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.Tool;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer.Args;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Xunit;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Controllers
{
    public class HistoryRecordsTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public HistoryRecordsTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }
        //TODO login -> waiting -> break -> waiting -> interviewing -> waiting -> logout
        //TODO login -> waiting -> interviewing -> break -> waiting -> break -> waiting -> interviewing -> logout

        [Fact]
        public async Task Login_Wait_Logout()
        {
            var context = new TestData()
            {
                Persons = new[]
                {
                    new Person() { Tag = "P1", Name = "User1", Password = "Pwd" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();

            console.Time.Shift("00:10:00");

            var state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.Null(breakHistory);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:10:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Break_Logout()
        {
            var context = new TestData()
            {
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            var breakType = state.Settings.BreakTypes.First();

            console.Time.Shift("00:10:00");

            //execute command to start break
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:10:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(0, breakHistory.Duration);
            Assert.Equal(0, breakHistory.SurveyId);
            Assert.Equal((int)DialType.Automatic, breakHistory.DialType);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            Assert.Equal(sessionHistory.Id, breakHistory.SessionId);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:10:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Break_Wait_Logout()
        {
            var context = new TestData()
            {
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            var breakType = state.Settings.BreakTypes.First();

            console.Time.Shift("00:10:00");

            //execute command to start break
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:10:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(10 * 60, breakHistory.Duration);
            Assert.Equal(0, breakHistory.SurveyId);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:20:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Break_Wait_UnBreak_Wait_Logout()
        {
            var context = new TestData()
            {
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();

            console.Time.Shift("00:10:00");

            //execute command to start break
            var breakType = state.Settings.BreakTypes.First();
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);

            console.Time.Shift("00:10:00");

            //execute command to stop break
            state = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Null(state.Intents.BreakTypeId);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:10:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(10 * 60, breakHistory.Duration);
            Assert.Equal(0, breakHistory.SurveyId);
            Assert.Equal((int)DialType.Automatic, breakHistory.DialType);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:30:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Break_Wait_UnBreak_Wait_Interview_Wait_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[] { new Survey { Tag = "S1" } },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType {Tag = "BT1"}
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(Api.Controllers.Dto.OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //execute command to start break
            var breakType = state.Settings.BreakTypes.First();
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);

            console.Time.Shift("00:10:00");

            //add interview
            var confirmitClient = new ConfirmitClient(context);
            confirmitClient.Surveys["S1"].Respondents.AddSample(console, new Interview { Tag = "S1.I1" });

            console.Tasks.BeforeTriggers.Add("InterviewLookup", name => { console.Time.Shift("00:10:00"); return Task.CompletedTask; });

            //execute command to stop break
            state = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Null(state.Intents.BreakTypeId);

            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(Api.Controllers.Dto.OperationType.Interviewing, state.Operation.Type);

            console.Time.Shift("00:10:00");
            console.Tasks.BeforeTriggers.Remove("InterviewLookup");

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:40:00", interviewHistory.FiredTime);
            Assert.Equal(10 * 60, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:10:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(10 * 60, breakHistory.Duration);
            Assert.Equal(0, breakHistory.SurveyId);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:50:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Interview_Wait_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");
            console.Tasks.BeforeTriggers.Add("InterviewLookup", name => { console.Time.Shift("00:10:00"); return Task.CompletedTask; });

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.Time.Shift("00:10:00");
            console.Tasks.BeforeTriggers.Remove("InterviewLookup");

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:20:00", interviewHistory.FiredTime);
            Assert.Equal(10 * 60, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:30:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }
        
        [Fact]
        public async Task Interviewing_HistoryTimesRoundingWorksCorrectly()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } },
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            
            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
            console.Time.Shift(TimeSpan.FromMilliseconds(10950));
            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift(TimeSpan.FromMilliseconds(20950));
            await services.GetDialerSimulator().SendCallDroppedByRespondentAsync("P1", "D1", "S1", "S1.I1");
            console.Time.Shift(TimeSpan.FromMilliseconds(15950));
            await console.OpenendReviewAsync();
            console.Time.Shift(TimeSpan.FromMilliseconds(10950));
            await console.CompleteInterviewAsync();
            
            await console.WaitInterviewAsync("S1.I2");
            console.Time.Shift(TimeSpan.FromMilliseconds(10050));
            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift(TimeSpan.FromMilliseconds(20050));
            await services.GetDialerSimulator().SendCallDroppedByRespondentAsync("P1", "D1", "S1", "S1.I2");
            console.Time.Shift(TimeSpan.FromMilliseconds(15050));
            await console.OpenendReviewAsync();
            console.Time.Shift(TimeSpan.FromMilliseconds(10050));
            await console.CompleteInterviewAsync();
            

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(59, history.Duration);
            Assert.Equal(11, history.PreviewTime);
            Assert.Equal(21, history.ConnectedTime);
            Assert.Equal(16, history.WrapTime);
            Assert.Equal(11, history.OpenEndReviewDuration);
            
            history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(55, history.Duration);
            Assert.Equal(10, history.PreviewTime);
            Assert.Equal(20, history.ConnectedTime);
            Assert.Equal(15, history.WrapTime);
            Assert.Equal(10, history.OpenEndReviewDuration);
        }

        [Fact]
        public async Task Login_Wait_Interview_Wait_Break_Wait_UnBreak_Wait_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[]
                {
                    new BreakType { Tag = "BT1" }
                }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");
            console.Tasks.BeforeTriggers.Add("InterviewLookup", name => { console.Time.Shift("00:10:00"); return Task.CompletedTask; });

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.Time.Shift("00:10:00");
            console.Tasks.BeforeTriggers.Remove("InterviewLookup");

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //execute command to start break
            var breakType = state.Settings.BreakTypes.First();
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);

            console.Time.Shift("00:10:00");

            //execute command to stop break
            state = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Null(state.Intents.BreakTypeId);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:20:00", interviewHistory.FiredTime);
            Assert.Equal(10 * 60, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:30:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(10 * 60, breakHistory.Duration);
            Assert.Equal(0, breakHistory.SurveyId);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:50:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Interview_Wait_Interview_Wait_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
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

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");
            console.Tasks.BeforeTriggers.Add("InterviewLookup", name => { console.Time.Shift("00:10:00"); return Task.CompletedTask; });

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.Time.Shift("00:10:00");
            console.Tasks.BeforeTriggers.Remove("InterviewLookup");

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.Time.Shift("00:10:00");

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:20:00", interviewHistory.FiredTime);
            Assert.Equal(10 * 60, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:30:00", interviewHistory.FiredTime);
            Assert.Equal(0, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:40:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Interview_Wait_Break_Wait_UnBreak_Wait_Interview_Wait_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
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

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");
            console.Tasks.BeforeTriggers.Add("InterviewLookup", name => { console.Time.Shift("00:10:00"); return Task.CompletedTask; });

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.Time.Shift("00:10:00");
            console.Tasks.BeforeTriggers.Remove("InterviewLookup");

            //execute command to start break
            var breakType = state.Settings.BreakTypes.First();
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Break, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //execute command to stop break
            state = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Null(state.Intents.BreakTypeId);

            console.Time.Shift("00:10:00");

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:20:00", interviewHistory.FiredTime);
            Assert.Equal(10 * 60, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:40:00", interviewHistory.FiredTime);
            Assert.Equal(0, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:20:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(10 * 60, breakHistory.Duration);
            Assert.Equal(context.Surveys["S1"].SurveyId, breakHistory.SurveyId);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("00:50:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_Interview_Wait_Break_Wait_Break_Wait_Interview_Wait_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");
            console.Tasks.BeforeTriggers.Add("InterviewLookup", name => { console.Time.Shift("00:10:00"); return Task.CompletedTask; });

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //execute command to start break
            var breakType = state.Settings.BreakTypes.First();
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Break, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //execute command to stop break
            state = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().GetStateAsync();
            Assert.Null(state.Intents.BreakTypeId);
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            //check break history
            var breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:20:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(10 * 60, breakHistory.Duration);
            Assert.Equal(context.Surveys["S1"].SurveyId, breakHistory.SurveyId);

            console.Time.Shift("00:10:00");

            //execute command to start break
            state = await console.UpdateBreakIntentAsync(breakType.Id).WaitAsync().GetStateAsync();
            Assert.NotNull(state.Intents.BreakTypeId);
            Assert.Equal(breakType.Id, state.Intents.BreakTypeId);
            Assert.Equal(OperationType.Break, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //add interview
            var confirmitClient = new ConfirmitClient(context);
            confirmitClient.Surveys["S1"].Respondents.AddSample(console, new Interview { Tag = "S1.I2" });

            //execute command to stop break
            state = await console.UpdateBreakIntentAsync((int?)null).WaitAsync().WaitInterviewAsync("S1.I2").GetStateAsync();
            Assert.Null(state.Intents.BreakTypeId);
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            console.Tasks.BeforeTriggers.Remove("InterviewLookup");

            console.Time.Shift("00:10:00");

            await console.CompleteInterviewAsync().WaitAsync();
            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.NoCalls, state.Operation.Type);

            console.Time.Shift("00:10:00");

            //send pending logout during break operation
            state = await console.SetPendingLogoutAsync().WaitAsync().GetStateAsync();
            Assert.Null(state);

            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 10:20:00", interviewHistory.FiredTime);
            Assert.Equal(10 * 60, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(13, interviewHistory.ITS.Value);
            AssertEx.Equal("2020-02-02 11:20:00", interviewHistory.FiredTime);
            Assert.Equal(10 * 60, interviewHistory.WaitingTime);
            Assert.Equal(10 * 60, interviewHistory.Duration);

            //check break history
            breakHistory = await console.TimeBreaksHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(breakHistory);
            Assert.Equal(breakType.Id, breakHistory.BreakTypeId);
            AssertEx.Equal("2020-02-02 10:50:00", breakHistory.StartTime);
            Assert.True(breakHistory.Duration.HasValue);
            Assert.Equal(10 * 60, breakHistory.Duration);
            Assert.Equal(0, breakHistory.SurveyId);

            //check session history
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.NotNull(sessionHistory);
            AssertEx.More(0, sessionHistory.Id);
            Assert.Equal(context.Company.Id, sessionHistory.CompanyId);
            Assert.Equal(context.Persons["P1"].Data.Name, sessionHistory.InterviewerName);
            Assert.Equal(context.Persons["P1"].Id, sessionHistory.InterviewerId);
            AssertEx.Equal("2020-02-02 10:00:00", sessionHistory.LoginTime);
            AssertEx.Diff("01:30:00", sessionHistory.LogoutTime, sessionHistory.LoginTime);
        }

        [Fact]
        public async Task Login_Wait_StartInterview_Dial_Hangup_FinishInterview()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] {new Interview {Tag = "S1.I1"}}
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-12-08 10:00:00");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            console.Time.Shift("00:10:00");
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:20:00");
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:10:00");
            await console.CompleteInterviewAsync().WaitAsync();

            console.InterviewHistoryQueries.Histories.Count.Should().Be(1);
            console.InterviewHistoryQueries.Histories[0].DialHistories.Length.Should().Be(1);
            console.InterviewHistoryQueries.Histories[0].DialHistories[0].StartTime.Should().Be(DateTime.Parse("2020-12-08 10:10:00"));
            console.InterviewHistoryQueries.Histories[0].DialHistories[0].FinishTime.Should().Be(DateTime.Parse("2020-12-08 10:30:00"));
        }

        [Fact]
        public async Task Login_WaitBeforeCommitInterviewStart_CompleteInterview_WaitBeforeCommitInterviewStart_CompleteInterview_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();
            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);
            // First delay is 10 sec
            console.Time.Shift("00:00:10");

            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();

            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            // Second delay is 20 sec
            console.Time.Shift("00:00:20");

            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();


            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(10000, interviewHistory.DisplayTime);

            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(20000, interviewHistory.DisplayTime);
        }
        
        [Fact]
        public async Task AutomaticSurvey_CallConnected_InterviewStarted_CompleteInterview_CorrectDisplayTimeExpected()
        {
            var context = new TestData()
            { 
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        DialingMode = DialingMode.Automatic,
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
            }.Create();
            var services = context.InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());
            var survey = services.GetContext().Surveys["S1"];

            var console = services.GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");
            await console.LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync();
            
            console.Time.Shift("00:00:25");
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1");
            console.Time.Shift("00:00:10");
            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();
            
            console.Time.Shift("00:00:25");
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I2");
            console.Time.Shift("00:00:20");
            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();

            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(10000, interviewHistory.DisplayTime);

            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(20000, interviewHistory.DisplayTime);
        }

        [Fact]
        public async Task PredictiveSurvey_Login_WaitBeforeCommitInterviewStart_CompleteInterview_WaitBeforeCommitInterviewStart_CompleteInterview_CheckDisplayTime()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        },
                        DialingMode = DialingMode.Predictive,
                        Assigns = "P1",
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);

            var simulator = services.GetDialerSimulator().Configure(x => x.CompletePreview.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Waiting);
                    x.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
                });

            console.Time.SetUtcNow("2020-02-02 10:00:00");
            // Delay for dialer response, should not affect DisplayTime
            console.Time.Shift("00:00:05");
            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I1").CheckOperationAsync<InterviewingOperationData>(operation =>
            {
                operation.TelephoneConnection.Should().Be(DialConnectionState.Connected);
            });

            // First delay is 10 sec
            console.Time.Shift("00:00:10");

            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();

            await console.CheckOperationAsync<SimpleOperationData>(x =>
            {
                x.Type.Should().Be(OperationType.Waiting);
                x.InternalType.Should().Be(InternalOperationType.PredictiveLookupInterview);
            });

            // Delay for dialer response, should not affect DisplayTime
            console.Time.Shift("00:00:05");
            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I2", CallOutcome.Connected);

            await console.WaitInterviewAsync("S1.I2").CheckOperationAsync<InterviewingOperationData>();

            // Second delay is 20 sec
            console.Time.Shift("00:00:20");

            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();


            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(10000, interviewHistory.DisplayTime);

            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(20000, interviewHistory.DisplayTime);
        }

        [Fact]
        public async Task LoginSurveySelection_WaitSelectingInterview_WaitBeforeCommitInterviewStart_CompleteInterview_WaitBeforeCommitInterviewStart_CompleteInterview_Logout()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[]
                        {
                            new Interview {Tag = "S1.I1"},
                            new Interview {Tag = "S1.I2"}
                        }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", TaskChoice = TaskChoiceMode.SurveyAssignment } },
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();

            var state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.SelectingSurvey, state.Operation.Type);

            // First delay is 30 sec during survey selection
            console.Time.Shift("00:00:30");

            var projectId = context.Surveys["S1"].ProjectId;
            await console.SelectSurveyAsync(projectId).WaitAsync();

            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            // Second delay is 10 sec during first interview delivery
            console.Time.Shift("00:00:10");

            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();

            state = await console.GetStateAsync();
            Assert.NotNull(state.Operation);
            Assert.Equal(OperationType.Interviewing, state.Operation.Type);

            // Third delay is 20 sec during second interview delivery
            console.Time.Shift("00:00:20");

            await console.CommitInterviewStartAsync().WaitAsync();
            await console.CompleteInterviewAsync().WaitAsync();


            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                projectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(30, interviewHistory.WaitingTime);
            Assert.Equal(10000, interviewHistory.DisplayTime);

            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                projectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(0, interviewHistory.WaitingTime);
            Assert.Equal(20000, interviewHistory.DisplayTime);
        }

        [Fact]
        public async Task IncludeOpenEndReviewDurationSettingIsOn_ReviewingInterview_DurationIsIncluded()
        {
            var context = new TestData {
                Surveys = new[] {
                    new Survey() {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {
                            new Interview { Tag = "S1.I1" },
                            new Interview { Tag = "S1.I2" }
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } },
                SystemSettings = new Dictionary<string, object>() { { "Console.IncludeOpenEndReviewTimeInInterviewDuration", true } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();
            console.Time.Shift("00:00:20");
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            AssertEx.Equal("2020-02-02 10:00:35", history.FiredTime);
            Assert.Equal(35, history.Duration);
            Assert.Equal(15, history.OpenEndReviewDuration);
        }

        [Fact]
        public async Task IncludeOpenEndReviewDurationSettingIsOFF_ReviewingInterview_DurationIsNotIncluded()
        {
            var context = new TestData {
                Surveys = new[] {
                    new Survey() {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] {
                            new Interview { Tag = "S1.I1" },
                            new Interview { Tag = "S1.I2" }
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Password = "CorrectPassword" } },
                SystemSettings = new Dictionary<string, object>() { { "Console.IncludeOpenEndReviewTimeInInterviewDuration", false } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.LoginAsync().WaitAsync();
            console.Time.Shift("00:00:20");
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            AssertEx.Equal("2020-02-02 10:00:20", history.FiredTime);
            Assert.Equal(20, history.Duration);
            Assert.Equal(15, history.OpenEndReviewDuration);
        }
        
        [Fact]
        public async Task StartInterview_Preview_Dial_Hangup_OpenEndReview_CorrectHistoryExpected()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-12-08 10:00:00");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            console.Time.Shift("00:00:13"); //preview time
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:20"); //connected time
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:00:7"); //wrap time
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(55, history.Duration);
            Assert.Equal(13, history.PreviewTime);
            Assert.Equal(20, history.ConnectedTime);
            Assert.Equal(7, history.WrapTime);
            Assert.Equal(15, history.OpenEndReviewDuration);

            await console.WaitInterviewAsync("S1.I2");
            console.Time.Shift("00:00:14"); //preview time
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:21"); //connected time
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:00:8"); //wrap time
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:16");
            await console.CompleteInterviewAsync();

            history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(59, history.Duration);
            Assert.Equal(14, history.PreviewTime);
            Assert.Equal(21, history.ConnectedTime);
            Assert.Equal(8, history.WrapTime);
            Assert.Equal(16, history.OpenEndReviewDuration);
        }
        
         [Fact]
        public async Task StartInterview_Preview_Dial_Hangup_OpenEndReview_CorrectPreviewTimeExpected()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] { 
                            new Interview { Tag = "S1.I1", DialType = DialType.Manual, DialingMode = DialingMode.Predictive},
                            new Interview { Tag = "S1.I2", DialType = DialType.Manual, DialingMode = DialingMode.SpecialDial},
                            new Interview { Tag = "S1.I3", DialType = DialType.Manual, DialingMode = DialingMode.Automatic},
                            new Interview { Tag = "S1.I4", DialType = DialType.Manual, DialingMode = DialingMode.Preview},
                            new Interview { Tag = "S1.I5", DialType = DialType.Manual, DialingMode = DialingMode.Undefined}

                        },
                        DialingMode = DialingMode.Automatic
                    },
                  
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", DialType = DialType.Manual } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } },
                Dialers = new[] { new Dialer { Tag = "D1", DialType = DialType.Manual} }
            }.Create();

            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-12-08 10:00:00");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync().WaitInterviewAsync("S1.I1");
            console.Time.Shift("00:00:13"); //preview time
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:20"); //connected time
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:00:7"); //wrap time
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(55, history.Duration);
            Assert.Equal(13, history.PreviewTime);
            Assert.Equal(20, history.ConnectedTime);
            Assert.Equal(7, history.WrapTime);
            Assert.Equal(15, history.OpenEndReviewDuration);
            Assert.Equal((int)DialType.Manual, history.DialType);

            
            await console.WaitInterviewAsync("S1.I2");
            console.Time.Shift("00:00:14"); //preview time
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:21"); //connected time
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:00:8"); //wrap time
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:16");
            await console.CompleteInterviewAsync();

            history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(59, history.Duration);
            Assert.Equal(0, history.PreviewTime);
            Assert.Equal(21, history.ConnectedTime);
            Assert.Equal(8, history.WrapTime);
            Assert.Equal(16, history.OpenEndReviewDuration);
            Assert.Equal((int)DialType.Manual, history.DialType);
            
            
            await console.WaitInterviewAsync("S1.I3");
            console.Time.Shift("00:00:14"); //preview time
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:21"); //connected time
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:00:8"); //wrap time
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:16");
            await console.CompleteInterviewAsync();

            history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I3"].Id);
            
            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(59, history.Duration);
            Assert.Equal(14, history.PreviewTime);
            Assert.Equal(21, history.ConnectedTime);
            Assert.Equal(8, history.WrapTime);
            Assert.Equal(16, history.OpenEndReviewDuration);
            Assert.Equal((int)DialType.Manual, history.DialType);
            
            
            await console.WaitInterviewAsync("S1.I4");
            console.Time.Shift("00:00:14"); //preview time
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:21"); //connected time
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:00:8"); //wrap time
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:16");
            await console.CompleteInterviewAsync();
            
            history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I4"].Id);
            
            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(59, history.Duration);
            Assert.Equal(14, history.PreviewTime);
            Assert.Equal(21, history.ConnectedTime);
            Assert.Equal(8, history.WrapTime);
            Assert.Equal(16, history.OpenEndReviewDuration);
            Assert.Equal((int)DialType.Manual, history.DialType);
                        
             
            await console.WaitInterviewAsync("S1.I5");
            console.Time.Shift("00:00:14"); //preview time
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:21"); //connected time
            await console.HangupAsync().WaitAsync();
            console.Time.Shift("00:00:8"); //wrap time
            await console.OpenendReviewAsync();
            console.Time.Shift("00:00:16");
            await console.CompleteInterviewAsync();
            
            history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I5"].Id);
            
            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(59, history.Duration);
            Assert.Equal(14, history.PreviewTime);
            Assert.Equal(21, history.ConnectedTime);
            Assert.Equal(8, history.WrapTime);
            Assert.Equal(16, history.OpenEndReviewDuration);
            Assert.Equal((int)DialType.Manual, history.DialType);
        }
        
        [Fact]
        public async Task StartInterview_Dial_Redial_Hangup_CorrectHistoryExpected()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();
            var console = context.InitializeServices(_outputHelper).GetConsole("P1");
            console.Time.SetUtcNow("2020-12-08 10:00:00");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:20");
            await console.HangupAsync().WaitAsync();
            await console.RedialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(35, history.Duration);
            Assert.Equal(0, history.PreviewTime);
            Assert.Equal(35, history.ConnectedTime);
            Assert.Equal(0, history.WrapTime);
            
            
            await console.WaitInterviewAsync("S1.I2");
            await console.DialAsync("10-10-10").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:20");
            await console.HangupAsync().WaitAsync();
        }
        
        [Fact]
        public async Task StartInterview_Dial_RedialFailed_CorrectHistoryExpected()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] { new Interview { Tag = "S1.I1" }, new Interview { Tag = "S1.I2" } }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd" } },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            services.GetDialerSimulator().Configure(x =>
                x.Redial.Init((s, a) => Task.FromResult((int)DialerErrorCode.Exception)));
            
            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:20");
            await console.HangupAsync().WaitAsync();
            await console.RedialAsync("555-55-55").WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Disconnected);
                    var subOpr = x.Operation.As<RedialFailedOperationData>();
                    subOpr.Type.Should().Be(OperationType.Redialing);
                    subOpr.Status.Should().Be(OperationStatus.Failed);
                    subOpr.ErrorCode.Should().Be((int)DialerErrorCode.Exception);
                    subOpr.ErrorName.Should().Be("Exception");
                });
            
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(35, history.Duration);
            Assert.Equal(0, history.PreviewTime);
            Assert.Equal(20, history.ConnectedTime);
            Assert.Equal(15, history.WrapTime);
        }
        
        [Fact]
        public async Task StartInterview_Dial_CallDroppedByRespondent_CorrectHistoryExpected()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[] { new Interview { Tag = "S1.I1"}, new Interview { Tag = "S1.I2" } }
                    }
                },
                Company = new Company { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd"} },
                BreakTypes = new[] { new BreakType { Tag = "BT1" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");

            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:20");
            await services.GetDialerSimulator().SendCallDroppedByRespondentAsync("P1", "D1", "S1", "S1.I1");
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(35, history.Duration);
            Assert.Equal(0, history.PreviewTime);
            Assert.Equal(20, history.ConnectedTime);
            Assert.Equal(15, history.WrapTime);
            Assert.Equal((int)DialType.Automatic, history.DialType);
        }
        
        [Fact]
        public async Task StartInterview_DialFailedMultipleTimes_CorrectHistoryExpected()
        {
            var context = new TestData()
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1", DialType = DialType.Automatic} }
            }.Create();
            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");

            await console.LoginAsync().WaitAsync().EnableTelephonyAsync("123extNum").WaitInterviewAsync("S1.I1");

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.SendNumberToAgent.Init();
                x.Redial.Init();
            });
            
            console.Time.Shift("00:00:10");
            await console.DialAsync("555-55-55").WaitAsync();
            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.NoReply);
            await console.ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:10");
            await console.RedialAsync("555-55-55").WaitAsync();
            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.NoReply);
            await console.ConfirmSubOperationAsync().WaitAsync();
            console.Time.Shift("00:00:10");
            await console.RedialAsync("555-55-55").WaitAsync();
            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.NoReply);
            console.Time.Shift("00:00:15");
            await console.CompleteInterviewAsync();

            var history = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id, context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);

            Assert.Equal((int)Its.Completed, history.ITS ?? -1);
            Assert.Equal(45, history.Duration);
            Assert.Equal(30, history.PreviewTime);
            Assert.Equal(0, history.ConnectedTime);
            Assert.Equal(15, history.WrapTime);
            Assert.Equal((int)DialType.Automatic, history.DialType);
        }
        
        [Fact]
        public async Task StartInterview_Dial_Hangup_CorrectHistoryExpected()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1",
                        Interviews = new[]
                        {
                            new Interview { Tag = "S1.I1" },
                            new Interview { Tag = "S1.I2" }
                        },
                        DialingMode = DialingMode.Predictive,
                        Assigns = "P1",
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "User1", Password = "Pwd", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create();
            
            var services = context.InitializeServices(_outputHelper);

            var simulator = services.GetDialerSimulator().Configure(x => x.CompletePreview.Init());

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync();
            console.Time.SetUtcNow("2020-02-02 10:00:00");
            
            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Connected);
            console.Time.Shift("00:00:5");
            await console.WaitInterviewAsync("S1.I1");
            console.Time.Shift("00:00:10");
            await console.CompleteInterviewAsync();
            
            await simulator.SendOutcomeAsync("P1", "D1", "S1", "S1.I2", CallOutcome.Connected);
            console.Time.Shift("00:00:5");
            await console.WaitInterviewAsync("S1.I2");
            console.Time.Shift("00:00:20");
            await console.CompleteInterviewAsync();

            //check 1 interview history
            var interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I1"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(15, interviewHistory.Duration);
            Assert.Equal(0, interviewHistory.PreviewTime);
            Assert.Equal(15, interviewHistory.ConnectedTime);
            Assert.Equal(0, interviewHistory.WrapTime);
            
            //check 2 interview history
            interviewHistory = await console.InterviewHistoryQueries.GetLastAsync(context.Company.Id,
                context.Surveys["S1"].ProjectId, context.Interviews["S1.I2"].Id);
            Assert.NotNull(interviewHistory.ITS);
            Assert.Equal(25, interviewHistory.Duration);
            Assert.Equal(0, interviewHistory.PreviewTime);
            Assert.Equal(25, interviewHistory.ConnectedTime);
            Assert.Equal(0, interviewHistory.WrapTime);
            Assert.Equal((int)DialType.Automatic, interviewHistory.DialType);
            
            var sessionHistory = await console.PersonSessionHistoryQueries
                .GetLastAsync(context.Company.Id, context.Persons["P1"].Id);
            Assert.Equal(sessionHistory.Id, interviewHistory.SessionId);
        }
    }
}
