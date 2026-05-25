using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class SupervisorsFixtureSsSpecific : SupervisorsFixture
    {
        protected override CatiTestCompany TestCompany => CatiTestCompany.WithSystemSettings;
    }
}
