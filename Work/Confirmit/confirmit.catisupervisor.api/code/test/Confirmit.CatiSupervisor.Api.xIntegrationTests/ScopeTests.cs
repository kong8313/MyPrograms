//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Net;
using System.Threading.Tasks;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Authentication.Support;
using Confirmit.NetCore.IntegrationTestFramework.Identity.DisposableClient;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests
{
    //DO NOT DELETE
    public partial class ScopeTests : IntegrationTestBase<FixtureImp>, IClassFixture<FixtureImp>
    {

        public ScopeTests(FixtureImp fixture, ITestOutputHelper outputHelper) : base(outputHelper, fixture)
        {
        }

        //These tests will validate that the introspection middleware works as intended for this Api
        [Theory]
        [InlineData(IdpConstants.AccessTokenType.Jwt)]
        [InlineData(IdpConstants.AccessTokenType.Reference)]
        public async Task ValidScope_Ok(IdpConstants.AccessTokenType tokenType)
        {
            using var scope = Fixture.CreateScope();

            var identityDisposableClient = scope.ServiceProvider.GetRequiredService<IConfirmitIdentityDisposableClient>();
            var confirmitTokenService = scope.ServiceProvider.GetRequiredService<IConfirmitTokenService>();
            var apiClient = scope.ServiceProvider.GetRequiredService<IHealthz>();

            var token = await GetToken(identityDisposableClient, IntrospectionScope, tokenType);
            Assert.False(string.IsNullOrEmpty(token), "Could not get access token. Please check setup of the introspection scope for your application in appsettings.json and the Identity database");

            confirmitTokenService.SetToken(token);
            var scopeResponse = await apiClient.GetScope();
            Assert.True(HttpStatusCode.OK == scopeResponse.StatusCode, $"Expected status code: '{HttpStatusCode.OK}', but got '{scopeResponse.StatusCode}'. Please register the introspection scope for your application in the Identity database");
        }

        [Theory]
        [InlineData(IdpConstants.AccessTokenType.Jwt)]
        [InlineData(IdpConstants.AccessTokenType.Reference)]
        public async Task InvalidScope_Unauthorized(IdpConstants.AccessTokenType tokenType)
        {
            using var scope = Fixture.CreateScope();

            var identityDisposableClient = scope.ServiceProvider.GetRequiredService<IConfirmitIdentityDisposableClient>();
            var confirmitTokenService = scope.ServiceProvider.GetRequiredService<IConfirmitTokenService>();
            var apiClient = scope.ServiceProvider.GetRequiredService<IHealthz>();

            var token = await GetToken(identityDisposableClient, "dummy-scope-do-not-change", tokenType);
            confirmitTokenService.SetToken(token);
            var scopeResponse = await apiClient.GetScope();
            Assert.True(HttpStatusCode.Unauthorized == scopeResponse.StatusCode, $"Expected status code: '{HttpStatusCode.Unauthorized}', but got '{scopeResponse.StatusCode}'.");
        }

        private static async Task<string> GetToken(IConfirmitIdentityDisposableClient identityDisposableClient, string introspectionScope, IdpConstants.AccessTokenType tokenType)
        {
            try
            {
                return await identityDisposableClient.LoginAsAdministratorAsync(tokenType, introspectionScope);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}