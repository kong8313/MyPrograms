using Confirmit.NetCore.IntegrationTestFramework;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

public class CatiNamingConvention(string companyName) : NamingConvention
{
    public override string CompanyName { get; } = companyName;
}