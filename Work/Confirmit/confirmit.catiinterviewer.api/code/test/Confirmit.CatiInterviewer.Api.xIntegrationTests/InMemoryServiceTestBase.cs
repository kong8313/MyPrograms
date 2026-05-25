using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests
{
    /// <summary>
    /// Base class for testing against the in-memory web service in a dev environment
    /// </summary>
    public abstract class InMemoryServiceTestBase<T> : IntegrationTestBase<T> where T : InMemoryServiceFixture
    {
        public InMemoryServiceTestBase(ITestOutputHelper helper, T fixture) : base(helper, fixture)
        {
            Fixture.ResetTestServer();
        }

        public TInterface GetRestClient<TInterface>(IServiceScope scope) => Fixture.GetRestClient<TInterface>(scope);
    }
}
