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
    public class WaitingStateAlertGeneratorTests
    {
        private int _companyId = 1;
        private int _callCenterId = 1;
        private ISystemSettingsCache _settings;
        private ITaskQueries _taskQueries;
        private IAlertQueries _alertQueries;
        private AlertingSettingsProvider _alertSettingsProvider;

        public WaitingStateAlertGeneratorTests()
        {
            _settings = new MemorySystemSettingsCache();
            _taskQueries = new MemoryTaskQueries();
            _alertQueries = new MemoryAlertQueries();
            _alertSettingsProvider = new AlertingSettingsProvider(_settings);
        }

        [Fact]
        public async Task AlertGeneratedForOneInterviewerInWaitingState()
        {
            var waitingStateAlertGenerator = new WaitingStateAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);

            var result = await waitingStateAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            var notification = result.First();

            Assert.Single(result);
            Assert.Equal("Supervisor alert", notification.Topic);
            Assert.Equal(AlertType.Waiting, notification.AlertType);
            Assert.Equal("Interviewer(s) in Waiting state", notification.Subject);
            Assert.Equal(MessageImportance.High, notification.Importance);
            Assert.Equal(_callCenterId, notification.CallCenterId);
            Assert.Equal("Waiting: The following 2 interviewers are currently not receiving connected calls: Waiting1, Waiting2", notification.MarkdownMessage);
        }

        [Fact]
        public async Task SettingIsDisabled_ReturnsEmptyList()
        {
            var waitingStateAlertGenerator = new WaitingStateAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            _settings.Set("Alerting.WaitingState.IsAlertEnabled", "False", _companyId);
            var result = await waitingStateAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task AlertDelayNotPassed_ReturnsEmptyList()
        {
            var waitingStateAlertGenerator = new WaitingStateAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            await _alertQueries.UpdateAlertLastTriggerTime(_companyId, AlertType.Waiting, _callCenterId);
            var result = await waitingStateAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task InterviewerInExcludedGroup_ReturnsEmptyList()
        {
            var waitingStateAlertGenerator = new WaitingStateAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            _settings.Set("Alerting.WaitingState.ExcludedInterviewerGroups", "Waiting1Group", _companyId);
            var result = await waitingStateAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Empty(result);
        }

        [Fact]
        public async Task InterviewerInExcludedGroup_SettingsMet_MessageUpdated()
        {
            var waitingStateAlertGenerator = new WaitingStateAlertGenerator(_alertSettingsProvider, _alertQueries, _taskQueries);
            _settings.Set("Alerting.WaitingState.ExcludedInterviewerGroups", "Waiting1Group", _companyId);
            _settings.Set("Alerting.WaitingState.NumberOfInterviewers", "1", _companyId);
            var result = await waitingStateAlertGenerator.GenerateAlertsByCallCenters(_companyId, new List<int>() { _callCenterId });
            Assert.Single(result);
            Assert.Equal("Waiting: The following interviewer is currently not receiving connected calls: Waiting2", result[0].MarkdownMessage);
        }
    }
}
