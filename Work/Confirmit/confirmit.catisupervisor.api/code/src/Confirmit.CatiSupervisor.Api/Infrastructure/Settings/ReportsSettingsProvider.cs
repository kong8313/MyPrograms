using System;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings
{
    public class ReportsSettingsProvider
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IUserInfoProvider _userInfoProvider;

        public ReportsSettingsProvider(ISystemSettingsCache systemSettingsCache, IUserInfoProvider userInfoProvider)
        {
            _systemSettingsCache = systemSettingsCache;
            _userInfoProvider = userInfoProvider;
        }

        public int ScheduledInterviewerProductivityReportTemplateId => _systemSettingsCache.GetWithNoCache(
            "Reports.ScheduledInterviewerProductivityReportTemplateId", _userInfoProvider.CompanyId, Convert.ToInt32);
    }
}