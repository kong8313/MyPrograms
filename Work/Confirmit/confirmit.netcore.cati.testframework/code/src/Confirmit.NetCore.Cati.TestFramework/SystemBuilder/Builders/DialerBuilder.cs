using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.Configuration;
using Dialer = Confirmit.NetCore.Cati.TestFramework.Data.Dialer;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders
{
    public class DialerBuilder : BaseObjectBuilder<Dialer>
    {
        public DialerBuilder(TestBuilder builder, TestContext context, Dialer data) : base(builder, context, data)
        {
        }

        public override async Task CreateAsync()
        {
            var configuration = Builder.Scope.GetService<IConfiguration>();

            CheckAndInitData(configuration);

            await AddDialer(configuration);

            await ActivateDialer();

            Context.Dialers.TryAdd(Data.Tag, new DialerRef(Data.Id, Data));
        }

        private async Task AddDialer(IConfiguration configuration)
        {
            var response = await Builder.SupervisorApi.AddDialer(ConvertFromTestDialerModelToRefitDialerModel(Data, configuration));
            if (!response.IsSuccessStatusCode)
                throw new Exception("Dialer creation failed " + await response?.Content?.ReadAsStringAsync());
        }
        
        private async Task ActivateDialer()
        {
            var stopWatch = Stopwatch.StartNew();
            
            HttpResponseMessage response = null;
            
            while (stopWatch.Elapsed < TimeSpan.FromMinutes(1))
            {
                await Task.Delay(TimeSpan.FromSeconds(1));
                response = await Builder.SupervisorApi.ChangeDialerAvailability(Data.Id, Data.IsConnected, Data.IsActive);

                if (response.IsSuccessStatusCode)
                    return;
            }

            throw new Exception("Dialer activation failed " + await response?.Content?.ReadAsStringAsync());
        }

        public override async Task SetupAsync()
        {
            if (Data.DdiNumbers != null)
            {
                var dialer = Context.Dialers[Data.Tag];

                foreach (var ddiNumber in Data.DdiNumbers)
                {
                    var survey = Context.Surveys[ddiNumber.Survey];
                    await Builder.SupervisorApi.AddDialerDdiNumber(new DdiNumber()
                    {
                        DialerId = dialer.Id,
                        SurveyId = survey.SurveyId,
                        TelephoneNumber = ddiNumber.Number
                    });

                }
            }


        }

        private void CheckAndInitData(IConfiguration configuration)
        {
            var section = configuration.GetSection($"IntegrationTests:DialerSettings:{Data.Name}");
            if (section == null)
                throw new Exception($"Can't found a configuration for Dialer(Tag='{Data.Tag}', Name='{Data.Name}'");
        }

        private static Refit.Model.Dialer ConvertFromTestDialerModelToRefitDialerModel(Dialer testDialerModel, IConfiguration configuration)
        {
            DialerDialType dialerType;
            var err = $"Unknown DialType: {testDialerModel.DialType}";

            switch (testDialerModel.DialType)
            {
                case DialType.Automatic:
                    dialerType = DialerDialType.Landline;
                    break;
                case DialType.Manual:
                    dialerType = DialerDialType.Cellphone;
                    break;
                case DialType.Assisted:
                    dialerType = DialerDialType.Assisted;
                    break;
                case DialType def:
                    throw new Exception($"Unknown DialType: {def}");
            }

            return new Refit.Model.Dialer()
            {
                Id = testDialerModel.Id,
                Name = testDialerModel.Name,
                WhiteList = new[] { "0.0.0.0/0" },
                DialType = dialerType,
                DialerConfigurationType = testDialerModel.DialerConfigurationType,
                DialerConnectionParameters = new Dictionary<string, string>
                {
                    { "ServiceAddress", configuration.GetValue<string>($"IntegrationTests:DialerSettings:{testDialerModel.Name}:ServiceAddress")},
                    { "ServiceEndpoint", configuration.GetValue<string>($"IntegrationTests:DialerSettings:{testDialerModel.Name}:ServiceEndpoint")},
                    {"AuthorizationKeyForOutgoingRequests", configuration.GetValue<string>($"IntegrationTests:DialerSettings:{testDialerModel.Name}:AuthorizationKeyForOutgoingRequests")}
                },
                DialerConfigurationParameters = new Dictionary<string, string>
                {
                    {"SupportedPersonModes", testDialerModel.SupportedPersonModes },
                    {"IsReloginNeededOnCampaignChange", testDialerModel.IsReloginNeededOnCampaignChange.ToString() },
                    {"IsHangUpSupported", testDialerModel.IsHangUpSupported.ToString() },
                    {"IsPauseOrResumePlaybackSupported", testDialerModel.IsPauseOrResumePlaybackSupported.ToString() },
                    {"IsToggleAgentListensToPlaybackOrRespondentSupported", testDialerModel.IsToggleAgentListensToPlaybackOrRespondentSupported.ToString() },
                    {"IsDynamicExtensionNumberAllowedForLocalAgents", testDialerModel.IsDynamicExtensionNumberAllowedForLocalAgents.ToString() },
                    {"IsDynamicExtensionNumberAllowedForRemoteAgents", testDialerModel.IsDynamicExtensionNumberAllowedForRemoteAgents.ToString() },
                }
            };
        }
    }
}
