using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.CatiSupervisor.Api.xUnitTests.Mocks;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.Notification.Sdk.V1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xUnitTests.SupervisorAlerts
{
    public class NoCallsAlertGeneratorTests
    {
        private int _companyId = 1;
        private int _callCenterId = 1;
        private ISystemSettingsCache _settings;
        private ITaskQueries _taskQueries;
        private IAlertQueries _alertQueries;
        private AlertingSettingsProvider _alertSettingsProvider;

        public NoCallsAlertGeneratorTests()
        {
            _settings = new MemorySystemSettingsCache();
            _taskQueries = new MemoryTaskQueries();
            _alertQueries = new MemoryAlertQueries();
            _alertSettingsProvider = new AlertingSettingsProvider(_settings);
        }

        [Fact]
        public async Task AlertGeneratedForOneInterviewerInNoCallsState()
        {
            var noCallsAlertGenerator = new NoCallsAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            
            var result = await noCallsAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            var notification = result.First();
            
            Assert.Single(result);
            Assert.Equal("Supervisor alert", notification.Topic);
            Assert.Equal(AlertType.NoCalls, notification.AlertType);
            Assert.Equal("Interviewer(s) in No Calls state", notification.Subject);
            Assert.Equal(MessageImportance.High, notification.Importance);
            Assert.Equal(_callCenterId, notification.CallCenterId);
            Assert.Equal("No Calls: The following 2 interviewers are currently not receiving calls: NoCalls1, NoCalls2", notification.MarkdownMessage);
        }

        [Fact]
        public async Task SettingIsDisabled_ReturnsEmptyList()
        {
            var noCallsAlertGenerator = new NoCallsAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            _settings.Set("Alerting.NoCalls.IsAlertEnabled", "False", _companyId);
            var result = await noCallsAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task AlertDelayNotPassed_ReturnsEmptyList()
        {
            var noCallsAlertGenerator = new NoCallsAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            await _alertQueries.UpdateAlertLastTriggerTime(_companyId, AlertType.NoCalls, _callCenterId);
            var result = await noCallsAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task InterviewerInExcludedGroup_ReturnsEmptyList()
        {
            var noCallsAlertGenerator = new NoCallsAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            _settings.Set("Alerting.NoCalls.ExcludedInterviewerGroups", "NoCalls1Group", _companyId);
            var result = await noCallsAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task InterviewerInExcludedGroup_SettingsMet_MessageUpdated()
        {
            var noCallsAlertGenerator = new NoCallsAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            _settings.Set("Alerting.NoCalls.ExcludedInterviewerGroups", "NoCalls1Group", _companyId);
            _settings.Set("Alerting.NoCalls.NumberOfInterviewers", "1", _companyId);
            var result = await noCallsAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Single(result);
            Assert.Equal("No Calls: The following interviewer is currently not receiving calls: NoCalls2", result[0].MarkdownMessage);
        }
    }
}
