using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class SupervisorSettingsManager : ISupervisorSettingsManager
    {
        private readonly ISupervisorSettingsQueries _supervisorSettingsQueries;
        private readonly ILogger<SupervisorSettingsManager> _logger;
        private readonly IUserInfoProvider _userInfoProvider;
        private const int DefaultCompanyId = 0;

        public SupervisorSettingsManager(
            ISupervisorSettingsQueries supervisorSettingsQueries,
            ILogger<SupervisorSettingsManager> logger, IUserInfoProvider userInfoProvider)
        {
            _supervisorSettingsQueries = supervisorSettingsQueries;
            _logger = logger;
            _userInfoProvider = userInfoProvider;
        }

        public async Task<string> GetTableDensity()
        {
            var density = await Get<string>(DefaultCompanyId, SupervisorSettingType.SupervisorTableDensity, _userInfoProvider.UserName);
            return density ?? TableDensity.Normal;
        }

        public async Task<bool> SetTableDensity(string density)
        {
            return await Set(DefaultCompanyId, SupervisorSettingType.SupervisorTableDensity, density, _userInfoProvider.UserName);
        }

        public async Task<bool> SetIsNewStyle(bool isNewStyle)
        {
            return await Set(DefaultCompanyId, SupervisorSettingType.SupervisorIsNewStyle, isNewStyle, _userInfoProvider.UserName);
        }

        public async Task<BvCallManagementViews> GetCallManagementViews()
        {
            var customViews = await Get<BvCallManagementViews>(_userInfoProvider.CompanyId, SupervisorSettingType.CallManagementCustomViews);

            return customViews ?? new BvCallManagementViews { Views = new List<BvCallManagementView>() };
        }

        public async Task AddCallManagementView(BvCallManagementView view)
        {
            var views = await GetCallManagementViews();

            if (views.Views.Any(v => v.Name == view.Name))
                throw new ApiException(HttpStatusCode.BadRequest, ErrorCodes.CallManagementViewAlreadyExists);

            if (string.IsNullOrWhiteSpace(view.Name))
                throw new ApiException(HttpStatusCode.BadRequest, ErrorCodes.CallManagementViewNameIsNotValid);

            if (view.IsDefault)
            {
                foreach (var v in views.Views)
                {
                    v.IsDefault = false;
                }
            }

            views.Views.Add(view);

            await Set(_userInfoProvider.CompanyId, SupervisorSettingType.CallManagementCustomViews, views);
        }

        public async Task UpdateCallManagementView(string viewName, BvCallManagementView view)
        {
            var views = await GetCallManagementViews();
            
            var viewToUpdate = views.Views.SingleOrDefault(v => v.Name == viewName);
            if (viewToUpdate == null)
                throw new ApiException(HttpStatusCode.NotFound, $"View with name = {viewName} not found");

            if (view.Name != viewName && views.Views.Any(v => v.Name == view.Name))
                throw new ApiException(HttpStatusCode.BadRequest, ErrorCodes.CallManagementViewAlreadyExists);

            if (string.IsNullOrWhiteSpace(view.Name))
                throw new ApiException(HttpStatusCode.BadRequest, ErrorCodes.CallManagementViewNameIsNotValid);

            if (view.IsDefault)
            {
                foreach (var v in views.Views)
                {
                    v.IsDefault = false;
                }
            }

            views.Views.Remove(viewToUpdate);
            views.Views.Add(view);

            await Set(_userInfoProvider.CompanyId, SupervisorSettingType.CallManagementCustomViews, views);
        }

        public async Task DeleteCallManagementView(string viewName)
        {
            var views = await GetCallManagementViews();

            var viewToDelete = views.Views.SingleOrDefault(v => v.Name == viewName);
            if (viewToDelete != null)
            {
                views.Views.Remove(viewToDelete);

                await Set(_userInfoProvider.CompanyId, SupervisorSettingType.CallManagementCustomViews, views);
            }
        }

        private async Task<bool> Set<T>(int companyId, string settingType, T settingValue, string userName = null)
        {
            if (settingValue == null)
            {
                return false;
            }

            try
            {
                userName ??= string.Empty;
                var value = JsonConvert.SerializeObject(settingValue);
                await _supervisorSettingsQueries.Write(companyId, settingType, userName, value);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                return false;
            }
        }

        private async Task<T> Get<T>(int companyId, string settingType, string username = null) where T : class
        {
            try
            {
                var setting = await _supervisorSettingsQueries.Read(companyId, settingType, username);
                if (setting != null)
                    return JsonConvert.DeserializeObject<T>(setting.Settings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return null;
        }
    }
}