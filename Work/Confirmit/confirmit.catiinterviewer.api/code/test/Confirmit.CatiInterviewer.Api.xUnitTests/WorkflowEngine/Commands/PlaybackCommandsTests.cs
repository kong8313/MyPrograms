using Confirmit.NetCore.Cati.Framework.Common;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using FluentAssertions;
using MultimideManagmentService;
using Xunit;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;
using OperationType = Confirmit.CatiInterviewer.Api.Controllers.Dto.OperationType;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Commands
{
    public class PlaybackCommandsTests
    {
        private readonly ITestOutputHelper _outputHelper;

        public PlaybackCommandsTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task PlaybackCommandsDontExist_If_No_DialerConnection()
        {
            var services = new TestData
            {
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync();

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "StartPlayback");
            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "StopPlayback");
            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "PauseOrResumePlayback");
        }

        [Fact]
        public async Task PlaybackCommands_Exist()
        {
            var context = await PrepareTest();
            var console = context.Console;

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "StartPlayback");
            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "StopPlayback");
            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "PauseOrResumePlayback");
        }

        [Fact]
        public async Task StartPlaybackCommand_SoundFileNameUpdated_DialerCalled()
        {
            var context = await PrepareTest();
            var console = context.Console;
            var dialer = context.Dialer;

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
            var fileName = "test.wav";

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "StartPlayback");

            await console.StartPlaybackAsync(fileName, false).WaitAsync();
            dialer.StartPlayback.History.Count.Should().Be(1);
            dialer.StartPlayback.History[0].FileName.Should().Be(fileName);

            Assert.Equal(fileName, ((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
        }

        [Fact]
        public async Task StartPlaybackCommandCalledTwice_SameFileName_DialerCalledTwice()
        {
            var context = await PrepareTest();
            var console = context.Console;
            var dialer = context.Dialer;

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
            var fileName = "test.wav";

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "StartPlayback");

            await console.StartPlaybackAsync(fileName, false).WaitAsync();
            dialer.StartPlayback.History.Count.Should().Be(1);
            dialer.StartPlayback.History[0].FileName.Should().Be(fileName);

            await console.StartPlaybackAsync(fileName, false).WaitAsync();
            dialer.StartPlayback.History.Count.Should().Be(2);
            dialer.StartPlayback.History[1].FileName.Should().Be(fileName);

            Assert.Equal(fileName, ((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
        }

        [Fact]
        public async Task AutomaticStartPlayback_DoesntCallDialer_If_FileAlreadyPlaying()
        {
            var context = await PrepareTest();
            var console = context.Console;
            var dialer = context.Dialer;

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
            var fileName = "test.wav";

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "StartPlayback");

            await console.StartPlaybackAsync(fileName, false).WaitAsync();
            dialer.StartPlayback.History.Count.Should().Be(1);
            dialer.StartPlayback.History[0].FileName.Should().Be(fileName);
            // Should not trigger StartPlayback
            await console.StartPlaybackAsync(fileName, true).WaitAsync();
            dialer.StartPlayback.History.Count.Should().Be(1);

            Assert.Equal(fileName, ((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
        }

        [Fact]
        public async Task StopPlaybackCallsDialer_And_NullifiesCurrentSoundFile()
        {
            var context = await PrepareTest();
            var console = context.Console;
            var dialer = context.Dialer;

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);

            var fileName = "test.wav";
            await console.StartPlaybackAsync(fileName, false).WaitAsync();
            dialer.StartPlayback.History.Count.Should().Be(1);
            dialer.StartPlayback.History[0].FileName.Should().Be(fileName);
            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "StopPlayback");

            await console.StopPlaybackAsync().WaitAsync();
            dialer.StopPlayback.History.Count.Should().Be(1);

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
        }

        [Fact]
        public async Task PauseOrResumePlaybackWorksCorrectly()
        {
            var context = await PrepareTest();
            var console = context.Console;
            var dialer = context.Dialer;

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);

            (await console.GetStateAsync()).Commands.Should().Contain(x => x.Name == "PauseOrResumePlayback");

            await console.PauseOrResumePlaybackAsync().WaitAsync();
            dialer.PauseOrResumePlayback.History.Count.Should().Be(1);
        }

        [Fact]
        public async Task PauseOrResumePlayback_NotSupported_IfDialerDoesntSupportIt()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1", IsPauseOrResumePlaybackSupported = false } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    x.Operation.Should().BeNull();
                });

            var dialer = services.GetDialerSimulator().Configure(x => x.StartPlayback.Init());

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);

            (await console.GetStateAsync()).Commands.Should().NotContain(x => x.Name == "PauseOrResumePlayback");
        }
        
        [Fact]
        public async Task ErrorDuringStopPlayback_NoErrorMessageReturned()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    x.Operation.Should().BeNull();
                });

            var dialer = services.GetDialerSimulator().Configure(x => x.StopPlayback.Init((s, a) => Task.FromResult((int)DialerErrorCode.Exception)));

            Assert.Null(((await console.GetStateAsync()).Operation as InterviewingOperationData).CurrentSoundFile);
            await console.StartPlaybackAsync("filename", false).WaitAsync();
            await console.StopPlaybackAsync().WaitAsync();

            (await console.GetStateAsync()).Message.Should().BeNull();
        }
        
        private async Task<(Tools.TestConsole Console, DialerSimulator Dialer)> PrepareTest()
        {
            var services = new TestData
            {
                Dialers = new[] { new Dialer() { Tag = "D1" } },
                Surveys = new[] { new Survey { Tag = "S1", DialingMode = DialingMode.Preview, Interviews = new[] { new Interview { Tag = "S1.I1" } } } },
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName", TaskChoice = TaskChoiceMode.SurveyAssignment, AutomaticSurvey = "S1" } }
            }.Create().InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync().EnableTelephonyAsync("1ex").WaitInterviewAsync("S1.I1");
            await console.DialAsync("555-55-55").WaitAsync().ConfirmSubOperationAsync().WaitAsync()
                .CheckOperationAsync<InterviewingOperationData>(x =>
                {
                    x.Type.Should().Be(OperationType.Interviewing);
                    x.TelephoneConnection.Should().Be(DialConnectionState.Connected);
                    x.Operation.Should().BeNull();
                });
            var dialer = services.GetDialerSimulator();
            return (console, dialer);
        }
    }
}
