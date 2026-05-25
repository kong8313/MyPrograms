using System;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.IntegrationTestFramework;
using MultimodeSupervisorService;
using Newtonsoft.Json;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Xunit;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using xRetry.v3;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    [Collection(TestCollections.DialerSpecificTests)]
    public class AudioMonitoringTestsWithDialer : IntegrationTestBase<AudioMonitoringFixture>, IClassFixture<AudioMonitoringFixture>
    {
        private readonly BBCCQueries _bbccQueries = new();
        
        public AudioMonitoringTestsWithDialer(AudioMonitoringFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [RetryFact]
        public async Task StartAudioMonitoring_GetAudioMonitorStatus_StopMonitor_GetStatus_Success()
        {
            var context = await new TestData
            {
                Dialers = [new PredictiveDialer() { Tag = "D1" }],
                Company = Fixture.GetCompanyWithDialer(),
            }.CreateAsync(Fixture);

            var newInterviewerId = await Fixture.CreateNewInterviewer();
            var user = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiSuperviseMonitor], context);

            using (Fixture.CreateScope(user))
            {
                await _bbccQueries.EmulateBBCCLogin(newInterviewerId, context.Company.Id, true, context.Dialers["D1"].Id);

                var telephoneNumber = Guid.NewGuid().ToString();
                //Start monitor
                var startMonitoringResult = await Fixture.AudioMonitoringService.StartAudioMonitoring(newInterviewerId, telephoneNumber);
                Assert.True(startMonitoringResult.IsSuccessStatusCode);

                //Check audio monitor status
                var result = await Fixture.AudioMonitoringService.GetMonitoringStatus(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                var monitoringStatus = JsonConvert.DeserializeObject<AudioMonitoringStatus>(await result.Content.ReadAsStringAsync());
                Assert.NotNull(monitoringStatus);
                Assert.True(monitoringStatus.IsBargingModeAllowed);
                Assert.True(monitoringStatus.IsCoachingModeAllowed);
                Assert.True(monitoringStatus.IsMonitoringAudio);
                Assert.Equal(telephoneNumber, monitoringStatus.TelephoneNumber);
                Assert.Equal(MonitorMode.Listening, monitoringStatus.MonitorMode);

                //Stop monitor
                var stopMonitoringResult = await Fixture.AudioMonitoringService.StopAudioMonitoring(newInterviewerId);
                Assert.True(stopMonitoringResult.IsSuccessStatusCode);

                //Check audio monitor status - default status
                result = await Fixture.AudioMonitoringService.GetMonitoringStatus(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                monitoringStatus = JsonConvert.DeserializeObject<AudioMonitoringStatus>(await result.Content.ReadAsStringAsync());
                Assert.NotNull(monitoringStatus);
                Assert.False(monitoringStatus.IsBargingModeAllowed);
                Assert.False(monitoringStatus.IsCoachingModeAllowed);
                Assert.False(monitoringStatus.IsMonitoringAudio);
                Assert.Empty(monitoringStatus.TelephoneNumber);
                Assert.Equal(MonitorMode.Listening, monitoringStatus.MonitorMode);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, context.Company.Id);
        }

        [RetryFact]
        public async Task SetMonitoringMode_CheckMonitorMode_Ok()
        {
            var context = await new TestData
            {
                Dialers = [new PredictiveDialer() { Tag = "D1" }],
                Company = Fixture.GetCompanyWithDialer(),

            }.CreateAsync(Fixture);

            var newInterviewerId = await Fixture.CreateNewInterviewer();
            var user = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiSuperviseMonitor], context);

            using (Fixture.CreateScope(user))
            {
                await _bbccQueries.EmulateBBCCLogin(newInterviewerId, context.Company.Id, true, context.Dialers["D1"].Id);

                var telephoneNumber = Guid.NewGuid().ToString();
                var startMonitoringResult = await Fixture.AudioMonitoringService.StartAudioMonitoring(newInterviewerId, telephoneNumber);
                Assert.Equal(HttpStatusCode.OK, startMonitoringResult.StatusCode);

                var result = await Fixture.AudioMonitoringService.SetMonitoringMode(newInterviewerId, MonitorMode.Barging);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);

                //Check audio monitor status
                result = await Fixture.AudioMonitoringService.GetMonitoringStatus(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                var monitoringStatus = JsonConvert.DeserializeObject<AudioMonitoringStatus>(await result.Content.ReadAsStringAsync());
                Assert.NotNull(monitoringStatus);
                Assert.True(monitoringStatus.IsBargingModeAllowed);
                Assert.True(monitoringStatus.IsCoachingModeAllowed);
                Assert.True(monitoringStatus.IsMonitoringAudio);
                Assert.True(monitoringStatus.CanMonitorAudio);
                Assert.Equal(telephoneNumber, monitoringStatus.TelephoneNumber);
                Assert.Equal(MonitorMode.Barging, monitoringStatus.MonitorMode);

                //Stop monitor
                var stopMonitoringResult = await Fixture.AudioMonitoringService.StopAudioMonitoring(newInterviewerId);
                Assert.True(stopMonitoringResult.IsSuccessStatusCode);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, context.Company.Id);
        }

        [RetryFact]
        public async Task StartAudioMonitoring_StopMonitoring_GetStatus_AudioStoped()
        {
            var context = await new TestData
            {
                Dialers = [new PredictiveDialer() { Tag = "D1" }],
                Company = Fixture.GetCompanyWithDialer(),

            }.CreateAsync(Fixture);

            var monitoringSessionId = "";
            var newInterviewerId = 0; 
            var trustedSubsystemScope = await Fixture.GetTrustedSubsystemContextAsync("catisupervisor api.catisupervisor.read");
            var companyId = context.Company.Id;

            var userContext = await Fixture.CreateUserAsync([SystemPermissions.SystemCatiSuperviseMonitor], context);

            using (var scope = Fixture.CreateScope(userContext))
            {
                newInterviewerId = await Fixture.CreateNewInterviewer(scope);
            }

            using (Fixture.CreateScope(trustedSubsystemScope))
            {
                await _bbccQueries.EmulateBBCCLogin(newInterviewerId, companyId, true, context.Dialers["D1"].Id);

                //Start monitor
                var startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, companyId, userContext.UserName);
                Assert.Equal(HttpStatusCode.OK, startMonitoringResult.StatusCode);
                monitoringSessionId = JsonConvert.DeserializeObject<string>(await startMonitoringResult.Content.ReadAsStringAsync());
                Assert.False(string.IsNullOrEmpty(monitoringSessionId));
            }

            using (Fixture.CreateScope(userContext))
            {
                var telephoneNumber = Guid.NewGuid().ToString();
                var startAudioMonitoringResult = await Fixture.AudioMonitoringService.StartAudioMonitoring(newInterviewerId, telephoneNumber);
                Assert.True(startAudioMonitoringResult.IsSuccessStatusCode);

                //Check audio monitor status
                var result = await Fixture.AudioMonitoringService.GetMonitoringStatus(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                var monitoringStatus = JsonConvert.DeserializeObject<AudioMonitoringStatus>(await result.Content.ReadAsStringAsync());
                Assert.NotNull(monitoringStatus);
                Assert.Equal(telephoneNumber, monitoringStatus.TelephoneNumber);
            }

            using (Fixture.CreateScope(trustedSubsystemScope))
            {
                //Stop monitor
                var stopMonitoringResult = await Fixture.MonitoringService.StopMonitoring(newInterviewerId, monitoringSessionId, companyId);
                Assert.True(stopMonitoringResult.IsSuccessStatusCode);
            }

            using (Fixture.CreateScope(userContext))
            {
                //Check audio monitor status - default status
                var result = await Fixture.AudioMonitoringService.GetMonitoringStatus(newInterviewerId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                var monitoringStatus = JsonConvert.DeserializeObject<AudioMonitoringStatus>(await result.Content.ReadAsStringAsync());
                Assert.NotNull(monitoringStatus);
                Assert.Empty(monitoringStatus.TelephoneNumber);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, companyId);
        }

    }
}
