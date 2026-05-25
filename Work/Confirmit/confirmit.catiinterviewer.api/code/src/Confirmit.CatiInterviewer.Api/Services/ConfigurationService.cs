using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Confirmit.NetCore.Cati.Framework.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class ConfigurationService : IConfigurationService
    {
        private readonly ISystemSettingsCache _systemSettingsCache;
        private readonly IBreakTypeQueries _breakTypeQueries;
        private readonly ILogger<ConfigurationService> _logger;

        public ConfigurationService(ISystemSettingsCache systemSettingsCache, IBreakTypeQueries breakTypeQueries, ILogger<ConfigurationService> logger)
        {
            _systemSettingsCache = systemSettingsCache;
            _breakTypeQueries = breakTypeQueries;
            _logger = logger;
        }

        public void SetSetting(string name, string value, int companyId)
        {
            _systemSettingsCache.Set(name, value, companyId);
        }

        public void SetClientVersion(AppType appType, string version)
        {
            try
            {
                _systemSettingsCache.SetVersion(appType, version);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not write current version to system settings");
            }
        }

        public async Task<Settings> GetSettings(int companyId)
        {
            return new Settings
            {
                EnableTelephony = _systemSettingsCache.GetWithNoCache("Dialer.DialerType", companyId) != "NoDialler",
                IgnoreDialerIdFromStationId = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Dialer.IgnoreDialerIdFromStationId", companyId)),
                ShowRedialButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.ShowRedialButtonSetting", companyId)),
                EnableCallTransfer = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.BBCC.EnableCallTransfer", companyId)),
                EnableInternalTransfer = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.EnableInternalTransfer", companyId)),
                EnableExternalTransfer = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.EnableExternalTransfer", companyId)),
                EnablePreviousPageToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnablePreviousPageToolbarButton", companyId)),
                EnableNextPageToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableNextPageToolbarButton", companyId)),
                EnableAppointmentToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableAppointmentToolbarButton", companyId)),
                EnableRedoToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableRedoToolbarButton", companyId)),
                EnableFastForwardToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableFastForwardToolbarButton", companyId)),
                EnableRedialToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableRedialToolbarButton", companyId)),
                EnableHangUpToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableHangUpToolbarButton", companyId)),
                EnableInternalCallTransferButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableInternalCallTransferToolbarButton", companyId)),
                EnableExternalCallTransferButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableExternalCallTransferToolbarButton", companyId)),
                EnableLogoutAfterFinishToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableLogoutAfterFinishToolbarButton", companyId)),
                EnableTerminateToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableTerminateToolbarButton", companyId)),
                EnableTakeBreakToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableTakeBreakToolbarButton", companyId)),
                EnableChangeTaskChoiceToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableChangeTaskChoiceToolbarButton", companyId)),
                EnableAppointmentsListToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableAppointmensListToolbarButton", companyId)),
                EnableRefreshToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableRefreshToolbarButton", companyId)),
                EnableLogoutToolbarButton = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableLogoutToolbarButton", companyId)),
                EnableRedialNewNumberRedialDialogAbility = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableRedialNewNumberRedialDialogAbility", companyId)),
                EnableAbilityToCreateAppointmentsOutsideOfThePermittedShiftTimes = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableAbilityToCreateAppointmensOutsideOfThePermittedShiftTimes", companyId)),
                EnableAbilityToCancelDial = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableAbilityToCancelDial", companyId)),
                EnableSoftphoneIntegration = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableSoftphoneIntegration", companyId)),
                EnableLogoutFromErrorAndWaitingScreen = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableLogoutFromErrorAndWaitingScreen", companyId)),
                EnableScriptErrorsLogging = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.BBCC.EnableScriptErrorsLogging", companyId)),
                EnableMessaging = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableMessageFormToolbarButton", companyId)),
                EnableTwoWayMessaging = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableTwoWayMessaging", companyId)),
                NormalConnectionThresholdMs = Convert.ToInt32(_systemSettingsCache.GetWithNoCache("Console.NormalConnectionThresholdMs", companyId)),
                GoodConnectionThresholdMs = Convert.ToInt32(_systemSettingsCache.GetWithNoCache("Console.GoodConnectionThresholdMs", companyId)),
                EnableAppointmentTimeZoneAdjustment = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableAppointmentTimeZoneAdjustment", companyId)),
                BreakTypes = await _breakTypeQueries.GetAllAsync(companyId),
                UseNewDialerApi = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.UseNewDialerApi", companyId, "False")),
                EnableAutomaticScrolling = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnableAutomaticScrolling", companyId, "True")),
                EnforceCatiHostNameForSurveys = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.EnforceCatiHostNameForSurveys", companyId, "False")),
                SendGoNotReadyImmediately = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.SendGoNotReadyImmediately", companyId, "False")),
                ManualDialTypeSelection = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.ManualDialTypeSelection", companyId, "False")),
                EnforceManualSelectionForCellPhonePerson = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.EnforceManualSelectionForCellPhonePerson", companyId, "False")),
                ShowPerfomanceMetrics = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Console.Metrics.EnableInterviewerMetrics", companyId, "False")),
                EnableAgentAssistedDialling = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.EnableAgentAssistedDialling", companyId, "False")),
                EnableTCPA = Convert.ToBoolean(_systemSettingsCache.GetWithNoCache("Toggle.EnableTCPA", companyId, "False")),
            };
        }

        public string GetSetting(string name, int companyId)
        {
            return _systemSettingsCache.Get(name, companyId);
        }

        public string GetSetting(string name, int companyId, string defaultValue)
        {
            return _systemSettingsCache.Get(name, companyId, defaultValue);
        }
        
        public string GetSettingWithNoCache(string name, int companyId)
        {
            return _systemSettingsCache.GetWithNoCache(name, companyId);
        }
    }
}
