using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class DialerConfigurationParameters
{
    public bool IsDynamicExtensionNumberAllowed(bool isLocal)
    {
        return isLocal ? _isDynamicExtensionNumberAllowedForLocalAgents : _isDynamicExtensionNumberAllowedForRemoteAgents;
    }

    public bool IsPersonModeSupported(TaskChoiceMode mode)
    {
        return _supportedPersonModes.Contains(mode);
    }

    public bool IsReloginNeededOnCampaignChange { get; private set; }
    public bool IsHangUpSupported { get; private set; }
    public bool IsPauseOrResumePlaybackSupported { get; private set; }
    public bool IsToggleAgentListensToPlaybackOrRespondentSupported { get; private set; }

    private readonly List<TaskChoiceMode> _supportedPersonModes = new List<TaskChoiceMode>();
    private readonly bool _isDynamicExtensionNumberAllowedForLocalAgents;
    private readonly bool _isDynamicExtensionNumberAllowedForRemoteAgents;

    public DialerConfigurationParameters(
        string supportedPersonModes, bool isDynamicExtensionNumberAllowedForLocalAgents, bool isDynamicExtensionNumberAllowedForRemoteAgents,
        bool isToggleAgentListensToPlaybackOrRespondentSupported, bool isPauseOrResumePlaybackSupported, bool isHangUpSupported, bool isReloginNeededOnCampaignChange)
    {
        _isDynamicExtensionNumberAllowedForLocalAgents = isDynamicExtensionNumberAllowedForLocalAgents;
        _isDynamicExtensionNumberAllowedForRemoteAgents = isDynamicExtensionNumberAllowedForRemoteAgents;
        IsToggleAgentListensToPlaybackOrRespondentSupported = isToggleAgentListensToPlaybackOrRespondentSupported;
        IsPauseOrResumePlaybackSupported = isPauseOrResumePlaybackSupported;
        IsHangUpSupported = isHangUpSupported;
        IsReloginNeededOnCampaignChange = isReloginNeededOnCampaignChange;

        if (string.IsNullOrEmpty(supportedPersonModes))
            throw new ArgumentException("SupportedPersonModes is not specified");
        
        foreach (var mode in supportedPersonModes.Split([',']))
        {
            if (Enum.TryParse<AgentTaskChoiceMode>(mode, true, out var res))
                _supportedPersonModes.Add((TaskChoiceMode)res);
            else
                throw new ArgumentException("Invalid SupportedPersonMode specified");
        }
    }

    public DialerConfigurationParameters()
    {
    }
}