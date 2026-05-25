using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework;
using System.Threading.Tasks;
using Xunit;
using System.Net;
using Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    public class SupervisorsTests : IntegrationTestBase<SupervisorsFixture>, IClassFixture<SupervisorsFixture>
    {
        private readonly BBCCQueries _bbccQueries = new();

        public SupervisorsTests(SupervisorsFixture fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task AddActiveSupervisor_And_RemoveActiveSupervisor_WorksCorrectly()
        {
            var context = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(context))
            {
                var result = await Fixture.SupervisorsClient.AddActiveSupervisor(Fixture.User.UserName, Fixture.User.CompanyId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                await Fixture.CheckSupervisorStatus(Fixture.User.CompanyId, Fixture.User.UserName, 1, 0);

                await Fixture.SupervisorsClient.AddActiveSupervisor(Fixture.User.UserName, Fixture.User.CompanyId);
            }
            using (Fixture.CreateScope(Fixture.User))
            {
                // Need to switch to user context to update active supervisor call center id
                await Fixture.CallCentersClient.UpdateActiveSupervisorCurrentCallCenter();
            }
            using (Fixture.CreateScope(context))
            {
                await Fixture.CheckSupervisorStatus(Fixture.User.CompanyId, Fixture.User.UserName, 2, 1);

                await Fixture.SupervisorsClient.RemoveActiveSupervisor(Fixture.User.UserName, Fixture.User.CompanyId);
                await Fixture.CheckSupervisorStatus(Fixture.User.CompanyId, Fixture.User.UserName, 1, 1);

                await Fixture.SupervisorsClient.RemoveActiveSupervisor(Fixture.User.UserName, Fixture.User.CompanyId);
                await Fixture.CheckSupervisorStatus(Fixture.User.CompanyId, Fixture.User.UserName, 0, 1);

                var result = await Fixture.SupervisorsClient.RemoveActiveSupervisor(Fixture.User.UserName, Fixture.User.CompanyId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            }
        }

        [Fact(Skip = "Need to investigate failure")]
        public async Task InterviewerWaitingStates_AlertSendIfSettingsMet()
        {
            var interviewerContext = await new TestData
            {
                Persons =
                [
                    new Person() {
                        Tag = "P1"
                    },
                    new Person() {
                        Tag = "P2"
                    },
                    new Person() {
                        Tag = "P3"
                    }
                ]
            }.CreateAsync(Fixture);

            var trustedSubsystemContext = await Fixture.GetSupervisorApiReadContext();
            using (Fixture.CreateScope(trustedSubsystemContext))
            {
                var user = Fixture.User;

                var result = await Fixture.SupervisorsClient.AddActiveSupervisor(user.UserName, user.CompanyId);
                await Fixture.UpdateActiveSuperisorCallCenter(user.CompanyId, user.UserName, 1);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                await Fixture.CheckSupervisorStatus(user.CompanyId, user.UserName, 1, 1);

                await _bbccQueries.EmulateBBCCLogin(interviewerContext.Persons["P1"].Id, interviewerContext.Company.Id, false, 0, 0, (int)InterviewState.NO_CALLS, -5);
                await _bbccQueries.EmulateBBCCLogin(interviewerContext.Persons["P2"].Id, interviewerContext.Company.Id, false, 0, 0, (int)InterviewState.WAITING, -4);
                await _bbccQueries.EmulateBBCCLogin(interviewerContext.Persons["P3"].Id, interviewerContext.Company.Id, false, 0, 0, (int)InterviewState.SELECTING, -15);
                await Fixture.SupervisorsClient.TriggerAlertForSupervisors(user.CompanyId);
                var alertTriggerTimeNoCalls = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.NoCalls, true);
                var alertTriggerTimeWaiting = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.Waiting, true);
                var alertTriggerTimeSelecting = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.Selecting, true);

                // Check alert not triggered again because of delay
                await Fixture.SupervisorsClient.TriggerAlertForSupervisors(user.CompanyId);

                var alertTriggerTimeNoCallsNew = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.NoCalls, true);
                var alertTriggerTimeWaitingNew = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.Waiting, true);
                var alertTriggerTimeSelectingNew = await Fixture.CheckAlertStatus(user.CompanyId, AlertType.Selecting, true);

                Assert.Equal(alertTriggerTimeNoCalls, alertTriggerTimeNoCallsNew);
                Assert.Equal(alertTriggerTimeWaiting, alertTriggerTimeWaitingNew);
                Assert.Equal(alertTriggerTimeSelecting, alertTriggerTimeSelectingNew);

                result = await Fixture.SupervisorsClient.RemoveActiveSupervisor(user.UserName, user.CompanyId);
                Assert.Equal(HttpStatusCode.OK, result.StatusCode);
                await Fixture.CleanUpErrors(user.CompanyId, AlertType.NoCalls);
                await Fixture.CleanUpErrors(user.CompanyId, AlertType.Waiting);
                await Fixture.CleanUpErrors(user.CompanyId, AlertType.Selecting);
            }
        }
    }
}
