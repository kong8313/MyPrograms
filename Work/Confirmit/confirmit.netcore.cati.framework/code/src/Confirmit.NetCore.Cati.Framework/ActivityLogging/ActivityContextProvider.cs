using System;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging
{
    public class ActivityContextProvider
    {
        private readonly IUserInfo _userInfo;

        public ActivityContextProvider(IUserInfo userInfo)
        {
            _userInfo = userInfo;
        }

        public ActivityContext Get()
        {
            return new ActivityContext
            {
                CompanyId = _userInfo.CompanyId,
                ServerName = Environment.MachineName,
                UserName = _userInfo.UserName
            };
        }
    }
}