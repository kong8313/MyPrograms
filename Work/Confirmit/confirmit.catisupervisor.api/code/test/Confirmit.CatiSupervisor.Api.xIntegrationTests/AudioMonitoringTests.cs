using System;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using MultimodeSupervisorService;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class AudioMonitoringTests : IntegrationTestBase<AudioMonitoringFixture>, IClassFixture<AudioMonitoringFixture>
    {
        private readonly BBCCQueries _bbccQueries = new();
        
        public AudioMonitoringTests(AudioMonitoringFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task StartAudioMonitoring_LoggedInUnderSupervisor_Forbidden()
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var newInterviewerId = await Fixture.CreateNewInterviewer();
                var service = scope.GetService<IAudioMonitoring>();
                var telephoneNumber = Guid.NewGuid().ToString();
                var result = await service.StartAudioMonitoring(newInterviewerId, telephoneNumber);

                Assert.Equal(HttpStatusCode.Unauthorized, result.StatusCode);
            }
        }

        [Fact]
        public async Task StartAudioMonitoring_RequestParametersAreIncorrect_BadRequest()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            using (Fixture.CreateNormalUserScope())
            {
                var telephoneNumber = Guid.NewGuid().ToString();
                var startAudioMonitoringResult = await Fixture.AudioMonitoringService.StartAudioMonitoring(0, telephoneNumber);
                Assert.Equal(HttpStatusCode.BadRequest, startAudioMonitoringResult.StatusCode);
                var error = await startAudioMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains("Incorrect interviewer id", error);

                startAudioMonitoringResult = await Fixture.AudioMonitoringService.StartAudioMonitoring(newInterviewerId, "");
                Assert.Equal(HttpStatusCode.BadRequest, startAudioMonitoringResult.StatusCode);
                error = await startAudioMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains("Telephone number could not be empty", error);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

        [Fact]
        public async Task StartAudioMonitoring_InterviewerIsNotLoggedIn_Conflict()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            using (Fixture.CreateNormalUserScope())
            {
                var telephoneNumber = Guid.NewGuid().ToString();
                var result = await Fixture.AudioMonitoringService.StartAudioMonitoring(newInterviewerId, telephoneNumber);
                Assert.Equal(HttpStatusCode.Conflict, result.StatusCode);

                var error = await result.Content.ReadAsStringAsync();
                Assert.Contains("AudioMonitoringNotPermitted", error);
            }
        }

        [Fact]
        public async Task StartAudioMonitoring_InterviewerIsLoggedInToBBCC_And_NotLoggedInToDialer_InternalServerError()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            using (Fixture.CreateNormalUserScope())
            {
                var telephoneNumber = Guid.NewGuid().ToString();
                var startMonitoringResult = await Fixture.AudioMonitoringService.StartAudioMonitoring(newInterviewerId, telephoneNumber);
                var errorMessage = await startMonitoringResult.Content.ReadAsStringAsync();
                Assert.Equal(HttpStatusCode.InternalServerError, startMonitoringResult.StatusCode);
                Assert.Contains("Unable to start audio monitoring: interviewer is not logged in to dialer.", errorMessage);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

        [Fact]
        public async Task StopAudioMonitoring_RequestParametersAreIncorrect_BadRequest()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            using (Fixture.CreateNormalUserScope())
            {
                var stopAudioMonitoringResult = await Fixture.AudioMonitoringService.StopAudioMonitoring(0);
                Assert.Equal(HttpStatusCode.BadRequest, stopAudioMonitoringResult.StatusCode);
                var error = await stopAudioMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains("Incorrect interviewer id", error);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

        [Fact]
        public async Task StopAudioMonitoring_InterviewerIsNotLoggedIn_Ok()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            using (Fixture.CreateNormalUserScope())
            {
                var result = await Fixture.AudioMonitoringService.StopAudioMonitoring(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            }
        }

        [Fact]
        public async Task SetMonitoringMode_RequestParametersAreIncorrect_BadRequest()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            using (Fixture.CreateNormalUserScope())
            {
                var result = await Fixture.AudioMonitoringService.SetMonitoringMode(0, MonitorMode.Barging);
                Assert.Equal(HttpStatusCode.BadRequest, result.StatusCode);
                var error = await result.Content.ReadAsStringAsync();
                Assert.Contains("Incorrect interviewer id", error);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

        [Fact]
        public async Task SetMonitoringMode_InterviewerIsNotLoggedIn_Ok()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            using (Fixture.CreateNormalUserScope())
            {
                var result = await Fixture.AudioMonitoringService.SetMonitoringMode(newInterviewerId, MonitorMode.Barging);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            }
        }

        [Fact]
        public async Task GetMonitoringStatus_RequestParametersAreIncorrect_BadRequest()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            using (Fixture.CreateNormalUserScope())
            {
                var telephoneNumber = Guid.NewGuid().ToString();
                var startAudioMonitoringResult = await Fixture.AudioMonitoringService.StartAudioMonitoring(0, telephoneNumber);
                Assert.Equal(HttpStatusCode.BadRequest, startAudioMonitoringResult.StatusCode);
                var error = await startAudioMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains("Incorrect interviewer id", error);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

        [Fact]
        public async Task GetMonitoringStatus_InterviewerIsNotLoggedIn_DefaultMonitoringStatus()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            using (Fixture.CreateNormalUserScope())
            {
                var result = await Fixture.AudioMonitoringService.GetMonitoringStatus(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                var monitoringStatus = JsonConvert.DeserializeObject<AudioMonitoringStatus>(await result.Content.ReadAsStringAsync());
                Assert.NotNull(monitoringStatus);
                Assert.False(monitoringStatus.IsBargingModeAllowed);
                Assert.False(monitoringStatus.IsCoachingModeAllowed);
                Assert.False(monitoringStatus.IsMonitoringAudio);
                Assert.Empty(monitoringStatus.TelephoneNumber);
                Assert.Equal(MonitorMode.Listening, monitoringStatus.MonitorMode);
            }
        }

        [Fact]
        public async Task GetMonitoringStatus_InterviewerIsLoggedIn_But_NoAudioSession_DefaultMonitoringStatus()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            using (Fixture.CreateNormalUserScope())
            {
                var result = await Fixture.AudioMonitoringService.GetMonitoringStatus(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                var monitoringStatus = JsonConvert.DeserializeObject<AudioMonitoringStatus>(await result.Content.ReadAsStringAsync());
                Assert.NotNull(monitoringStatus);
                Assert.False(monitoringStatus.IsBargingModeAllowed);
                Assert.False(monitoringStatus.IsCoachingModeAllowed);
                Assert.False(monitoringStatus.IsMonitoringAudio);
                Assert.Empty(monitoringStatus.TelephoneNumber);
                Assert.False(monitoringStatus.CanMonitorAudio);
                Assert.Equal(MonitorMode.Listening, monitoringStatus.MonitorMode);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }
    }
}
