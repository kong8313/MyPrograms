using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Configuration;
using Confirmit.Configuration.Bootstrap;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Microsoft.AspNetCore.Http;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class ConfigurationProvider : IConfigurationProvider
    {
        private readonly ToggleSettingsProvider _toggleSettingsProvider;
        private readonly IConfirmitCompanySettingsProvider _confirmitCompanySettingsProvider;
        private readonly ICompaniesProvider _companiesProvider;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly ISupervisorSettingsManager _supervisorSettingsManager;
        private readonly SystemSettingsProvider _systemSettingsProvider;
        private readonly DialerService _dialerService;
        private readonly IUserInfoProvider _userInfoProvider;

        public ConfigurationProvider(
            ToggleSettingsProvider toggleSettingsProvider,
            IConfirmitCompanySettingsProvider confirmitCompanySettingsProvider,
            ICompaniesProvider companiesProvider,
            ICallCentersProvider callCentersProvider,
            ISupervisorSettingsManager supervisorSettingsManager,
            SystemSettingsProvider systemSettingsProvider,
            DialerService dialerService, IUserInfoProvider userInfoProvider)
        {
            _toggleSettingsProvider = toggleSettingsProvider;
            _confirmitCompanySettingsProvider = confirmitCompanySettingsProvider;
            _companiesProvider = companiesProvider;
            _callCentersProvider = callCentersProvider;
            _supervisorSettingsManager = supervisorSettingsManager;
            _systemSettingsProvider = systemSettingsProvider;
            _dialerService = dialerService;
            _userInfoProvider = userInfoProvider;
        }

        public async Task<Configuration> GetConfiguration(List<string> roles)
        {
            var isSystemProjectAdministrate = roles.Contains(SystemPermissions.SystemProjectAdministrate);
            var isProsUser = roles.Contains(SystemPermissions.SystemCatiSupervisorAdmin) || roles.Contains(SystemPermissions.AccountRead);
            var isCatiAdministrator = roles.Contains(SystemPermissions.SystemCatiAdministrate) || isProsUser;
            bool isSwitchCompanyAvailable;
            bool hidePii = await _callCentersProvider.HidePii();
            bool hasAccessToPiiData = _userInfoProvider.HasAccessToPiiData;

            if (roles.Contains(SystemPermissions.SystemAdministrate))
            {
                isProsUser = isCatiAdministrator = isSystemProjectAdministrate = true;
                isSwitchCompanyAvailable = true;
            }
            else
            {
                var companies = _companiesProvider.GetCompaniesWithCatiAddon();
                isSwitchCompanyAvailable = await companies.Take(2).CountAsync() > 1;
            }

            var isCAorSPA = isCatiAdministrator || isSystemProjectAdministrate;

            var result = new Configuration {
                HasAccess = await _confirmitCompanySettingsProvider.CompanyHasCatiAddon(_userInfoProvider.CompanyId)
            };

            if (!result.HasAccess)
            {
                return result;
            }

            if (isSwitchCompanyAvailable)
            {
                result.Modules.Add("switchCompanyAvailable"); // use admin_switchCompany in client and remove this one
                result.Modules.Add("admin_switchCompany");
            }

            if (isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseSurveys))
            {
                result.Modules.Add("surveyManagement"); // use surveys in client and remove this one
                result.Modules.Add("surveys");
            }

            if (isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseInterviewers))
            {
                result.Modules.Add("interviewerManagement"); // use interviewers in client and remove this one
                result.Modules.Add("interviewers");
                result.IsChatEnabled = true;
            }

            if (isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseScheduling))
            {
                result.Modules.Add("scheduling");
            }

            if (isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseReports))
            {
                result.Modules.Add("reports");
                result.Modules.Add("reports_surveyOverview");
                result.Modules.Add("reports_productivity");
                result.Modules.Add("reports_catiProductivity");
                result.Modules.Add("reports_interviewerSessions");
                result.Modules.Add("reports_quotaProgress");
                result.Modules.Add("reports_sampleStatusSummary");
                result.Modules.Add("reports_sampleStatusSummaryByQuestion");
                result.Modules.Add("reports_callAttempts");
                result.Modules.Add("reports_attemptsByDisposition");
                result.Modules.Add("reports_numberOfAttempts");
                result.Modules.Add("reports_sampleUtilisation");

                if (_toggleSettingsProvider.IsInboundEnabled)
                {
                    result.Modules.Add("reports_inboundCallSummary");
                }

                result.Modules.Add("reports_alertsHistory");
                result.Modules.Add("reports_alertsHistoryAggregated");
            }

            if (isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseActivity)
                          || roles.Contains(SystemPermissions.SystemCatiSuperviseMonitor))
            {
                result.Modules.Add("activityViews");
                result.Modules.Add("activityViews_interviewerList");

                if (isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseActivity))
                {
                    result.Modules.Add("activityViews_surveyList");
                    result.Modules.Add("activityViews_appointmentList");
                    result.Modules.Add("activityViews_performanceList");
                }
            }

            if (isCAorSPA || (roles.Contains(SystemPermissions.SystemCatiSuperviseRecorded) && !hidePii))
            {
                result.Modules.Add("recordings");
            }

            if ((isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseCallCenter)) && await _confirmitCompanySettingsProvider.CompanyHasCallCentersAddon(_userInfoProvider.CompanyId))
            {
                result.Modules.Add("callCenters");

                result.Modules.Add("callCenters_surveyToCallCenterAssignmentList");
                
                if(isCAorSPA)
                    result.Modules.Add("callCenters_supervisorToCallCenterAssignmentList");

                if (_callCentersProvider.GetCallCentersCount() > 1)
                {
                    result.Modules.Add("callCenters_switch");
                }
            }

            if (isCAorSPA || roles.Contains(SystemPermissions.SystemCatiSuperviseResources))
            {
                result.Modules.Add("resources");
                result.Modules.Add("resources_stateGroups");
                result.Modules.Add("resources_breakTypesList");
                result.Modules.Add("resources_dialersList");
                result.Modules.Add("resources_timezonesList");
                result.Modules.Add("resources_asyncOperations");
                result.Modules.Add("resources_aboutCatiSupervisor");

                if (_toggleSettingsProvider.IsCallGroupEnabled)
                {
                    result.Modules.Add("resources_priorityGroupsPage");
                }

                if (_toggleSettingsProvider.IsInboundEnabled)
                {
                    result.Modules.Add("resources_configureDDINumbers");
                }

                if (_toggleSettingsProvider.IsExternalTransferEnabled)
                {
                    result.Modules.Add("resources_externalTransferPage");
                }

                if (_toggleSettingsProvider.IsIvrEnabled)
                {
                    result.Modules.Add("resources_ivrSettings");
                }
                
                if (_toggleSettingsProvider.EnableDesktopMonitoringConsole)
                {
                    result.Modules.Add("resources_desktopMonitoring");
                }

                if (isCAorSPA || !hidePii)
                {
                    result.Modules.Add("resources_telephoneBlacklist");
                }
            }

            if (isCAorSPA || roles.Contains(SystemPermissions.SystemSuperviseNews))
            {
                result.NewsSupervise = true;
            }

            if (isCatiAdministrator || isProsUser)
            {
                result.Modules.Add("admin_siteSettings");
                if (_toggleSettingsProvider.EnableInterviewerMetricsConfiguration)
                {
                    result.Modules.Add("admin_enableInterviewerMetrics");
                }

                if (isProsUser)
                {
                    result.Modules.Add("admin_systemSettings");
                    result.Modules.Add("admin_dbUpdateLog");
                    result.Modules.Add("surveys_synchronizeResponses");
                    
                    if (_toggleSettingsProvider.EnableHubIntegration)
                    {
                        result.Modules.Add("admin_enableHubIntegration");
                    }
                }

                if (_toggleSettingsProvider.EnableAlertsConfiguration)
                {
                    result.Modules.Add("admin_enableAlertsConfiguration");
                }

                if (_toggleSettingsProvider.EnableCustomCallAttemptFields)
                {
                    result.Modules.Add("admin_customCallAttemptFields");
                }

                result.IsLockSurveyAvailable = true;
            }

            if (isCAorSPA || !hidePii)
            {
                result.Modules.Add("surveys_callHistoryExport");
            }

            result.BrowserBasedConsoleLink = UrlHelper.GetBrowserBasedConsoleLink();
            result.ReviewerLink = UrlHelper.GetReviewerLaunchUrl(_systemSettingsProvider);

            if (_toggleSettingsProvider.IsDesktopLoginEnabled)
            {
                result.Modules.Add("resources_desktopLogin");
                result.MultimodeCatiConsoleDownloadUrl = ConfirmitConfiguration.GetStringValue("MultimodeCATIConsoleDownloadURL", string.Empty);
            }

            result.MultimodeCatiSupervisorPlayerDownloadUrl = ConfirmitConfiguration.GetStringValue("MultimodeCATISupervisorPlayerDownloadURL", string.Empty);
            result.WebServiceBaseUrl = ConfirmitConfiguration.GetStringValue("WebServiceBaseUrl", string.Empty).TrimEnd('/');

            result.TableDensity = await _supervisorSettingsManager.GetTableDensity();

            result.ShowClassicStyleButton = _toggleSettingsProvider.ShowClassicStyleButton;

            result.IsMessagingEnabled = _systemSettingsProvider.ConsoleMessaging && _systemSettingsProvider.ConsoleTwoWayMessaging;

            result.DeferredMonitoringTableCleanupExpirationPeriod = TimeSpan.Parse(_systemSettingsProvider.DeferredMonitoringTableCleanupExpirationPeriod).TotalMilliseconds;

            result.SurveysListOldStyleEnabled = _systemSettingsProvider.SurveysListOldStyleEnabled;

            result.RecordedInterviewsMaxSaved = _systemSettingsProvider.RecordedInterviewsMaxSaved;

            result.EnableScriptErrorsLogging = _systemSettingsProvider.EnableScriptErrorsLogging;

            result.IsDialerConfigured = await _dialerService.IsDialerConfigured();

            result.IsQuotaClusteringEnabled = _toggleSettingsProvider.IsQuotaClusteringEnabled;
            result.EnableDesktopMonitoringConsole = _toggleSettingsProvider.EnableDesktopMonitoringConsole;

            result.Surveys.CallGroupsEnabled = _systemSettingsProvider.CallGroupEnabled;
            result.Surveys.InboundEnabled = _toggleSettingsProvider.IsInboundEnabled;
            result.Surveys.InternalTransferEnabled = _toggleSettingsProvider.IsInternalTransferEnabled;
            result.Surveys.ExternalTransferEnabled = _toggleSettingsProvider.IsExternalTransferEnabled;
            
            result.IsTCPAEnabled = _toggleSettingsProvider.IsTCPAEnabled;
            result.EnableAgentAssistedDialling = _toggleSettingsProvider.EnableAgentAssistedDialling;

            result.EnableNewCallManagement = _toggleSettingsProvider.EnableNewCallManagement;
            result.CallManagement.PageSize = _systemSettingsProvider.CallManagementPageSize;

            result.HasPiiAccess = hasAccessToPiiData || !hidePii;

            result.AttributesList = _systemSettingsProvider.AttributesList;
            
            return result;
        }
    }
}
