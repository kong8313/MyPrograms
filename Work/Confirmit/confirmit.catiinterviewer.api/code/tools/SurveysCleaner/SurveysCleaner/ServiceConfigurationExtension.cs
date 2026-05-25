using System;
using Confirmit.Configuration;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.Client.ServiceResolving;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.Identity.Sdk.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SurveysCleaner.Refit;
using SurveysCleaner.Services;

namespace SurveysCleaner
{
    public static class ServiceConfigurationExtension
    {
        public static IServiceCollection AddSurveysCleanerServices(this IServiceCollection serviceCollection)
        {
            var uriResolver = UriResolverFactory.CreateServiceUriResolver("Confirmit.SurveysCleaner").Result;

            serviceCollection.AddSingleton(typeof(IConfirmitServiceUriResolver), uriResolver);

            serviceCollection.AddConfirmitHttpClient<ApiProvider>("Confirmit_Login_Client", new Uri(new IdentityEndpointProvider().Authority));

            serviceCollection.AddSingleton<ISurveysCleaner, SurveysCleaner>();

            return serviceCollection;
        }

    }
}