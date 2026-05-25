using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    internal class MemorySystemSettingsCache : ISystemSettingsCache
    {
        private readonly TestContext _context;

        private readonly Dictionary<string, object> SystemSettings = new Dictionary<string, object> {
            { "Dialer.DialerType", "NoDialler" },

            { "Dialer.IgnoreDialerIdFromStationId", "False" },

            { "Console.ShowRedialButtonSetting", false },

            { "Toggle.BBCC.EnableCallTransfer", true },

            { "Toggle.EnableInternalTransfer", true },

            { "Toggle.EnableExternalTransfer", true },

            { "Console.EnablePreviousPageToolbarButton", true },

            { "Console.EnableNextPageToolbarButton", true },

            { "Console.EnableAppointmentToolbarButton", true },

            { "Console.EnableRedoToolbarButton", true },

            { "Console.EnableFastForwardToolbarButton", true },

            { "Console.EnableRedialToolbarButton", true },

            { "Console.EnableInternalCallTransferToolbarButton", true },

            { "Console.EnableExternalCallTransferToolbarButton", true },

            { "Console.EnableHangUpToolbarButton", true },

            { "Console.EnableLogoutAfterFinishToolbarButton", true },

            { "Console.EnableTerminateToolbarButton", true },

            { "Console.EnableTakeBreakToolbarButton", true },

            { "Console.EnableChangeTaskChoiceToolbarButton", true },

            { "Console.EnableAppointmensListToolbarButton", true },

            { "Console.EnableRefreshToolbarButton", true },

            { "Console.EnableLogoutToolbarButton", true },

            { "Console.EnableRedialNewNumberRedialDialogAbility", true },

            { "Console.EnableMessageFormToolbarButton", true },

            { "Console.EnableTwoWayMessaging", true },

            { "Console.EnableAbilityToCreateAppointmensOutsideOfThePermittedShiftTimes", true },

            { "Console.EnableAbilityToCancelDial", false },

            { "Console.EnableLogoutFromErrorAndWaitingScreen", false },

            { "Console.NormalConnectionThresholdMs", 1000 },

            { "Console.GoodConnectionThresholdMs", 300 },

            { "InterviewerPassword.ExpirationPeriodInDays", 30 },

            { "AccountLocking.MaxFailedLoginAttempts", 3 },

            { "InterviewerPassword.IsExpirationEnabled", false },

            { "AccountLocking.Enabled", true },

            { "Toggle.BBCC.EnableScriptErrorsLogging", true },

            { "InterviewerPassword.IsComplexPasswordEnforced", false },

            { "InterviewerPassword.IsMinimumPasswordLengthEnforced", false },

            { "InterviewerPassword.IsResetToSamePasswordEnabled", false },

            { "InterviewerPassword.MinimumPasswordLength", 6 },

            { "FCD.BehaviorType", 0 },

            { "QuotaClustering.Enabled", false },

            { "Console.CompanyLogoUrl", "ConfirmitCompanyLogoUrl" },

            { "Console.EnableSoftphoneIntegration", true },

            { "Console.BBCC.OptimisticConcurrency", true },

            { "Console.EnableAppointmentTimeZoneAdjustment", true },
            
            { "Toggle.UseNewDialerApi", true },

            { "Console.EnableAutomaticScrolling", true },
            { "Ivr.Beep", false },
            { "Ivr.DtmfTerm", false },
            { "Ivr.FinalSilence", 10},
            { "Ivr.MaxTime", 20},
            { "Ivr.TermChar", "#"},
            { "Ivr.RecordType", "audio/x-wav"},
            { "Ivr.TransferTimeout", "0.00:00:30"}
        };

        public MemorySystemSettingsCache(TestContext context)
        {
            _context = context;

            if (_context.Dialers.Count > 0)
            {
                SystemSettings["Dialer.DialerType"] = "Generic";
            }
        }

        public string Get(string name, int companyId)
        {
            var result = _context.SystemSettings.TryGetValue(name, out var overridenValue);
            return Convert.ToString(result ? overridenValue : SystemSettings[name]);
        }

        public void Set(string name, string value, int companyId)
        {
            throw new NotImplementedException();
        }

        public T Get<T>(string name, int companyId, Func<string, T> parser)
        {
            return parser(Get(name, companyId));
        }

        public string GetWithNoCache(string name, int companyId)
        {
            return Get(name, companyId);
        }

        public T GetWithNoCache<T>(string name, int companyId, Func<string, T> parser)
        {
            return Get(name, companyId, parser);
        }

        public T Get<T>(string name, int companyId, T defaultValue)
        {
            throw new NotImplementedException();
        }

        public void SetVersion(AppType appType, string value)
        {
            throw new NotImplementedException();
        }

        public string Get(string name, int companyId, string defaultValue)
        {
            var result = _context.SystemSettings.TryGetValue(name, out var overridenValue);
            if (result)
                return Convert.ToString(overridenValue);

            if (SystemSettings.ContainsKey(name))
                return Convert.ToString(SystemSettings[name]);

            return defaultValue;
        }

        public string GetWithNoCache(string name, int companyId, string defaultValue)
        {
            var result = _context.SystemSettings.TryGetValue(name, out var overridenValue);
            if (result)
                return Convert.ToString(overridenValue);

            if (SystemSettings.ContainsKey(name))
                return Convert.ToString(SystemSettings[name]);

            return defaultValue;
        }

        public T Get<T>(string name, int companyId, string defaultValue, Func<string, T> parser)
        {
            throw new NotImplementedException();
        }

        public T GetWithNoCache<T>(string name, int companyId, string defaultValue, Func<string, T> parser)
        {
            throw new NotImplementedException();
        }

        public T GetWithNoCache<T>(string name, int companyId, T defaultValue)
        {
            throw new NotImplementedException();
        }
    }
}