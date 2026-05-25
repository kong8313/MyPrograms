using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SurveysCleaner;

namespace SurveysCleanerApplication
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var serviceProvider = await BuildServiceProvider();
            var surveysCleaner = serviceProvider.GetService<ISurveysCleaner>();

            using (serviceProvider.CreateScope())
            {
                await surveysCleaner.DeleteCatiTestSurveys();
            }
        }

        public static async Task<ServiceProvider> BuildServiceProvider()
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", true, true)
                .Build();

            IServiceCollection serviceCollection = new ServiceCollection();
            serviceCollection.AddSingleton(config);
            serviceCollection.AddConfirmitClientServices();
            serviceCollection.AddSurveysCleanerServices();
            serviceCollection.AddLogging(x=>x.AddConsole());
            return serviceCollection.BuildServiceProvider(true);
        }
    }
}
