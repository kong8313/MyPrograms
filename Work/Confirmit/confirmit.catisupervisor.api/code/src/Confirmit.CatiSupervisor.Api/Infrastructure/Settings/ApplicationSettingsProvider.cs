using Microsoft.Extensions.Configuration;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class ApplicationSettingsProvider
    {
        private readonly IConfiguration _configuration;

        public ApplicationSettingsProvider(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string ServiceVersion => _configuration.GetValue<string>("Confirmit:ServiceVersion");
    }
}
