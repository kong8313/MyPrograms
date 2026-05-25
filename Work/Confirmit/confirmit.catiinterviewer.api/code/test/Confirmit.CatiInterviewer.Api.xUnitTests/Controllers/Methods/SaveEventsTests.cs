using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.CATI.Monitoring.Common;
using Confirmit.CATI.Monitoring.Common.StateData;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Controllers.Methods
{
    public class SaveEventsTests
    {
        public SaveEventsTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        [Fact]
        public async Task SaveEvents_FirstBatchWithoutStartInterview_StartInterviewEventIsAddedIntoEvents()
        {
            var context = new TestData()
            {
                Surveys = new[]
                {
                    new Survey
                    {
                        Tag = "S1", Assigns = "P1",
                        Interviews = new[] { new Interview() {Tag = "S1.I1"} }
                    }
                },
                Persons = new[] { new Person { Tag = "P1" } }
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var interviewing = await console.LoginAsync().WaitInterviewAsync("S1.I1").GetOperationAsync<InterviewingOperationData>();
            var time = DateTime.Parse("10.10.2020");
            await console.SaveEventsAsync(
                new EventsBatchData()
                {
                    ClientUtcTime = time,
                    Events = new[] {new EventInfo()
                    {
                        Type = MonitoringMessageTypes.ShowInformationMessage,
                        Time = time,
                        RecordingId = interviewing.Recording.Id,
                        MonitoringId = null,
                        State = new ShowInformationStateData(){Message = ""}
                    } }
                });

            var recording = services.GetService<MemoryRecordingQueries>();
            var events = recording.GetEvents("S1.I1");

            events.Length.Should().Be(3);
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewStartMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-2));
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewInitialMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-1));
        }

        [Fact]
        public async Task SaveEvents_FirstBatchHasLessTimeThenServerTime_EventsAreSaved()
        {
            var context = new TestData
            {
                Surveys = [ new Survey { Tag = "S1", Assigns = "P1", Interviews = [ new Interview { Tag = "S1.I1" } ] } ],
                Persons = [ new Person { Tag = "P1" } ]
            }.Create();

            var services = context.InitializeServices(_outputHelper);

            services.GetService<FrozenTimeService>().SetUtcNow("11.10.2020");

            var console = services.GetConsole("P1");
            var interviewing = await console.LoginAsync().WaitInterviewAsync("S1.I1").GetOperationAsync<InterviewingOperationData>();
            var time = DateTime.Parse("10.10.2020");

            await console.SaveEventsAsync(
                new EventsBatchData
                {
                    ClientUtcTime = time,
                    Events =
                    [
                        new EventInfo
                        {
                            Type = MonitoringMessageTypes.ShowInformationMessage,
                            Time = time,
                            RecordingId = interviewing.Recording.Id,
                            MonitoringId = null,
                            State = new ShowInformationStateData { Message = "" }
                        }
                    ]
                });

            var recording = services.GetService<MemoryRecordingQueries>();
            var events = recording.GetEvents("S1.I1");

            events.Length.Should().Be(3);
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewStartMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-2));
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewInitialMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-1));
        }

        [Fact]
        public async Task SaveEvents_FirstBatchWithStartInterview_StartInterviewEventIsNotDuplicatedInEvents()
        {
            var context = new TestData
            {
                Surveys = [ new Survey { Tag = "S1", Assigns = "P1", Interviews = [ new Interview { Tag = "S1.I1" } ] } ],
                Persons = [ new Person { Tag = "P1" } ]
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var interviewing = await console.LoginAsync().WaitInterviewAsync("S1.I1").GetOperationAsync<InterviewingOperationData>();
            var time = DateTime.Parse("10.10.2020");
            await console.SaveEventsAsync(
                new EventsBatchData
                {
                    ClientUtcTime = time,
                    Events =
                    [
                        new EventInfo
                        {
                            Type = MonitoringMessageTypes.InterviewStartMessage,
                            Time = time.AddMilliseconds(-20),
                            RecordingId = interviewing.Recording.Id,
                            MonitoringId = null,
                            State = new InterviewStartStateData()
                        },
                        new EventInfo
                        {
                            Type = MonitoringMessageTypes.InterviewInitialMessage,
                            Time = time.AddMilliseconds(-10),
                            RecordingId = interviewing.Recording.Id,
                            MonitoringId = null,
                            State = new InterviewingInitialStateData()
                        },
                        new EventInfo
                        {
                            Type = MonitoringMessageTypes.ShowInformationMessage,
                            Time = time,
                            RecordingId = interviewing.Recording.Id,
                            MonitoringId = null,
                            State = new ShowInformationStateData { Message = "" }
                        }
                    ]
                });

            var recording = services.GetService<MemoryRecordingQueries>();
            var events = recording.GetEvents("S1.I1");

            events.Length.Should().Be(3);
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewStartMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-20));
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewInitialMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-10));
        }

        [Fact]
        public async Task SaveEvents_SecondBatchWithoutStartInterview_StartInterviewEventIsAddedIntoEventsOnlyOnesTime()
        {
            var context = new TestData
            {
                Surveys = [ new Survey { Tag = "S1", Assigns = "P1", Interviews = [ new Interview { Tag = "S1.I1" } ] } ],
                Persons = [ new Person { Tag = "P1" } ]
            }.Create();

            var services = context.InitializeServices(_outputHelper);
            var console = services.GetConsole("P1");
            var interviewing = await console.LoginAsync().WaitInterviewAsync("S1.I1").GetOperationAsync<InterviewingOperationData>();
            var time = DateTime.Parse("10.10.2020");
            await console.SaveEventsAsync(
                new EventsBatchData
                {
                    ClientUtcTime = time,
                    Events =
                    [
                        new EventInfo
                        {
                            Type = MonitoringMessageTypes.ShowInformationMessage,
                            Time = time,
                            RecordingId = interviewing.Recording.Id,
                            MonitoringId = null,
                            State = new ShowInformationStateData { Message = "" }
                        }
                    ]
                });

            await console.SaveEventsAsync(
                new EventsBatchData
                {
                    ClientUtcTime = time,
                    Events =
                    [
                        new EventInfo
                        {
                            Type = MonitoringMessageTypes.ShowInformationMessage,
                            Time = time,
                            RecordingId = interviewing.Recording.Id,
                            MonitoringId = null,
                            State = new ShowInformationStateData { Message = "" }
                        }
                    ]
                });

            var recording = services.GetService<MemoryRecordingQueries>();
            var events = recording.GetEvents("S1.I1");

            events.Length.Should().Be(4);
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewStartMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-2));
            events.Should().ContainSingle(x => x.MessageType == MonitoringMessageTypes.InterviewInitialMessage)
                .Subject.TimeStamp.Should().Be(time.AddMilliseconds(-1));
        }
    }
}
