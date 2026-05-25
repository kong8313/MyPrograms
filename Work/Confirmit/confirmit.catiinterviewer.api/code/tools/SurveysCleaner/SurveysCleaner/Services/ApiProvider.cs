using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Configuration;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.Identity.Sdk.Configuration;
using Confirmit.NetCore.IntegrationTestFramework.Authentication.Support;
using Confirmit.NetCore.IntegrationTestFramework.Authentication.TestContext;
using IdentityModel.Client;
using Refit;
using SurveysCleaner.Refit;

namespace SurveysCleaner.Services
{
    public class ApiProvider
    {
        public HttpClient Client { get; }
        private readonly IConfirmitServiceUriResolver _confirmitServiceUriResolver;

        public ApiProvider(HttpClient client,
            IConfirmitServiceUriResolver confirmitServiceUriResolver)
        {
            Client = client;
            _confirmitServiceUriResolver = confirmitServiceUriResolver;
        }


        public IConfirmitRestApiClient GetAuthenticatedRestApiClient(string authToken)
        {
            return RestService.For<IConfirmitRestApiClient>(
                new HttpClient(new AuthenticatedHttpClientHandler(authToken, null))
                { BaseAddress = _confirmitServiceUriResolver.GetServiceUri("metadata") });
        }

        public ICatiSupervisorClient GetAuthenticatedSupervisorApiClient(string authToken, int companyId)
        {
            var multimodeWebServiceUrl = new Uri(ConfirmitConfiguration.GetStringValue("MultimodeWebServiceURL", string.Empty));
            var authority = multimodeWebServiceUrl.GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
            var supervisorApiAddress = new Uri(authority + "/api/catisupervisor");

            return RestService.For<ICatiSupervisorClient>(
                new HttpClient(new AuthenticatedHttpClientHandler(authToken, companyId))
                { BaseAddress = supervisorApiAddress });
        }

        public async Task<string> GetAdminToken()
        {
            const string scopes = "openid profile offline_access read api.projects.read api.projects.write catisupervisor";

            using (var testClient = await TestClient.StartAsync(IdpConstants.Flows.ResourceOwner, scopes,
                tokenType: IdpConstants.AccessTokenType.Reference))
            using (var testSecrets = await TestSecret.StartAsync(testClient.ClientName))
            {
                var dictionary = new Dictionary<string, string>
                {
                    {
                        "acr_values", "tenant:cf"
                    },
                    {
                        "scope",
                        scopes
                    }
                };
                var result = await Client.RequestPasswordTokenAsync(new PasswordTokenRequest
                {
                    Address = new IdentityEndpointProvider().TokenEndpoint.AbsoluteUri,
                    ClientId = testClient.ClientName,
                    ClientSecret = testSecrets.Secret,
                    Parameters = dictionary,
                    AuthorizationHeaderStyle = BasicAuthenticationHeaderStyle.Rfc2617,
                    ClientCredentialStyle = ClientCredentialStyle.AuthorizationHeader,
                    UserName = "administrator",
                    Password = "administrator"
                }, CancellationToken.None);

                return result.AccessToken;
            }
        }
    }
}
