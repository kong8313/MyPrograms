using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Microsoft.Extensions.Caching.Memory;

namespace Confirmit.NetCore.Cati.Framework.Services
{
    public interface ISystemSettingsCache
    {
        string Get(string name, int companyId);
        string Get(string name, int companyId, string defaultValue);
        void Set(string name, string value, int companyId);
        string GetWithNoCache(string name, int companyId);
        string GetWithNoCache(string name, int companyId, string defaultValue);
        T Get<T>(string name, int companyId, Func<string, T> parser);
        T Get<T>(string name, int companyId, string defaultValue, Func<string, T> parser);
        T GetWithNoCache<T>(string name, int companyId, Func<string, T> parser);
        T GetWithNoCache<T>(string name, int companyId, string defaultValue, Func<string, T> parser);
        T GetWithNoCache<T>(string name, int companyId, T defaultValue);
        T Get<T>(string name, int companyId, T defaultValue);
        void SetVersion(AppType appType, string value);
    }

    public class SystemSettingsCache : ISystemSettingsCache
    {
        private readonly IMemoryCache _cache;
        private readonly SystemSettingRepository _repository;
        private readonly ICatiMessageBrokerService _catiMessageBrokerService;
        private readonly ICompanyNameProvider _companyNameProvider;

        public SystemSettingsCache(
            IMemoryCache cache,
            SystemSettingRepository repository,
            ICatiMessageBrokerService catiMessageBrokerService, 
            ICompanyNameProvider companyNameProvider)
        {
            _cache = cache;
            _repository = repository;
            _catiMessageBrokerService = catiMessageBrokerService;
            _companyNameProvider = companyNameProvider;
        }

        public string Get(string name, int companyId)
        {
            if (IsTestCompany(companyId))//needed for integration tests which work with different system setting values,
                return GetWithNoCache(name, companyId);//otherwise cached system setting value breaks test logic.  

            var cache = _cache.GetOrCreate($"SystemSettingsCache.{companyId}",
                entity => CreateCache(entity, companyId));

            return cache[name];
        }

        public string Get(string name, int companyId, string defaultValue)
        {
            if (IsTestCompany(companyId))//needed for integration tests which work with different system setting values,
                return GetWithNoCache(name, companyId, defaultValue);//otherwise cached system setting value breaks test logic. 

            var cache = _cache.GetOrCreate($"SystemSettingsCache.{companyId}",
                entity => CreateCache(entity, companyId));

            if (cache.TryGetValue(name, out var value))
            {
                return value;
            }

            return defaultValue;
        }

        public void Set(string name, string value, int companyId)
        {
            _repository.SetSystemSettingsForCompany(name, value, companyId);
            _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvSystemSettings");
        }

        public void SetVersion(AppType appType, string value)
        {
            _repository.SetVersion(appType, value);
        }

        [Obsolete("Method is deprecated")]
        public string GetWithNoCache(string name, int companyId)
        {
            var settingForCompany = _repository.GetSingleSettingForCompany(name, companyId);
            if (settingForCompany != null) return settingForCompany.Value;

            return _repository.GetDefaultSetting(name).Value;
        }

        [Obsolete("Method is deprecated")]
        public string GetWithNoCache(string name, int companyId, string defaultValue)
        {
            var settingForCompany = _repository.GetSingleSettingForCompany(name, companyId);
            if (settingForCompany != null) return settingForCompany.Value;

            var settingForDefaultCompany = _repository.GetDefaultSetting(name);
            if (settingForDefaultCompany != null)
                return settingForDefaultCompany.Value;

            return defaultValue;
        }

        [Obsolete("Method is deprecated")]
        public T GetWithNoCache<T>(string name, int companyId, Func<string, T> parser)
        {
            return parser(GetWithNoCache(name, companyId));
        }

        [Obsolete("Method is deprecated")]
        public T GetWithNoCache<T>(string name, int companyId, string defaultValue, Func<string, T> parser)
        {
            return parser(GetWithNoCache(name, companyId, defaultValue));
        }

        [Obsolete("Method is deprecated")]
        public T Get<T>(string name, int companyId, Func<string, T> parser)
        {
            return parser(Get(name, companyId));
        }

        [Obsolete("Method is deprecated")]
        public T Get<T>(string name, int companyId, string defaultValue, Func<string, T> parser)
        {
            return parser(Get(name, companyId, defaultValue));
        }

        public T Get<T>(string name, int companyId, T defaultValue = default(T))
        {
            return Get(name, companyId, defaultValue.ToString()).Convert<T>();
        }
               
        public T GetWithNoCache<T>(string name, int companyId, T defaultValue = default(T))
        {
            var settingForCompany = _repository.GetSingleSettingForCompany(name, companyId);
            if (settingForCompany != null) return settingForCompany.Value.Convert<T>();

            var settingForDefaultCompany = _repository.GetDefaultSetting(name);
            if (settingForDefaultCompany != null)
                return settingForDefaultCompany.Value.Convert<T>();

            return defaultValue;
        }
        
        private Dictionary<string, string> CreateCache(ICacheEntry entry, int companyId)
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);

            var defaultSettings = _repository.GetDefaultSystemSettings().ToDictionary(x => x.SystemName, x => x.Value);
            var settingsForCompany = _repository.GetSystemSettingsForCompany(companyId).ToDictionary(x => x.SystemName, x => x.Value);

            foreach (var setting in settingsForCompany)
            {
                defaultSettings[setting.Key] = setting.Value;
            }

            return defaultSettings;
        }

        private bool IsTestCompany(int companyId)
        {
            var companyName = _companyNameProvider.Get(companyId);

            return companyName.StartsWith("TestCompany");
        }
    }

    public static class ConversionExtensions
    {
        public static object Convert(this object value, Type t)
        {
            Type underlyingType = Nullable.GetUnderlyingType(t);
            if (underlyingType != null && value == null)
            {
                return null;
            }
            Type basetype = underlyingType == null ? t : underlyingType;
            return System.Convert.ChangeType(value, basetype);
        }

        public static T Convert<T>(this object value)
        {
            return (T)value.Convert(typeof(T));
        }
    }
}
