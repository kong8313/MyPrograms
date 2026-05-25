using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class RecordingTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public RecordingTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private const string StartDeferedMonitoringCommandName = "StartRecording";

        [Fact]
        public async Task GetState_NotInterviewing_StartRecordingCommandAreNotPresented()
        {
            await new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create()
            .InitializeServices(_outputHelper)
            .GetConsole("P1")
            .LoginAsync()
            .WaitAsync()
            .CheckAsync(state =>
               Assert.DoesNotContain(state.Commands, x => x.Name == StartDeferedMonitoringCommandName)
            );
        }

        [Fact]
        public async Task GetState_InterviewingWithoutAutoRecording_StartRecordingCommandArePresented()
        {
            await new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews =  new[]
                        {
                            new Interview(){Tag = "S1.I1"}
                        }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create()
            .InitializeServices(_outputHelper)
            .GetConsole("P1")
            .LoginAsync()
            .WaitAsync()
            .CheckAsync(state =>
                Assert.NotNull(state.Commands.SingleOrDefault(x => x.Name == StartDeferedMonitoringCommandName))
            );
        }

        [Fact]
        public async Task GetState_InterviewingWithoutAutoRecording_RecordingAreNotStarted()
        {
            await new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews =  new[]
                        {
                            new Interview(){Tag = "S1.I1"}
                        }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create()
            .InitializeServices(_outputHelper)
            .GetConsole("P1")
            .LoginAsync()
            .WaitAsync()
            .CheckOperationAsync<InterviewingOperationData>(state =>
                Assert.False(state.Recording.Started)
            );
        }

        [Fact]
        public async Task StartRecording_InterviewingWithoutAutoStart_RecordingAreStartedOnlyAfterCommandExecution()
        {
            await new TestData()
            {
                Surveys = new[]
                    {
                        new Survey()
                        {
                            Tag = "S1", Assigns = "P1",
                            Interviews = new[]
                            {
                                new Interview() {Tag = "S1.I1"}
                            }
                        }
                    },
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create()
                .InitializeServices(_outputHelper)
                .GetConsole("P1")
                .LoginAsync()
                .WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(state =>
                    Assert.False(state.Recording.Started)
                )
                .StartRecordingAsync()
                .CheckOperationAsync<InterviewingOperationData>(state =>
                    Assert.True(state.Recording.Started)
                );
        }

        [Fact]
        public async Task GetState_InterviewingWithAutoStart_RecordingAreStarted()
        {
            await new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1", AutoStartRecording = true,
                        Interviews =  new[]
                        {
                            new Interview(){Tag = "S1.I1"}
                        }
                    }
                },
                Persons = new[] { new Person() { Tag = "P1" } }
            }.Create()
            .InitializeServices(_outputHelper)
            .GetConsole("P1")
            .LoginAsync()
            .WaitAsync()
            .CheckOperationAsync<InterviewingOperationData>(state =>
                Assert.True(state.Recording.Started)
            );
        }

        [Fact]
        public async Task CompleteInterview_TelephonyIsEnabled_RecordingHasAudioFlags()
        {
            var services = new TestData()
            {
                Surveys = new[]
                    {
                        new Survey()
                        {
                            Tag = "S1", Assigns = "P1", IsWholeInterviewRecordingEnabled = true,
                            Interviews = new[] {new Interview() {Tag = "S1.I1"}}
                        }
                    },
                Persons = new[] { new Person() { Tag = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1" } }
            }.Create().InitializeServices(_outputHelper);

            await services.GetConsole("P1")
                .LoginAsync("D0001")
                .EnableTelephonyAsync()
                .WaitInterviewAsync("S1.I1")
                .CompleteInterviewAsync().WaitAsync();

            var records = services.GetService<MemoryRecordingQueries>().Records;

            records.Count.Should().Be(1);
            records[0].HasAudio.Should().Be(true);
            records[0].RequestAudio.Should().Be(true);
        }

        [Fact]
        public async Task CompleteInterview_TelephonyIsDisabled_RecordingHasNotAudioFlags()
        {
            var services = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1", IsWholeInterviewRecordingEnabled = true,
                        Interviews = new[] {new Interview() {Tag = "S1.I1"}}
                    }
                },
                Persons = new[] { new Person() { Tag = "P1" } },
                Dialers = new[] { new Dialer() { Tag = "D1" } }
            }.Create().InitializeServices(_outputHelper);

            await services.GetConsole("P1")
                .LoginAsync("D0001")
                .DisableTelephonyAsync()
                .WaitInterviewAsync("S1.I1")
                .CompleteInterviewAsync().WaitAsync();

            var records = services.GetService<MemoryRecordingQueries>().Records;

            records.Count.Should().Be(1);
            records[0].HasAudio.Should().Be(false);
            records[0].RequestAudio.Should().Be(false);
        }

        [Fact]
        public async Task TwoPersonsStartsOneInterview_CheckDeferredMonitoringRecords()
        {
            var services = new TestData()
            {
                Surveys = new[]
                {
                    new Survey()
                    {
                        Tag = "S1", Assigns = "P1", IsWholeInterviewRecordingEnabled = true,
                        Interviews = new[] {new Interview() {Tag = "S1.I1"}}
                    }
                },
                Persons = new[] { new Person { Tag = "P1", TaskChoice = TaskChoiceMode.Manual, Name = "Person1" },
                    new Person { Tag = "P2", TaskChoice = TaskChoiceMode.Manual, Name = "Person2" } },
                Dialers = new[] { new Dialer { Tag = "D1" } }
            }.Create().InitializeServices(_outputHelper);

            var context = services.GetContext();
            var firstConsole = await services.GetConsole("P1").LoginAsync().WaitAsync().SelectInterviewAsync("S1.I1").EnableTelephonyAsync()
                .WaitInterviewAsync("S1.I1");

            var callForInterview = firstConsole.CallQueries.GetCallEntity(context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);
            Assert.Single(firstConsole.RecordingQueries.Records);
            var record = firstConsole.RecordingQueries.Records.FirstOrDefault(x => x.CallId == callForInterview.Id);
            Assert.Equal(context.Persons["P1"].Id, record.PersonId);
            Assert.Equal(context.Interviews["S1.I1"].Id, record.InterviewId);
            Assert.Equal(context.Surveys["S1"].SurveyId, record.SurveyId);

            await firstConsole.CallQueries.ReleaseCall(context.Company.Id, context.Surveys["S1"].SurveyId, context.Interviews["S1.I1"].Id);

            await services.GetConsole("P2").LoginAsync().WaitAsync().SelectInterviewAsync("S1.I1").EnableTelephonyAsync()
                .WaitInterviewAsync("S1.I1");
            Assert.Equal(2, firstConsole.RecordingQueries.Records.Count);
            record = firstConsole.RecordingQueries.Records.FirstOrDefault(x => x.CallId == callForInterview.Id);
            Assert.Equal(context.Persons["P2"].Id, record.PersonId);
            Assert.Equal(context.Interviews["S1.I1"].Id, record.InterviewId);
            Assert.Equal(context.Surveys["S1"].SurveyId, record.SurveyId);

            var oldRecord = firstConsole.RecordingQueries.Records.FirstOrDefault(x => x.CallId == null);
            Assert.Equal(context.Persons["P1"].Id, oldRecord.PersonId);
            Assert.Equal(context.Interviews["S1.I1"].Id, oldRecord.InterviewId);
            Assert.Equal(context.Surveys["S1"].SurveyId, oldRecord.SurveyId);
        }
    }
}
