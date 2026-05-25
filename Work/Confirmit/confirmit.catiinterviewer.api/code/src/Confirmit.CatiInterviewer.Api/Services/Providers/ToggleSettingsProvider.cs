using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services.Providers;

public class ToggleSettingsProvider : IToggleSettingsProvider
{
    private readonly IConfigurationService _configurationService;

    public ToggleSettingsProvider(IConfigurationService configurationService)
    {
        _configurationService = configurationService;
    }

    public bool GetReadInterviewLanguageDirectly(int companyId)
    {
        var result = _configurationService.GetSetting("Toggle.ReadInterviewLanguageDirectly", companyId, "True");
        return Convert.ToBoolean(result);
    }

    public bool GetUseNewDialerApiEnabled(int companyId)
    {
        var result = _configurationService.GetSetting("Toggle.UseNewDialerApi", companyId, "False");
        return Convert.ToBoolean(result);
    }

    public bool GetEnforceCatiHostNameForSurveys(int companyId)
    {
        var result = _configurationService.GetSetting("Toggle.EnforceCatiHostNameForSurveys", companyId, "False");
        return Convert.ToBoolean(result);
    }

    public bool IsIvrEnabled(int companyId)
    {
        return Convert.ToBoolean(_configurationService.GetSetting("Toggle.EnableIVR", companyId, "False"));
    }
    
    public bool IvrThread(int companyId)
    {
        return Convert.ToBoolean(_configurationService.GetSetting("Toggle.CatiAgent.IvrThread", companyId, "False"));
    }
    
    public bool BvSvyScheduleDeadlockReduction(int companyId)
    {
        return Convert.ToBoolean(_configurationService.GetSetting("Toggle.BvSvyScheduleDeadlockReduction", companyId, "False"));
    }

    public bool SendConsoleStateInRmqPayload(int companyId)
    {
        return Convert.ToBoolean(_configurationService.GetSetting("Toggle.SendConsoleStateInRmqPayload", companyId, "False"));
    }
}