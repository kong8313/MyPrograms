using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using Xunit;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Newtonsoft.Json;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class MonitoringTests : IntegrationTestBase<MonitoringFixture>, IClassFixture<MonitoringFixture>
    {
        private static readonly SharedSurvey Survey1 = new();
        private readonly BBCCQueries _bbccQueries = new();
        
        public MonitoringTests(MonitoringFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task StartMonitoring_LoggedInUnderSupervisor_Unauthorized()
        {
            using (var scope = Fixture.CreateScope(Fixture.User))
            {
                var newInterviewerId = await Fixture.CreateNewInterviewer();

                var service = scope.GetService<IMonitoring>();
                var result = await service.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);

                Assert.Equal(HttpStatusCode.Unauthorized, result.StatusCode);
            }
        }

        [Fact]
        public async Task StartMonitoring_InterviewerIsNotLoggedIn_Conflict()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var result = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);
                Assert.Equal(HttpStatusCode.Conflict, result.StatusCode);
                
                var error = await result.Content.ReadAsStringAsync();
                Assert.Contains("is not logged in", error);
            }
        }

       [Fact]
        public async Task StartMonitoring_InterviewerIsLoggedIn_MonitoringStartsAndStopsSuccessfully()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);
                Assert.Equal(HttpStatusCode.OK, startMonitoringResult.StatusCode);
                
                // can start only one monitoring for the same interviewer
                var secondStartMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);
                Assert.Equal(HttpStatusCode.Conflict, secondStartMonitoringResult.StatusCode);
                var error = await secondStartMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains($"already started by {Fixture.User.UserName}", error);

                var monitoringSessionId = JsonConvert.DeserializeObject<string>(await startMonitoringResult.Content.ReadAsStringAsync());
                Assert.False(string.IsNullOrEmpty(monitoringSessionId));
                
                var stopMonitoringResult = await Fixture.MonitoringService.StopMonitoring(newInterviewerId, monitoringSessionId, Fixture.TestCompanyId);
                Assert.Equal(HttpStatusCode.OK, stopMonitoringResult.StatusCode);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }
        
        [Fact]
        public async Task StartMonitoring_RequestParametersAreIncorrect_BadRequest()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(0, Fixture.TestCompanyId, Fixture.User.UserName);
                Assert.Equal(HttpStatusCode.BadRequest, startMonitoringResult.StatusCode);
                var error = await startMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains("Incorrect interviewer id", error);
                
                startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, 0, Fixture.User.UserName);
                Assert.Equal(HttpStatusCode.InternalServerError, startMonitoringResult.StatusCode);
                
                startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, "");
                Assert.Equal(HttpStatusCode.BadRequest, startMonitoringResult.StatusCode);
                error = await startMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains("Supervisor name could not be empty", error);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

       [Fact]
        public async Task StopMonitoring_RequestParametersAreIncorrect_BadRequest()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);
                var monitoringSessionId = JsonConvert.DeserializeObject<string>(await startMonitoringResult.Content.ReadAsStringAsync());
                
                var stopMonitoringResult = await Fixture.MonitoringService.StopMonitoring(0, monitoringSessionId, Fixture.TestCompanyId);
                Assert.Equal(HttpStatusCode.BadRequest, stopMonitoringResult.StatusCode);
                var error = await stopMonitoringResult.Content.ReadAsStringAsync();
                Assert.Contains("Incorrect interviewer id", error);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

       [Fact]
        public async Task GetMonitoringData_MonitoringSessionExists_ReturnsMonitoringData()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                // start monitoring
                var startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);
                var monitoringSessionId = JsonConvert.DeserializeObject<string>(await startMonitoringResult.Content.ReadAsStringAsync());

                // get monitoring data
                var getMonitoringDataResult = await Fixture.MonitoringService.GetMonitoringData(newInterviewerId, monitoringSessionId, Fixture.TestCompanyId);
                var monitoringData = JsonConvert.DeserializeObject<MonitoringData>(await getMonitoringDataResult.Content.ReadAsStringAsync());
                Assert.Equal(monitoringSessionId, monitoringData.MonitoringSessionId);

                // stop monitoring
                await Fixture.MonitoringService.StopMonitoring(newInterviewerId, monitoringSessionId, Fixture.TestCompanyId);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

       [Fact]
        public async Task GetMonitoringData_MonitoringSessionDoesNotExists_ReturnsEmptyMonitoringData()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                // start monitoring
                var startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);
                var monitoringSessionId = JsonConvert.DeserializeObject<string>(await startMonitoringResult.Content.ReadAsStringAsync());

                // get monitoring data
                var getMonitoringDataResult = await Fixture.MonitoringService.GetMonitoringData(1111111, monitoringSessionId, Fixture.TestCompanyId);
                var monitoringData = JsonConvert.DeserializeObject<MonitoringData>(await getMonitoringDataResult.Content.ReadAsStringAsync());
                Assert.Null(monitoringData.MonitoringSessionId);

                // stop monitoring
                await Fixture.MonitoringService.StopMonitoring(newInterviewerId, monitoringSessionId, Fixture.TestCompanyId);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }

       [Fact]
        public async Task GetMonitoringData_WrongMonitoringSessionId_ReturnsBadRequest()
        {
            var newInterviewerId = await Fixture.CreateNewInterviewer();

            await _bbccQueries.EmulateBBCCLogin(newInterviewerId, Fixture.TestCompanyId);

            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                // start monitoring
                var startMonitoringResult = await Fixture.MonitoringService.StartMonitoring(newInterviewerId, Fixture.TestCompanyId, Fixture.User.UserName);
                var monitoringSessionId = JsonConvert.DeserializeObject<string>(await startMonitoringResult.Content.ReadAsStringAsync());

                // get monitoring data
                var getMonitoringDataResult = await Fixture.MonitoringService.GetMonitoringData(newInterviewerId, "123123", Fixture.TestCompanyId);
                Assert.Equal(HttpStatusCode.BadRequest, getMonitoringDataResult.StatusCode);
                var error = await getMonitoringDataResult.Content.ReadAsStringAsync();
                Assert.Contains("Wrong monitoring session id", error);

                // stop monitoring
                await Fixture.MonitoringService.StopMonitoring(newInterviewerId, monitoringSessionId, Fixture.TestCompanyId);
            }

            await _bbccQueries.EmulateBBCCLogout(newInterviewerId, Fixture.TestCompanyId);
        }
        
        [Fact]
        public async Task EnableLiveMonitoring_TrustedSubsystem_Success()
        {
            var context = await new TestData
            {
                Surveys =
                [
                    new Survey(Survey1) {
                        Tag = "S1",
                        Interviews =
                        [
                            new Interview { Tag = "S1.I1", RespondentName="testName1", TelephoneNumber="1123", ITS = 13, Call = new Call { State = CallState.InterviewInProgress } }
                        ]
                    }
                ],
                Persons =
                [
                    new Person {
                        Tag="P1"
                    }
                ]
            }.CreateAsync(Fixture);

            var survey = context.Surveys["S1"];
            var interviewId = context.Interviews["S1.I1"].Id;
            var interviewerId = context.Persons["P1"].Id;
            
            await _bbccQueries.EmulateBBCCLogin(
                interviewerId, context.Company.Id, false, 0, survey.SurveyId, interviewId);

            var supervisorApiReadContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(supervisorApiReadContext))
            {
                var response = await Fixture.MonitoringService.EnableLiveMonitoring(interviewerId, survey.ProjectId, context.Company.Id);
                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                var jsonContext = await Fixture.GetLiveMonitoringState(context.Company.Id, survey.SurveyId, interviewerId);
                Assert.NotNull(jsonContext);
                Assert.Contains("\"IsLiveMonitoringEnabled\":true", jsonContext);
            }

            await _bbccQueries.EmulateBBCCLogout(interviewerId, context.Company.Id);
        }
    }
}
