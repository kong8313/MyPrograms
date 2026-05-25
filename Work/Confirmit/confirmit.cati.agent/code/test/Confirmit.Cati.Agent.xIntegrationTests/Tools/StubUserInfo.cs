using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.xIntegrationTests.Tools;

public class StubUserInfo : IUserInfo
{
    public string UserName { get; set;  }
    public int CompanyId { get; set;  }

    public StubUserInfo()
    {
        UserName = string.Empty;
        CompanyId = 0;
    }

    public StubUserInfo(string userName, int companyId)
    {
        UserName = userName;
        CompanyId = companyId;
    }
}