using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.Settings;

public class CallManagementSettingsProvider
{
    private readonly ISystemSettingsCache _systemSettingsCache;

    public CallManagementSettingsProvider(ISystemSettingsCache systemSettingsCache)
    {
        _systemSettingsCache = systemSettingsCache;
    }

    public int MaximumConfirmitVariables(int companyId)
    {
        return _systemSettingsCache.Get("CallManagement.MaximumConfirmitVariables", companyId, int.Parse);
    }

}