using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class VersionsProvider : IVersionsProvider
    {
        private readonly VersionSettingsProvider _versionSettingsProvider;
        private readonly ApplicationSettingsProvider _applicationSettingsProvider;

        public VersionsProvider(VersionSettingsProvider versionSettingsProvider, ApplicationSettingsProvider applicationSettingsProvider)
        {
            _versionSettingsProvider = versionSettingsProvider;
            _applicationSettingsProvider = applicationSettingsProvider;
        }

        public IEnumerable<VersionInfo> GetAll()
        {
            yield return new VersionInfo() { ComponentName = "CATI Release Number", Version = _versionSettingsProvider.ReleaseNumber};
            yield return new VersionInfo() { ComponentName = "CATI Deployment Date", Version = _versionSettingsProvider.ReleaseDate };
            yield return new VersionInfo() { ComponentName = "CATI Supervisor API", Version = _applicationSettingsProvider.ServiceVersion };
            yield return new VersionInfo() { ComponentName = "CATI Backend", Version = _versionSettingsProvider.BackendVersion };
            yield return new VersionInfo() { ComponentName = "CATI Monitoring Console", Version = _versionSettingsProvider.MonitoringConsoleVersion };
            yield return new VersionInfo() { ComponentName = "CATI Interviewer Console", Version = _versionSettingsProvider.InterviewerConsoleVersion };
            yield return new VersionInfo() { ComponentName = "CATI Interviewer API", Version = _versionSettingsProvider.InterviewerAPIVersion };
            yield return new VersionInfo() { ComponentName = "Browser Based CATI Console", Version = _versionSettingsProvider.BBCCVersion };
        }
    }
}
