using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.NetCore.Cati.Framework.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class NotificationService
    {
        private readonly ITaskQueries _taskQueries;
        private readonly ITaskExecutor _taskExecutor;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly DispatcherFactory _dispatcherFactory;
        private readonly ILogger _logger;
        private readonly ISystemSettingsCache _systemSettingsCache;
        
        public NotificationService(
            ITaskQueries taskQueries, 
            ITaskExecutor taskExecutor,
            ISqlConnectionProvider sqlConnectionProvider,
            DispatcherFactory dispatcherFactory,
            ILogger<NotificationService> logger,
            ISystemSettingsCache systemSettingsCache)
        {
            _taskQueries = taskQueries;
            _taskExecutor = taskExecutor;
            _sqlConnectionProvider = sqlConnectionProvider;
            _dispatcherFactory = dispatcherFactory;
            _logger = logger;
            _systemSettingsCache = systemSettingsCache;
        }
    
        public async Task CancelExpiredIvrTransfersAsync(int companyId)
        {
            try
            {
                List<DbTask> expiredIvrTasks = null;
                var transferTimeout = TimeSpan.Parse(_systemSettingsCache.Get("Ivr.TransferTimeout", companyId));
                var transferExpiredTime = DateTime.UtcNow.AddMilliseconds(-transferTimeout.TotalMilliseconds);
                
                expiredIvrTasks = (await _taskQueries.GetTasksWithExpiredTransferFromIvrAsync(companyId, transferExpiredTime)).ToList();

                foreach (var task in expiredIvrTasks)
                {
                    await _dispatcherFactory.Create(companyId, task.PersonSID).RaiseEventAsync(new TransferCancelEvent());
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"CancelExpiredIvrTransfersAsync failed, CompanyId={companyId}");
            }
        }
        
        public async Task ScheduleCallForAllIdleWebConsolesOperationAsync(int companyId)
        {
            try
            {
                List<DbTask> webTasks =(await _taskQueries.GetWebConsolePersonsWithNoCallsAsync(companyId)).ToList();
                foreach (var webTask in webTasks)
                {
                    await _dispatcherFactory.Create(companyId, webTask.PersonSID).RaiseEventAsync(new ScheduleCallEvent());
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"ScheduleCallForAllIdleWebConsolesOperationAsync failed, CompanyId={companyId}");
            }
        }

        public void ProcessTransferFinishNotification(int companyId, int surveyId, int interviewId, string transferId)
        {
            _taskExecutor.Execute("ProcessTransferFinishNotification", () => ProcessTransferFinishNotificationAsync(companyId, surveyId, interviewId, transferId));
        }

        private async Task ProcessTransferFinishNotificationAsync(int companyId,int surveyId,int interviewId, string transferId)
        {
            try
            {
                List<DbTask> webTasks = null;

                using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
                {
                    webTasks = (await _taskQueries.GetWebConsolePersonsByInterviewAsync(connection, companyId, surveyId, interviewId)).ToList();
                }

                foreach (var webTask in webTasks)
                {
                    await _dispatcherFactory.Create(companyId, webTask.PersonSID).RaiseEventAsync(new TransferFinishEvent()
                    {
                        SurveyId = surveyId,
                        InterviewId = interviewId,
                        TransferId = transferId
                    });

                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, $"ProcessTransferFinishNotificationAsync failed, CompanyId={companyId}");
            }
        }
    }
}
