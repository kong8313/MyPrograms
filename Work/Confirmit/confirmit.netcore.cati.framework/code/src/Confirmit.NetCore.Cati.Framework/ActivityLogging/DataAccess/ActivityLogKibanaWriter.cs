using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Confirmit.NetCore.Cati.Framework.ActivityLogging.DataAccess
{
    public class ActivityLogKibanaWriter
    {
        private readonly ILogger _logger;

        public ActivityLogKibanaWriter(ILogger logger)
        {
            _logger = logger;
        }

        public void Save(ManagementActivityEventEntity entity)
        {
            var fields = GetFields(entity);

            using (_logger.BeginScope(fields))
            {
                _logger.Log(LogLevel.Information, new EventId(entity.EventTypeId, entity.EventTypeName), entity.Message);
            }
        }

        private static Dictionary<string, object> GetFields(ManagementActivityEventEntity entity)
        {
            var fields = new Dictionary<string, object>
            {
                {"ActivityType", "Management"},
                {"ActivityCategory", entity.EventCategory},
                {"ActivityName", entity.EventTypeName},
                {"CompanyId", entity.CompanyId},
                {"StartTime", entity.StartTime},
                {"FinishTime", entity.FinishTime},
                {"Duration", entity.Duration},
                {"ObjectId", entity.ObjectId},
                {"ObjectName", entity.ObjectName},
                {"Details", entity.DetailsYaml},
                {"Message", entity.Message},
            };

            if (!string.IsNullOrEmpty(entity.ProjectId))
            {
                fields.Add("ProjectId", entity.ProjectId);
            }

            if (entity.SurveySid != null)
            {
                fields.Add("SurveySid", entity.SurveySid);
            }

            return fields;
        }
    }
}