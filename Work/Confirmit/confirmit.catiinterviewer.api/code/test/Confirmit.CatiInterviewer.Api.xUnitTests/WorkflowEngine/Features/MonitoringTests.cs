using System;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CATI.Monitoring.Common;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.NetCore.Cati.TestFramework;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.ObjectModel;
using Xunit;
using Person = Confirmit.NetCore.Cati.TestFramework.Data.Person;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class MonitoringTests
    {

        private readonly ITestOutputHelper _outputHelper;
        public MonitoringTests(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        [Fact]
        public async Task LoginInterviewer_StartMonitoring_LogOutInterviewer_MonitoringNotified()
        {
            var context = new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync();
            var monitoringQueries = services.GetService<IMonitoringQueries>() as MemoryMonitoringQueries;
            //add monitoring record
            monitoringQueries.MonitoringRecords.Add(new PersonMonitoring() {IsWebMonitoring = true, PersonId = context.Persons["P1"].Id});

            await services.GetService<NotificationsController>().UpdateLiveMonitoringStatusAsync(
                new UpdateLiveMonitoringStateNotificationData()
                {
                    LiveMonitoringStarted = true, CompanyId = context.Company.Id, PersonId = context.Persons["P1"].Id
                });
            await console.SetPendingLogoutAsync().WaitAsync();

            var messageBrokerService = services.GetService<IMessageBrokerService>() as MemoryMessageBrokerService;
            Assert.Single(messageBrokerService.SentMonitoringEvents);
            Assert.Equal((int)MonitoringMessageTypes.InterviewerLoggedOutMessage, messageBrokerService.SentMonitoringEvents[0].MessageType);
        }

        [Fact]
        public async Task LoginInterviewer_MonitoringNotStarted_LogOutInterviewer_MonitoringNotNotified()
        {
            var context = new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync();
            var monitoringQueries = services.GetService<IMonitoringQueries>() as MemoryMonitoringQueries;
            //add monitoring record
            monitoringQueries.MonitoringRecords.Add(new PersonMonitoring() { IsWebMonitoring = true, PersonId = context.Persons["P1"].Id });
            await console.SetPendingLogoutAsync().WaitAsync();

            var messageBrokerService = services.GetService<IMessageBrokerService>() as MemoryMessageBrokerService;
            Assert.Empty(messageBrokerService.SentMonitoringEvents);
        }

        [Fact]
        public async Task LoginInterviewer_StartNotWebMonitoring_LogOutInterviewer_MonitoringBotNotified()
        {
            var context = new TestData
            {
                Persons = new[] { new Person { Tag = "P1", Name = "PersonName" } }
            }.Create();
            var services = context.InitializeServices(_outputHelper);

            var console = await services.GetConsole("P1").LoginAsync().WaitAsync();
            var monitoringQueries = services.GetService<IMonitoringQueries>() as MemoryMonitoringQueries;
            //add monitoring record
            monitoringQueries.MonitoringRecords.Add(new PersonMonitoring() { IsWebMonitoring = false, PersonId = context.Persons["P1"].Id });

            await services.GetService<NotificationsController>().UpdateLiveMonitoringStatusAsync(
                new UpdateLiveMonitoringStateNotificationData()
                {
                    LiveMonitoringStarted = true,
                    CompanyId = context.Company.Id,
                    PersonId = context.Persons["P1"].Id
                });
            await console.SetPendingLogoutAsync().WaitAsync();

            var messageBrokerService = services.GetService<IMessageBrokerService>() as MemoryMessageBrokerService;
            Assert.Empty(messageBrokerService.SentMonitoringEvents);
        }
    }
}
