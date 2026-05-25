using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class SchedulingScriptsFixture : FixtureImp
    {
        public ISchedulingScripts SchedulingScriptService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                SchedulingScriptService = scope.GetService<ISchedulingScripts>();
            }
        }

        public async Task<IUserContext> CreateUserContextWithCatiSchedulingPermission(TestContext context)
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseScheduling], context, true);
        }

        public async Task<string> GetScheduleName(int companyId, int ScheduleId)
        {
            using var command = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId).CreateCommand();
            command.CommandText = $"SELECT Name FROM BvSchedule WHERE ScheduleID = {ScheduleId}";
            return (string)await command.ExecuteScalarAsync();
        }

        public async Task<IEnumerable<SchedulingScript>> GetAll(int companyId)
        {
            var query = "SELECT [ScheduleId], [Name] FROM [BvSchedule]";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryAsync<SchedulingScript>(query);
        }


        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ISchedulingScripts>(BaseUri, false);
        }
    }
}
