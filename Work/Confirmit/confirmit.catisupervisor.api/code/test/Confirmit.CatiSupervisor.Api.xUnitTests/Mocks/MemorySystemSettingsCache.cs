using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Confirmit.NetCore.Cati.Framework.Services;
using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.xUnitTests.Mocks
{
    public class MemorySystemSettingsCache : ISystemSettingsCache
    {
        private Dictionary<string, string> _settings = new Dictionary<string, string>()
        {
            { "Alerting.NoCalls.IsAlertEnabled", "True" },
            { "Alerting.NoCalls.NotificationFrequency", "0.00:05:00" },
            { "Alerting.NoCalls.NumberOfInterviewers", "2" },
            { "Alerting.NoCalls.NumberOfMinutes", "5" },
            { "Alerting.NoCalls.ExcludedInterviewerGroups", "" },

            { "Alerting.SelectingState.IsAlertEnabled", "True" },
            { "Alerting.SelectingState.NotificationFrequency", "0.00:05:00" },
            { "Alerting.SelectingState.NumberOfInterviewers", "2" },
            { "Alerting.SelectingState.NumberOfMinutes", "5" },
            { "Alerting.SelectingState.ExcludedInterviewerGroups", "" },

            { "Alerting.WaitingState.IsAlertEnabled", "True" },
            { "Alerting.WaitingState.NotificationFrequency", "0.00:05:00" },
            { "Alerting.WaitingState.NumberOfInterviewers", "2" },
            { "Alerting.WaitingState.NumberOfMinutes", "5" },
            { "Alerting.WaitingState.ExcludedInterviewerGroups", "" },

            { "Alerting.SchedulingErrors.IsAlertEnabled", "True" },
            { "Alerting.SchedulingErrors.NotificationFrequency", "0.00:05:00" },
            { "Alerting.SchedulingErrors.NumberOfErrors", "2" },
            { "Alerting.SchedulingErrors.TimePeriod", "0.00:05:00" },
        };
        public string Get(string name, int companyId)
        {
            return _settings[name];
        }

        public string Get(string name, int companyId, string defaultValue)
        {
            return _settings[name] ?? defaultValue;
        }

        public T Get<T>(string name, int companyId, Func<string, T> parser)
        {
            return parser(Get(name, companyId));
        }

        public T Get<T>(string name, int companyId, string defaultValue, Func<string, T> parser)
        {
            throw new NotImplementedException();
        }

        public string GetWithNoCache(string name, int companyId)
        {
            throw new NotImplementedException();
        }

        public string GetWithNoCache(string name, int companyId, string defaultValue)
        {
            throw new NotImplementedException();
        }

        public T GetWithNoCache<T>(string name, int companyId, Func<string, T> parser)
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

        public T Get<T>(string name, int companyId, T defaultValue)
        {
            throw new NotImplementedException();
        }

        public void Set(string name, string value, int companyId)
        {
            _settings[name] = value;
        }

        public void SetVersion(AppType appType, string value)
        {
            throw new NotImplementedException();
        }
    }
}
