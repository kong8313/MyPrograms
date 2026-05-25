using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.Cati.Agent.xUnitTests.Stubs
{
    internal class StubCompanyNameProvider : ICompanyNameProvider
    {
        public string Name { get; set; } = "TestCompany";
        public string Get(int companyId) => Name;
    }
}
