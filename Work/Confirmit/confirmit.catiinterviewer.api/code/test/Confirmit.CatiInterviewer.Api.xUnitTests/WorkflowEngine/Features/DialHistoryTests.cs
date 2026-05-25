using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using InternalOperationType = Confirmit.CatiInterviewer.WorkflowEngine.Common.OperationType;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class DialHistoryTests
    {
        public DialHistoryTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task AutomaticDial_FirstInterviewIsConnectedAndCompleted_DialHistoryIsCorrect()
        {
            var services = new TestData {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] { new Interview { Tag = "S1.I1", TelephoneNumber = "111-222-333" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.SendNumberToAgent.Init());
            var timeService = services.GetFrozenTimeService("2020-07-28 10:00:00");

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.Dialing, x.InternalType);
                });

            timeService.Shift("00:01:00");
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1", "testDialerCallerId", 
                12, new Dictionary<string, string>() {
                    { "custom1", "123" },
                    { "custom2", "456" }
                });

            await console.WaitInterviewAsync("S1.I1");
            timeService.Shift("00:10:00");
            await console.CompleteInterviewAsync().WaitAsync();

            var histories = console.InterviewHistoryQueries.Histories;
            var dials = services.GetService<MemoryActiveDialQueries>().Histories;

            Assert.Single(dials);
            Assert.Single(histories);

            Assert.Equal("111-222-333", dials[0].Dial.RespondentTelephoneNumber);
            Assert.Equal(DateTime.Parse("2020-07-28 10:00:00"), dials[0].Dial.StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), dials[0].Dial.AnswerTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:11:00"), dials[0].FinishTime);
            Assert.Equal(console.Context.Dialers["D1"].Id, dials[0].Dial.DialerId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[0].Dial.InitialSurveyId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[0].Dial.SurveyId);
            Assert.Equal(console.Context.Interviews["S1.I1"].Id, dials[0].Dial.InterviewId);
            Assert.Equal(CallCompleteStatus.CompleteByScript, dials[0].Status);

            Assert.Single(histories[0].DialHistories);
            Assert.Equal(dials[0].Dial.Id, histories[0].DialHistories[0].DialId);
            Assert.Equal(DateTime.Parse("2020-07-28 10:00:00"), histories[0].DialHistories[0].StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:11:00"), histories[0].DialHistories[0].FinishTime);
            Assert.Equal("testDialerCallerId", histories[0].DialHistories[0].DialerCallerId);
            Assert.Equal(12, histories[0].DialHistories[0].RingTime);
            Assert.Equal(CallOutcome.Connected, histories[0].DialHistories[0].DialerCallOutcome);
            Assert.Equal("111-222-333", histories[0].DialHistories[0].TelephoneNumber);
            Assert.Equal("123", histories[0].DialHistories[0].CallOutcomeMetadata["custom1"]);
            Assert.Equal("456", histories[0].DialHistories[0].CallOutcomeMetadata["custom2"]);
        }
        
        [Fact]
        public async Task PredictiveDial_InterviewIsConnectedAndCompleted_DialHistoryIsCorrect()
        {
            var services = new TestData {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", DialingMode = DialingMode.Predictive, Assigns = "P1",
                        Interviews = new[] { new Interview { Tag = "S1.I1", TelephoneNumber = "111-222-333" } }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", AutomaticSurvey = "S1", TaskChoice = TaskChoiceMode.SurveyAssignment } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x => x.CompletePreview.Init());
            var timeService = services.GetFrozenTimeService("2020-07-28 10:00:00");

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.PredictiveLookupInterview, x.InternalType);
                });

            timeService.Shift("00:01:00");
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I1", "testDialerCallerId", 
                12, new Dictionary<string, string>() {
                    { "custom1", "123" },
                    { "custom2", "456" }
                });

            await console.WaitInterviewAsync("S1.I1");
            timeService.Shift("00:10:00");
            await console.CompleteInterviewAsync().WaitAsync();

            var histories = console.InterviewHistoryQueries.Histories;
            var dials = services.GetService<MemoryActiveDialQueries>().Histories;

            Assert.Single(dials);
            Assert.Single(histories);

            Assert.Equal("111-222-333", dials[0].Dial.RespondentTelephoneNumber);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), dials[0].Dial.StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), dials[0].Dial.AnswerTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:11:00"), dials[0].FinishTime);
            Assert.Equal(console.Context.Dialers["D1"].Id, dials[0].Dial.DialerId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[0].Dial.InitialSurveyId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[0].Dial.SurveyId);
            Assert.Equal(console.Context.Interviews["S1.I1"].Id, dials[0].Dial.InterviewId);
            Assert.Equal(CallCompleteStatus.CompleteByScript, dials[0].Status);

            Assert.Single(histories[0].DialHistories);
            Assert.Equal(dials[0].Dial.Id, histories[0].DialHistories[0].DialId);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), histories[0].DialHistories[0].StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:11:00"), histories[0].DialHistories[0].FinishTime);
            Assert.Equal("testDialerCallerId", histories[0].DialHistories[0].DialerCallerId);
            Assert.Equal(12, histories[0].DialHistories[0].RingTime);
            Assert.Equal(CallOutcome.Connected, histories[0].DialHistories[0].DialerCallOutcome);
            Assert.Equal("111-222-333", histories[0].DialHistories[0].TelephoneNumber);
            Assert.Equal("123", histories[0].DialHistories[0].CallOutcomeMetadata["custom1"]);
            Assert.Equal("456", histories[0].DialHistories[0].CallOutcomeMetadata["custom2"]);
        }

        [Fact]
        public async Task AutomaticDial_FirstInterviewIsNotConnectedAndSecondConnectedWithTwoRedilsAndCompleted_DialHistoryIsCorrect()
        {
            var services = new TestData {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] {
                    new Survey {
                        Tag = "S1", DialingMode = DialingMode.Automatic, Assigns = "P1",
                        Interviews = new[] {
                            new Interview { Tag = "S1.I1", TelephoneNumber = "111-222-333" },
                            new Interview { Tag = "S1.I2", TelephoneNumber = "444-555-666" }
                        }
                    }
                },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create().InitializeServices(_outputHelper);

            var dialer = services.GetDialerSimulator().Configure(x =>
            {
                x.SendNumberToAgent.Init();
                x.Redial.Init();
            });
            var timeService = services.GetFrozenTimeService("2020-07-28 10:00:00");

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("123ex").WaitAsync()
                .CheckOperationAsync<SimpleOperationData>(x =>
                {
                    Assert.Equal(OperationType.Waiting, x.Type);
                    Assert.Equal(InternalOperationType.Dialing, x.InternalType);
                });

            timeService.Shift("00:01:00");
            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I1", CallOutcome.Busy, "callerId1", 5, new Dictionary<string, string>() {
                { "busy_reason", "line_busy" }
            });
            timeService.Shift("00:01:00");
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I2", "callerId2", 10, new Dictionary<string, string>() {
                { "connect_quality", "good" }
            });

            await console.WaitInterviewAsync("S1.I2");
            timeService.Shift("00:10:00");
            await console.HangupAsync().WaitAsync();
            timeService.Shift("00:01:00");
            await console.RedialAsync("").WaitAsync();
            timeService.Shift("00:00:30");
            await dialer.SendOutcomeAsync("P1", "D1", "S1", "S1.I2", CallOutcome.NoReply, "callerId3", 15, new Dictionary<string, string>() {
                { "no_reply_reason", "no_answer" }
            });
            await console.WaitAsync();
            timeService.Shift("00:00:30");
            await console.ConfirmSubOperationAsync().WaitAsync().RedialAsync("888-999-000").WaitAsync();
            timeService.Shift("00:01:00");
            await dialer.SendOutcomeConnectedAsync("P1", "D1", "S1", "S1.I2", "callerId4", 20, new Dictionary<string, string>() {
                { "connect_quality", "excellent" }
            });
            timeService.Shift("00:10:00");
            await console.ConfirmSubOperationAsync().WaitAsync().CompleteInterviewAsync().WaitAsync();

            var histories = console.InterviewHistoryQueries.Histories;
            var dials = services.GetService<MemoryActiveDialQueries>().Histories;

            Assert.Equal(4, dials.Count);
            Assert.Equal(2, histories.Count);

            Assert.Equal("111-222-333", dials[0].Dial.RespondentTelephoneNumber);
            Assert.Equal(DateTime.Parse("2020-07-28 10:00:00"), dials[0].Dial.StartTime);
            Assert.Null(dials[0].Dial.AnswerTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), dials[0].FinishTime);
            Assert.Equal(console.Context.Dialers["D1"].Id, dials[0].Dial.DialerId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[0].Dial.InitialSurveyId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[0].Dial.SurveyId);
            Assert.Equal(console.Context.Interviews["S1.I1"].Id, dials[0].Dial.InterviewId);
            Assert.Equal(CallCompleteStatus.NotConnected, dials[0].Status);

            Assert.Equal("444-555-666", dials[1].Dial.RespondentTelephoneNumber);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), dials[1].Dial.StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:02:00"), dials[1].Dial.AnswerTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:12:00"), dials[1].FinishTime);
            Assert.Equal(console.Context.Dialers["D1"].Id, dials[1].Dial.DialerId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[1].Dial.InitialSurveyId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[1].Dial.SurveyId);
            Assert.Equal(console.Context.Interviews["S1.I2"].Id, dials[1].Dial.InterviewId);
            Assert.Equal(CallCompleteStatus.CompleteByConsole, dials[1].Status);

            Assert.Equal("444-555-666", dials[2].Dial.RespondentTelephoneNumber);
            Assert.Equal(DateTime.Parse("2020-07-28 10:13:00"), dials[2].Dial.StartTime);
            Assert.Null(dials[2].Dial.AnswerTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:13:30"), dials[2].FinishTime);
            Assert.Equal(console.Context.Dialers["D1"].Id, dials[2].Dial.DialerId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[2].Dial.InitialSurveyId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[2].Dial.SurveyId);
            Assert.Equal(console.Context.Interviews["S1.I2"].Id, dials[2].Dial.InterviewId);
            Assert.Equal(CallCompleteStatus.NotConnected, dials[2].Status);

            Assert.Equal("888-999-000", dials[3].Dial.RespondentTelephoneNumber);
            Assert.Equal(DateTime.Parse("2020-07-28 10:14:00"), dials[3].Dial.StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:15:00"), dials[3].Dial.AnswerTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:25:00"), dials[3].FinishTime);
            Assert.Equal(console.Context.Dialers["D1"].Id, dials[3].Dial.DialerId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[3].Dial.InitialSurveyId);
            Assert.Equal(console.Context.Surveys["S1"].SurveyId, dials[3].Dial.SurveyId);
            Assert.Equal(console.Context.Interviews["S1.I2"].Id, dials[3].Dial.InterviewId);
            Assert.Equal(CallCompleteStatus.CompleteByScript, dials[3].Status);

            // Add assertions for DialHistories
            // First interview history (S1.I1)
            Assert.Single(histories[0].DialHistories);
            Assert.Equal(dials[0].Dial.Id, histories[0].DialHistories[0].DialId);
            Assert.Equal(DateTime.Parse("2020-07-28 10:00:00"), histories[0].DialHistories[0].StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), histories[0].DialHistories[0].FinishTime);
            Assert.Equal("callerId1", histories[0].DialHistories[0].DialerCallerId);
            Assert.Equal(5, histories[0].DialHistories[0].RingTime);
            Assert.Equal(CallOutcome.Busy, histories[0].DialHistories[0].DialerCallOutcome);
            Assert.Equal("111-222-333", histories[0].DialHistories[0].TelephoneNumber);
            Assert.Equal("line_busy", histories[0].DialHistories[0].CallOutcomeMetadata["busy_reason"]);
            
            // Second interview history (S1.I2)
            Assert.Equal(3, histories[1].DialHistories.Length);

            // First dial of S1.I2
            Assert.Equal(dials[1].Dial.Id, histories[1].DialHistories[0].DialId);
            Assert.Equal(DateTime.Parse("2020-07-28 10:01:00"), histories[1].DialHistories[0].StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:12:00"), histories[1].DialHistories[0].FinishTime);
            Assert.Equal("callerId2", histories[1].DialHistories[0].DialerCallerId);
            Assert.Equal(10, histories[1].DialHistories[0].RingTime);
            Assert.Equal("good", histories[1].DialHistories[0].CallOutcomeMetadata["connect_quality"]);
            Assert.Equal(CallOutcome.Connected, histories[1].DialHistories[0].DialerCallOutcome);
            Assert.Equal("444-555-666", histories[1].DialHistories[0].TelephoneNumber);

            // Second dial of S1.I2
            Assert.Equal(dials[2].Dial.Id, histories[1].DialHistories[1].DialId);
            Assert.Equal(DateTime.Parse("2020-07-28 10:13:00"), histories[1].DialHistories[1].StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:13:30"), histories[1].DialHistories[1].FinishTime);
            Assert.Equal("callerId3", histories[1].DialHistories[1].DialerCallerId);
            Assert.Equal(15, histories[1].DialHistories[1].RingTime);
            Assert.Equal("no_answer", histories[1].DialHistories[1].CallOutcomeMetadata["no_reply_reason"]);
            Assert.Equal(CallOutcome.NoReply, histories[1].DialHistories[1].DialerCallOutcome);
            Assert.Equal("444-555-666", histories[1].DialHistories[1].TelephoneNumber);

            // Third dial of S1.I2
            Assert.Equal(dials[3].Dial.Id, histories[1].DialHistories[2].DialId);
            Assert.Equal(DateTime.Parse("2020-07-28 10:14:00"), histories[1].DialHistories[2].StartTime);
            Assert.Equal(DateTime.Parse("2020-07-28 10:25:00"), histories[1].DialHistories[2].FinishTime);
            Assert.Equal("callerId4", histories[1].DialHistories[2].DialerCallerId);
            Assert.Equal(20, histories[1].DialHistories[2].RingTime);
            Assert.Equal("excellent", histories[1].DialHistories[2].CallOutcomeMetadata["connect_quality"]);
            Assert.Equal(CallOutcome.Connected, histories[1].DialHistories[2].DialerCallOutcome);
            Assert.Equal("888-999-000", histories[1].DialHistories[2].TelephoneNumber);
        }
    }
}
