using System.Net;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    public class NotificationsConsoleTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {
        public NotificationsConsoleTests(ITestOutputHelper outputHelper, FixtureImp fixture) : base(outputHelper, fixture)
        {
        }

        [Fact]
        public async Task Connect_DisconnectOtherConsole_Disconnect_Connect_Ok()
        {
            var context = await new TestData()
            {
                Persons = new[] { new Person() { Tag = "P1", Password = "CorrectPassword" } },
            }.CreateAsync(Fixture);

            //login
            using (var scope = await Fixture.CreateConsoleScopeAsync(context, "P1"))
            {
                var api = scope.GetService<IInterviewerApi>();
                await api.WaitNoCallsStateAsync();

                //Connect
                await PutConnectionState(context, api, "1", true);
                var task = await GetDbTask(scope, context);
                Assert.NotNull(task);
                Assert.Null(task.LastKeepAliveTime);

                //DisconnectOtherConsole
                await PutConnectionState(context, api, "2", false);
                task = await GetDbTask(scope, context);
                Assert.NotNull(task);
                Assert.Null(task.LastKeepAliveTime);

                //Disconnect
                await PutConnectionState(context, api, "1", false);
                task = await GetDbTask(scope, context);
                Assert.NotNull(task);
                Assert.NotNull(task.LastKeepAliveTime);

                //Connect
                await PutConnectionState(context, api, "1", true);
                task = await GetDbTask(scope, context);
                Assert.NotNull(task);
                Assert.Null(task.LastKeepAliveTime);
            }
        }

        private static async Task PutConnectionState(TestContext context, IInterviewerApi api, string connectionId, bool connected)
        {
            var connectionData = new UpdateConnectionStateNotificationData
            {
                CompanyId = context.Company.Id,
                PersonId = context.Persons["P1"].Id,
                ConnectionId = connectionId,
                Connected = connected
            };
            var response = await api.PutConnectionStatusAsync(connectionData);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        private static async Task<DbTask> GetDbTask(IServiceScope scope, TestContext context)
        {
            var task = await scope.GetService<DataBaseQueries>()
                .TryGetTaskByPersonIdAsync(context.Company.Id, context.Persons["P1"].Id);
            return task;
        }
    }
}