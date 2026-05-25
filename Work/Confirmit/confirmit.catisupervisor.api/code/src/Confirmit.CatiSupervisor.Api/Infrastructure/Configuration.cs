using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class Configuration
    {
        public Configuration()
        {
            Modules = new List<string>();
            Surveys = new SurveysConfiguration();
            CallManagement = new CallManagementConfiguration();
        }

        public bool HasAccess { get; set; }
        public bool HasPiiAccess { get; set; }
        public List<string> Modules { get; set; }
        public string MultimodeCatiConsoleDownloadUrl { get; set; }
        public string MultimodeCatiSupervisorPlayerDownloadUrl { get; set; }
        public string WebServiceBaseUrl { get; set; }
        public string BrowserBasedConsoleLink { get; set; }
        public string ReviewerLink { get; set; }
        public string TableDensity { get; set; }
        public bool ShowClassicStyleButton { get; set; }
        public bool IsMessagingEnabled { get; set; }
        public bool IsChatEnabled { get; set; }
        public bool NewsSupervise { get; set; }
        public bool IsDeferredMonitoringModeEnabled { get; set; }
        public double DeferredMonitoringTableCleanupExpirationPeriod { get; set; }
        public bool SurveysListOldStyleEnabled { get; set; }
        public int RecordedInterviewsMaxSaved { get; set; }
        public bool EnableScriptErrorsLogging { get; set; }
        public bool IsDialerConfigured { get; set; }
        public bool IsQuotaClusteringEnabled { get; set; }
        public SurveysConfiguration Surveys { get; set; }
        public bool IsTCPAEnabled { get; set; }
        public bool EnableAgentAssistedDialling { get; set; }
        public bool IsLockSurveyAvailable { get; set; }
        public bool EnableDesktopMonitoringConsole { get; set; }
        public bool EnableNewCallManagement { get; set; }
        public CallManagementConfiguration CallManagement { get; set; }
        public string AttributesList { get; set; }
    }

    public class SurveysConfiguration
    {
        public bool CallGroupsEnabled { get; set; }
        public bool InboundEnabled { get; set; }
        public bool InternalTransferEnabled { get; set; }
        public bool ExternalTransferEnabled { get; set; }
    }

    public class CallManagementConfiguration
    {
        public int PageSize { get; set; }
    }
}
