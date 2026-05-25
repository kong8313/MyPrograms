using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.CatiSupervisor.Api.xUnitTests.Mocks;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.Notification.Sdk.V1.Model;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xUnitTests.SupervisorAlerts
{
    public class SchedulingErrorAlertGeneratorTests
    {
        private int _companyId = 1;
        private int _callCenterId = 1;
        private ISystemSettingsCache _settings;
        private ISchedulingScriptQueries _schedulingScriptQueries;
        private IAlertQueries _alertQueries;
        private AlertingSettingsProvider _alertSettingsProvider;

        public SchedulingErrorAlertGeneratorTests()
        {
            _settings = new MemorySystemSettingsCache();
            _schedulingScriptQueries = new MemorySchedulingScriptQueries();
            _alertQueries = new MemoryAlertQueries();
            _alertSettingsProvider = new AlertingSettingsProvider(_settings);
        }

        [Fact]
        public async Task AlertGeneratedForTwoSchedulingErrors()
        {
            var schedulingErrorAlertGenerator = new SchedulingErrorAlertGenerator(_alertSettingsProvider, _alertQueries, _schedulingScriptQueries);

            var result = await schedulingErrorAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            var notification = result.First();

            Assert.Single(result);
            Assert.Equal("Supervisor alert", notification.Topic);
            Assert.Equal(AlertType.SchedulingError, notification.AlertType);
            Assert.Equal("Scheduling Error(s) occured", notification.Subject);
            Assert.Equal(MessageImportance.High, notification.Importance);
            Assert.Equal(_callCenterId, notification.CallCenterId);
            Assert.Equal("Multiple scheduling errors occurring - please investigate immediately (by checking the scheduling error log). Scheduling scripts with errors: \"Scheduling Script 1\", \"Scheduling Script 2\"", notification.MarkdownMessage);
        }

        [Fact]
        public async Task SettingIsDisabled_ReturnsEmptyList()
        {
            var schedulingErrorAlertGenerator = new SchedulingErrorAlertGenerator(_alertSettingsProvider, _alertQueries, _schedulingScriptQueries);
            _settings.Set("Alerting.SchedulingErrors.IsAlertEnabled", "False", _companyId);
            var result = await schedulingErrorAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task AlertDelayNotPassed_ReturnsEmptyList()
        {
            var schedulingErrorAlertGenerator = new SchedulingErrorAlertGenerator(_alertSettingsProvider, _alertQueries, _schedulingScriptQueries);
            await _alertQueries.UpdateAlertLastTriggerTime(_companyId, AlertType.SchedulingError, _callCenterId);
            var result = await schedulingErrorAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task MoreErrorsNeeded_ReturnsEmptyList()
        {
            var schedulingErrorAlertGenerator = new SchedulingErrorAlertGenerator(_alertSettingsProvider, _alertQueries, _schedulingScriptQueries);
            _settings.Set("Alerting.SchedulingErrors.NumberOfErrors", "3", _companyId);
            var result = await schedulingErrorAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task IntervalBetweenErrorsIsMoreThanNeeded_ReturnsEmptyList()
        {
            var schedulingErrorAlertGenerator = new SchedulingErrorAlertGenerator(_alertSettingsProvider, _alertQueries, _schedulingScriptQueries);
            _settings.Set("Alerting.SchedulingErrors.TimePeriod", "0.00:01:00", _companyId);
            var result = await schedulingErrorAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task OnlyOneErrorNeeded_AllScriptsIncluded()
        {
            var schedulingErrorAlertGenerator = new SchedulingErrorAlertGenerator(_alertSettingsProvider, _alertQueries, _schedulingScriptQueries);
            _settings.Set("Alerting.SchedulingErrors.NumberOfErrors", "1", _companyId);
            var result = await schedulingErrorAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Single(result);
            Assert.Equal("Multiple scheduling errors occurring - please investigate immediately (by checking the scheduling error log). Scheduling scripts with errors: \"Scheduling Script 1\", \"Scheduling Script 2\"", result[0].MarkdownMessage);
        }
    }
}
