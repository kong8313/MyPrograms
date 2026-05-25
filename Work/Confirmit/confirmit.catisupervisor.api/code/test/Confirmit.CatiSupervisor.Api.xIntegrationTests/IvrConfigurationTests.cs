using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder;
using Confirmit.NetCore.IntegrationTestFramework;
using DialerCommon;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests;

[Collection(TestCollections.DialerSpecificTests)]
public class IvrConfigurationTests : IntegrationTestBase<IvrConfigurationFixture>, IClassFixture<IvrConfigurationFixture>
{
    private readonly DialerQueries _dialerQueries = new DialerQueries();

    public IvrConfigurationTests(ITestOutputHelper outputHelper, IvrConfigurationFixture fixture) : base(outputHelper, fixture)
    {
    }


    [Fact]
    public async Task UserScope_GetCustomIvrEnabled_Forbidden()
    {
        using (Fixture.CreateScope(Fixture.User))
        {
            var result = await Fixture.ConfigurationService.IsCustomIvrEnabled(Fixture.TestCompanyId);
            Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
        }
    }

    [Fact]
    public async Task InvalidCompanyId_GetCustomIvrEnabled_FalseExpected()
    {
        var userContext = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(userContext))
        {
            var result = await Fixture.ConfigurationService.IsCustomIvrEnabled(-1);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.False(result.Content);
        }
    }

    [Theory]
    [InlineData(false, false, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(false, true, false, false)]
    [InlineData(false, true, true, false)]
    [InlineData(true, false, false, false)]
    [InlineData(true, false, true, false)]
    [InlineData(true, true, false, false)]
    [InlineData(true, true, true, true)]
    public async Task SetSystemSettings_GetCustomIvrEnabled_OkExpected(bool enableIVR, bool ivrThread, bool customIvrPipeline, bool response)
    {
        var context = await new TestData {
            Company = Fixture.GetCompanyWithDialer(),
            Dialers = [new Dialer { Tag = "D1", IsConnected = false, IsActive = false }],
            SystemSettings = new Dictionary<string, object>() {
                { "Toggle.EnableIVR", enableIVR },
                { "Toggle.CatiAgent.IvrThread", ivrThread }
            }
        }.CreateAsync(Fixture);
        var companyId = context.Company.Id;
        var dialerId = context.Dialers["D1"].Id;
        await _dialerQueries.UpdateSupportedFeatures(companyId, dialerId, new DialerFeatures() {
            CustomIvrPipeline = customIvrPipeline
        });

        var userContext = await Fixture.GetSupervisorApiReadContext();
        using (Fixture.CreateScope(userContext))
        {
            var result = await Fixture.ConfigurationService.IsCustomIvrEnabled(companyId);
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);
            Assert.Equal(response, result.Content);
        }
    }
}