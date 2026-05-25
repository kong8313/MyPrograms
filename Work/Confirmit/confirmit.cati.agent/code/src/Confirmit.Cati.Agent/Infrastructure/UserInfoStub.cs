using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.Cati.Agent.Infrastructure
{
    public class UserInfoStub : IUserInfo
    {
        public string UserName => "System";

        public int CompanyId => 0;
    }
}
