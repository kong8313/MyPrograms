using System.Net;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using xRetry;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class NotificationsTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public NotificationsTests(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task Schedule_Ok()
        {
            var context = await new TestData
            {
            }.CreateAsync(Fixture);

            using (var scope = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                var response = await scope.GetService<INotifications>().ScheduleAsync(new NotificationData
                {
                    CompanyId = context.Company.Id
                });

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }

        [Fact]
        public async Task UpdateLiveMonitoringState_SetTrueAndFalse_ConsoleDataCorrect()
        {
            var context = await new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } }
            }.CreateAsync(Fixture);

            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();

                var state = await api.WaitNoCallsStateAsync();
                Assert.False(state.Monitoring.Started);

                var personId = context.Persons["P1"].Id;
                var companyId = context.Company.Id;

                await SetLiveMonitoringStatus(true, companyId, personId);

                state = await api.WaitNoCallsStateAsync();
                Assert.True(state.Monitoring.Started);

                await SetLiveMonitoringStatus(false, companyId, personId);

                state = await api.WaitNoCallsStateAsync();
                Assert.False(state.Monitoring.Started);
            }
        }

        private async Task SetLiveMonitoringStatus(bool status, int companyId, int personId)
        {
            using (var scope2 = Fixture.CreateScope(await Fixture.GetTrustedSubsystemContextAsync()))
            {
                var response = await scope2.GetService<INotifications>().UpdateLiveMonitoringStatusAsync(new UpdateLiveMonitoringStateNotificationData()
                {
                    CompanyId = companyId,
                    PersonId = personId,
                    LiveMonitoringStarted = status
                });

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            }
        }
    }
}
