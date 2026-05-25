using System;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.Configuration.Bootstrap;
using Confirmit.NetCore.Cati.Framework.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

public class InterviewerActivityLogService
{
    private readonly ICompanyNameProvider _companyNameProvider;
    private readonly ActivityLogKibanaWriter _activityLogKibanaWriter;

    public InterviewerActivityLogService(ICompanyNameProvider companyNameProvider, ILogger<InterviewerActivityLogService> logger)
    {
        _companyNameProvider = companyNameProvider;
        _activityLogKibanaWriter = new ActivityLogKibanaWriter(logger);
    }

    public async Task SaveAsync(IInterviewerActivityEvent evt)
    {
        var entity = await GetInterviewerActivityEventEntity(evt);

        _activityLogKibanaWriter.Save(entity);
    }

    private async Task<InterviewerActivityEventEntity> GetInterviewerActivityEventEntity(IInterviewerActivityEvent evt)
    {
        return new InterviewerActivityEventEntity
        {
            EventTypeId = 0,
            EventTypeName = evt.GetType().Name,
            ServerName = BootstrapConfig.IsContainerEnvironment ? Dns.GetHostName() : Environment.MachineName,
            CompanyId = evt.CompanyId,
            CompanyName = _companyNameProvider.Get(evt.CompanyId),
            StartTime = evt.StartTime,
            FinishTime = evt.StartTime + evt.Duration,
            Duration = (int)evt.Duration.TotalMilliseconds,
            InterviewerId = evt.InterviewerId,
            InterviewId = evt.InterviewId,
            SurveySid = evt.SurveySid,
            ProjectId = evt.ProjectId,
            DetailsYaml = evt.DetailsYaml,
            Message = evt.ToString()
        };
    }
}