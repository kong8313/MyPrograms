using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class DialersFixture : FixtureImp
    {
        protected override CatiTestCompany TestCompany => CatiTestCompany.WithDialer;
        
        public IDialers DialersService { get; set; }
        private IConfiguration Configuration { get; set; }
        public IRecordedInterviews RecordedInterviewsService { get; set; }
        
        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                RecordedInterviewsService = scope.GetService<IRecordedInterviews>();
                DialersService = scope.GetService<IDialers>();
                Configuration = scope.GetService<IConfiguration>();
            }
        }
        
        public async Task<IUserContext> GetTrustedSubsystemContext()
        {
            const string supervisorApiScopes = "catisupervisor api.catisupervisor.read";
            return await GetTrustedSubsystemContextAsync(supervisorApiScopes);
        }
        
        public async Task<IUserContext> CreateUserContextWithSystemCatiSuperviseResourcesPermission()
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseResources], null, false);
        }

        public Dialer CreateNewDialerData()
        {
            var random = new Random();
            var dialerName = "TestDialer" + random.Next();

            return new Dialer
            {
                Id = random.Next(),
                Name = dialerName,
                WhiteList = ["0.0.0.0/0"],
                DialType = DialType.Landline,
                IsActive = true,
                DialerConfigurationType = DialerConfigurationType.Simulator,
                DialerConnectionParameters = new Dictionary<string, string>
                {
                    { "ServiceAddress", Configuration.GetValue<string>($"IntegrationTests:DialerSettings:PredictiveDialer:ServiceAddress")},
                    { "ServiceEndpoint", Configuration.GetValue<string>($"IntegrationTests:DialerSettings:PredictiveDialer:ServiceEndpoint")},
                    {"AuthorizationKeyForOutgoingRequests", Configuration.GetValue<string>($"IntegrationTests:DialerSettings:PredictiveDialer:AuthorizationKeyForOutgoingRequests")}
                },
                DialerConfigurationParameters = new Dictionary<string, string>
                {
                    {"SupportedPersonModes", "Automatic,Manual,CampaignAssignment"},
                    {"IsReloginNeededOnCampaignChange", "True"},
                    {"IsHangUpSupported", "True"},
                    {"IsPauseOrResumePlaybackSupported", "True"},
                    {"IsToggleAgentListensToPlaybackOrRespondentSupported", "True"},
                    {"IsDynamicExtensionNumberAllowedForLocalAgents", "True"},
                    {"IsDynamicExtensionNumberAllowedForRemoteAgents", "True"},
                }
            };
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IDialers>(BaseUri, false);
            services.AddConfirmitClient<IRecordedInterviews>(BaseUri, false);
        }
    }
}
