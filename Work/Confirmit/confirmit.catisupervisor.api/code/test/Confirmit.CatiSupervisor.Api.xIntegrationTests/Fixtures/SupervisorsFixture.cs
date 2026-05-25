using System;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Dapper;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class SupervisorsFixture : FixtureImp
    {
        public ISupervisors SupervisorsClient { get; set; }
        public IAdmin AdminClient { get; set; }
        public ICallCenters CallCentersClient { get; set; }

        public class ActiveSupervisor
        {
            public string UserName { get; set; }
            public DateTime LastActiveTime { get; set; }
            public int Connections { get; set; }
            public int CallCenterId { get; set; }
        }
        
        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                SupervisorsClient = scope.GetService<ISupervisors>();
                AdminClient = scope.GetService<IAdmin>();
                CallCentersClient = scope.GetService<ICallCenters>();
            }
        }

        public async Task<IUserContext> GetSupervisorApiReadContext()
        {
            const string supervisorApiScopes = "catisupervisor api.catisupervisor.read notification";
            return await GetTrustedSubsystemContextAsync(supervisorApiScopes);
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ISupervisors>(BaseUri, false);
            services.AddConfirmitClient<ICallCenters>(BaseUri, false);
        }
        
        public async Task CleanUpErrors(int companyId, string alertType)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId); 
            
            var updateQuery = $@"DELETE FROM BvAlerts WHERE Type = @AlertType";
            await connection.ExecuteAsync(updateQuery, new { AlertType = alertType });
        }

        public async Task CheckSupervisorStatus(int companyId, string userName, int connections, int callCenterId)
        {
            var query = @"Select * FROM BvSupervisorsActive WHERE UserName = @UserName";
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var result = (await connection.QueryFirstOrDefaultAsync<ActiveSupervisor>(query, new
            {
                UserName = userName,
            }));
            if (connections == 0)
            {
                Assert.Null(result);
                return;
            }
            Assert.NotNull(result);
            Assert.Equal(userName, result.UserName);
            Assert.Equal(connections, result.Connections);
            Assert.Equal(callCenterId, result.CallCenterId);
            Assert.Equal(DateTime.UtcNow, result.LastActiveTime, TimeSpan.FromSeconds(5));
        }

        public async Task UpdateActiveSuperisorCallCenter(int companyId, string userName, int callCenterId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var updateQuery = $@"
                    UPDATE BvSupervisorsActive
                    SET CallCenterId = @CallCenterId
                    WHERE UserName = @UserName";
            await connection.ExecuteAsync(updateQuery, new { UserName = userName, CallCenterId = callCenterId });
        }

        public async Task<DateTime> CheckAlertStatus(int companyId, string alertType, bool wasAlertTriggered)
        {
            var query = "SELECT TriggerTime FROM BvAlerts WHERE Type = @AlertType";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var lastAlertTriggerTime = await connection.ExecuteScalarAsync<DateTime>(query, new { AlertType = alertType });
                if (!wasAlertTriggered)
                {
                    Assert.NotInRange((DateTime.UtcNow - lastAlertTriggerTime).TotalSeconds, 0, 10);
                    return lastAlertTriggerTime;
                }

                Assert.Equal(DateTime.UtcNow, lastAlertTriggerTime, TimeSpan.FromSeconds(15));
                return lastAlertTriggerTime;
            }
        }
    }
}
