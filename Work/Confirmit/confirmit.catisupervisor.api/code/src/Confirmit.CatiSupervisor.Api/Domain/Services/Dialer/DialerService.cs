using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using MultimodeSupervisorService;
using Newtonsoft.Json;
using DialType = Confirmit.CatiSupervisor.Api.Common.Enums.DialType;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Dialer
{
    public class DialerService
    {
        private readonly DialersQueries _dialersQueries;
        private readonly ISupervisorService _supervisorService;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;
        private readonly SystemSettingsProvider _systemSettingsProvider;
        private readonly DialerInfoService _dialerInfoService;
        private readonly IConfirmitCompanySettingsProvider _confirmitCompanySettingsProvider;

        public DialerService(DialersQueries dialersQueries,
            ISupervisorService supervisorService,
            IUserInfoProvider userInfoProvider,
            SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher,
            SystemSettingsProvider systemSettingsProvider,
            DialerInfoService dialerInfoService, 
            IConfirmitCompanySettingsProvider confirmitCompanySettingsProvider)
        {
            _dialersQueries = dialersQueries;
            _supervisorService = supervisorService;
            _userInfoProvider = userInfoProvider;
            _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
            _systemSettingsProvider = systemSettingsProvider;
            _dialerInfoService = dialerInfoService;
            _confirmitCompanySettingsProvider = confirmitCompanySettingsProvider;
        }

        public async Task<Models.Api.Dialer> GetDialerAsync(int id)
        {
            var bvDialer = await _dialersQueries.TryGetByIdAsync(id);

            return bvDialer != null
                ? ConvertFromBvDialerToDialer(bvDialer)
                : null;
        }

        public async Task<IEnumerable<Models.Api.Dialer>> GetAllDialersAsync()
        {
            var bvDialersList = await _dialersQueries.GetAllDialers(_userInfoProvider.CompanyId);
            return bvDialersList.Select(ConvertFromBvDialerToDialer);
        }

        public async Task<bool> IsDialerConfigured()
        {
            var bvDialersList = await _dialersQueries.GetAllDialers(_userInfoProvider.CompanyId);
            return bvDialersList.Any();
        }

        public async Task<int> AddDialerAsync(Models.Api.Dialer dialer)
        {
            await InitializeDialerSurveySettingsIfNeeded(dialer.DialerConfigurationType.Value);
            var bvDialer = await _dialersQueries.AddAsync(ConvertFromDialerToBvDialer(dialer));
            _sqlTableUpdatedMessagePublisher.PublishBvDialersUpdated(_userInfoProvider.CompanyId);
            return bvDialer.Id;
        }

        public async Task<bool> UpdateDialerAsync(Models.Api.Dialer dialer)
        {
            var dialerFromDB = await _dialersQueries.TryGetByIdAsync(dialer.Id);

            if (dialerFromDB == null)
            {
                return false;
            }

            var res = await _dialersQueries.UpdateAsync(dialerFromDB, ConvertFromDialerToBvDialer(dialer));
            _sqlTableUpdatedMessagePublisher.PublishBvDialersUpdated(_userInfoProvider.CompanyId);
            return res;
        }

        public Task<bool> DeleteDialerAsync(int id)
        {
            var res = _dialersQueries.DeleteAsync(id);
            _sqlTableUpdatedMessagePublisher.PublishBvDialersUpdated(_userInfoProvider.CompanyId);
            return res;
        }

        public async Task<bool> ChangeDialerAvailabilityAsync(int dialerId, bool needToConnect, bool needToActivate)
        {
            // there are next options for dialer:
            // 1. connect and activate
            // 2. connect only
            // 3. disconnect and deactivate
            // 4. deactivate only
            if (needToConnect)
            {
                if (!await _supervisorService.EnableDialerAsync(dialerId))
                {
                    return false;
                }

                // Give time update cached dialer state in all backend instances
                await Task.Delay(500);

                await _dialersQueries.ChangeDialerAvailabilityAsync(_userInfoProvider.CompanyId, dialerId, needToActivate);
            }
            else
            {
                await _dialersQueries.ChangeDialerAvailabilityAsync(_userInfoProvider.CompanyId, dialerId, false);

                if (!await _supervisorService.DisableDialerAsync(dialerId))
                {
                    return false;
                }
            }
            _sqlTableUpdatedMessagePublisher.PublishBvDialersUpdated(_userInfoProvider.CompanyId);
            
            return true;
        }

        private async Task InitializeDialerSurveySettingsIfNeeded(DialerConfigurationType configurationType)
        {
            var dialers = await _dialersQueries.GetAllDialers(_userInfoProvider.CompanyId);
            if (dialers.Any()) return;

            var dialerType = DiallerType.Generic;
            var settingsTemplatesJson = _systemSettingsProvider.DialerSettingsTemplatesJson;
            var settingsTemplates = JsonConvert.DeserializeObject<DialerConfigurationList>(settingsTemplatesJson);

            var dialerSettings = settingsTemplates.DialerSettingTemplates.FirstOrDefault(x => x.DialerType == dialerType && x.Name.StartsWith(configurationType.ToString(), StringComparison.OrdinalIgnoreCase));
            var dialerSurveySettings = DialerConfigurationConverter.GetDialerSurveyParametersXml(dialerSettings);
            _systemSettingsProvider.DefaultSurveyDialerParameters = dialerSurveySettings;
        }

        private BvDialers ConvertFromDialerToBvDialer(Models.Api.Dialer dialer)
        {
            return new BvDialers {
                Id = dialer.Id,
                Name = dialer.Name,
                TenantId = _userInfoProvider.CompanyId,
                DialerConfigurationTypeId = (int?)dialer.DialerConfigurationType,
                DialTypeId = (byte)dialer.DialType,
                IsActive = dialer.IsActive ?? false,
                WhiteList = string.Join(";", dialer.WhiteList),
                ConnectionParameters =
                    DialerConfigurationConverter.GetDialerConnectionParametersXml(dialer.DialerConnectionParameters),
                ConfigurationParameters =
                    DialerConfigurationConverter.GetDialerConfigurationParametersXml(dialer.DialerConfigurationParameters),
                DialerInterfaceVersion = dialer.DialerInterfaceVersion ?? string.Empty,
                DialerDriver = dialer.DialerDriver ?? string.Empty,
                DialerDriverVersion = dialer.DialerDriverVersion ?? string.Empty
            };
        }

        private static Models.Api.Dialer ConvertFromBvDialerToDialer(BvDialers bvDialer)
        {
            return new Models.Api.Dialer {
                Id = bvDialer.Id,
                Name = bvDialer.Name,
                WhiteList = bvDialer.WhiteList.Split(";", StringSplitOptions.RemoveEmptyEntries),
                DialType = (DialType)bvDialer.DialTypeId,
                IsActive = bvDialer.IsActive,
                IsConnected = bvDialer.DialerOperationalStateNotification,
                DialerConfigurationType = (DialerConfigurationType?)bvDialer.DialerConfigurationTypeId,
                DialerConnectionParameters = DialerConfigurationConverter.GetParams(bvDialer.ConnectionParameters),
                DialerConfigurationParameters = DialerConfigurationConverter.GetParams(bvDialer.ConfigurationParameters),
                DialerInterfaceVersion = bvDialer.DialerInterfaceVersion ?? string.Empty,
                DialerDriver = bvDialer.DialerDriver ?? string.Empty,
                DialerDriverVersion = bvDialer.DialerDriverVersion ?? string.Empty,
            };
        }

        public async Task<DialerCommon.DialerFeatures> GetSupportedFeatures(int companyId, int dialerId)
        {
            var dialerFeatures = await _dialerInfoService.GetSupportedFeatures(companyId, dialerId);
            return dialerFeatures;
        }

        public async Task<DialerCommon.DialerFeatures> GetSupportedFeatures(int companyId)
        {
            var allDialerFeatures = new DialerCommon.DialerFeatures() {
                CustomIvrPipeline = false,
                IsBargingSupported = false,
                IsCoachingSupported = false,
                IsInboundSupported = false,
                IsExternalTransferSupported = false,
                IsInternalTransferSupported = false,
                IsMonitoringMuteSupported = false,
                IsAudioContentDownloadSupported = false,
                IsIVRSupported = false,
                IsSoftphoneSingleSignOnSupported = false
            };

            if (await _confirmitCompanySettingsProvider.CompanyHasCatiAddon(companyId))
            {
                var dialers = await _dialersQueries.GetAllDialers(companyId);
                foreach (var dialer in dialers)
                {
                    var dialerFeatures = await _dialerInfoService.GetSupportedFeatures(companyId, dialer.Id);

                    allDialerFeatures.CustomIvrPipeline |= dialerFeatures.CustomIvrPipeline ?? false;
                    allDialerFeatures.IsBargingSupported |= dialerFeatures.IsBargingSupported ?? false;
                    allDialerFeatures.IsCoachingSupported |= dialerFeatures.IsCoachingSupported ?? false;
                    allDialerFeatures.IsInboundSupported |= dialerFeatures.IsInboundSupported ?? false;
                    allDialerFeatures.IsExternalTransferSupported |= dialerFeatures.IsExternalTransferSupported ?? false;
                    allDialerFeatures.IsInternalTransferSupported |= dialerFeatures.IsInternalTransferSupported ?? false;
                    allDialerFeatures.IsMonitoringMuteSupported |= dialerFeatures.IsMonitoringMuteSupported ?? false;
                    allDialerFeatures.IsAudioContentDownloadSupported |= dialerFeatures.IsAudioContentDownloadSupported ?? false;
                    allDialerFeatures.IsIVRSupported |= dialerFeatures.IsIVRSupported ?? false;
                    allDialerFeatures.IsSoftphoneSingleSignOnSupported |= dialerFeatures.IsSoftphoneSingleSignOnSupported ?? false;
                }
            }

            return allDialerFeatures;
        }
    }
}