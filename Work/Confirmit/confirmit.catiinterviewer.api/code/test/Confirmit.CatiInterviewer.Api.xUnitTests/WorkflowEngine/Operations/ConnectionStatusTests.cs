using Confirmit.NetCore.Cati.TestFramework;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Xunit;
using Company = Confirmit.NetCore.Cati.TestFramework.Data.Company;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Operations
{
    public class ConnectionStatusTests
    {
        public ConnectionStatusTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        private readonly ITestOutputHelper _outputHelper;

        private async Task<(TestContext context, TestConsole console)> InitContext()
        {
            var context = new TestData()
            {
                Company = new Company() { Name = "CompanyName", Alias = "CompanyAlias" },
                Persons = new[]
                {
                    new Person { Tag = "P1", Name = "User1", Password = "CorrectPwd"}
                },
            }.Create();

            var serviceProvider = context.InitializeServices(_outputHelper);
            var console = serviceProvider.GetConsole("P1");

            await console.LoginAsync().WaitAsync();

            return (context, console);
        }

        [Fact]
        public async Task Connect_LastConnectionDate_Null()
        {
            var (context, console) = await InitContext();

            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "1", true);

            var dbTask = await console.GetDbTaskAsync();

            Assert.Null(dbTask.LastKeepAliveTime);
        }

        [Fact]
        public async Task Connect_Disconnect_LastConnectionDate_NotNull()
        {
            var (context, console) = await InitContext();
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "1", true);

            var dbTask = await console.GetDbTaskAsync();

            Assert.Null(dbTask.LastKeepAliveTime);

            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "1", false);

            dbTask = await console.GetDbTaskAsync();

            Assert.NotNull(dbTask.LastKeepAliveTime);
            AssertEx.MoreOrEqual("2020-02-02 10:00:00", dbTask.LastKeepAliveTime.Value);
        }

        [Fact]
        public async Task Connect_DisconnectOtherConsole_LastConnectionDate_NotChanged()
        {
            var (context, console) = await InitContext();

            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "1", true);

            var dbTask = await console.GetDbTaskAsync();

            Assert.Null(dbTask.LastKeepAliveTime);

            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "2", false);

            dbTask = await console.GetDbTaskAsync();

            Assert.Null(dbTask.LastKeepAliveTime);
        }

        [Fact]
        public async Task Connect_ConnectOtherConsole_Disconnect_LastConnectionDate_Changed()
        {
            var (context, console) = await InitContext();
            console.Time.SetUtcNow("2020-02-02 10:00:00");

            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "1", true);

            var dbTask = await console.GetDbTaskAsync();

            Assert.Null(dbTask.LastKeepAliveTime);

            console.Time.Shift("00:10:00");
            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "2", true);

            dbTask = await console.GetDbTaskAsync();

            Assert.Null(dbTask.LastKeepAliveTime);

            await console.UpdateConnectionStatusAsync(context.Persons["P1"].Id, "2", false);

            dbTask = await console.GetDbTaskAsync();

            Assert.NotNull(dbTask.LastKeepAliveTime);
            AssertEx.MoreOrEqual("2020-02-02 10:00:00", dbTask.LastKeepAliveTime.Value);
        }

    }
}