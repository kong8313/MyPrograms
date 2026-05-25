using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.DataAccess;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Microsoft.Extensions.Logging;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging
{
    public class ActivityLogService
    {
        private readonly ActivityLogDatabaseWriter _activityLogDatabaseWriter = new ActivityLogDatabaseWriter();
        private readonly ActivityContextProvider _activityContextProvider;
        private readonly ActivityLogKibanaWriter _activityLogKibanaWriter;

        public ActivityLogService(IUserInfo userInfo, ILogger<ActivityLogService> logger)
        {
            _activityContextProvider = new ActivityContextProvider(userInfo);
            _activityLogKibanaWriter = new ActivityLogKibanaWriter(logger);
        }

        public async Task SaveAsync(IManagementActivityEvent evt)
        {
            var entity = GetManagementActivityEventEntity(evt, _activityContextProvider.Get());

            _activityLogKibanaWriter.Save(entity);

            await _activityLogDatabaseWriter.SaveAsync(entity);
        }

        private ManagementActivityEventEntity GetManagementActivityEventEntity(IManagementActivityEvent evt, ActivityContext context)
        {
            return new ManagementActivityEventEntity
            {
                EventTypeId = 0,
                EventCategory = evt.Category.ToString(),
                EventTypeName = evt.GetType().Name,
                ServerName = context.ServerName,
                CompanyId = evt.CompanyId ?? context.CompanyId,
                UserId = context.UserName,
                StartTime = evt.StartTime,
                FinishTime = evt.StartTime + evt.Duration,
                Duration = (int)evt.Duration.TotalMilliseconds,
                ObjectId = evt.ObjectId == 0 && (evt.SurveySid ?? 0) > 0 ? evt.SurveySid ?? 0 : evt.ObjectId,
                ObjectName = string.IsNullOrEmpty(evt.ObjectName) && !string.IsNullOrEmpty(evt.ProjectId) ? evt.ProjectId: evt.ObjectName,
                SurveySid = evt.SurveySid,
                ProjectId = evt.ProjectId,
                DetailsXml = evt.DetailsXml,
                DetailsYaml = evt.DetailsYaml,
                Message = evt.ToString()
            };
        }
    }
}
