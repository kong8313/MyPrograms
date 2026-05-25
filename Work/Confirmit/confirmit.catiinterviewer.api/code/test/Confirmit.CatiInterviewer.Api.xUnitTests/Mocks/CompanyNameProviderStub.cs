using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

public class CompanyNameProviderStub : ICompanyNameProvider
{
    public string Get(int companyId)
    {
        return "";
    }
}