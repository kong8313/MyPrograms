
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.NetCore.Cati.Framework.Repositories;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.RabbitMQ.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.NetCore.Cati.Framework
{
    public static class CatiFrameworkBootstrapper
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<ActivityLogService>();
            services.AddSingleton<SystemSettingRepository>();
            services.AddSingleton<CompanyRepository>();
            services.AddSingleton<ITimezoneService, TimezoneService>();
            services.AddSingleton<ICallCenterRepository, CallCenterRepository>();
            services.AddSingleton<ITimezoneRepository, TimezoneRepository>();
            services.AddSingleton<IDialerInfoRepository, DialerInfoRepository>();
            services.AddSingleton<DialerInfoService>();

            services.AddSingleton<ICatiMessageBrokerService, CatiMessageBrokerService>();
            services.AddSingleton<ISystemSettingsCache, SystemSettingsCache>();
            services.AddSingleton<ICompanyNameProvider, CompanyNameProvider>();

            CatiMessageBrokerService.Register(services);
        }
    }
}
