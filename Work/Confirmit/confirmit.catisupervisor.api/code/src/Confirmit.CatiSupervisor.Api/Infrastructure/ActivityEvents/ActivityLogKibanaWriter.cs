using System.Collections.Generic;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

public class ActivityLogKibanaWriter
{
    private readonly ILogger _logger;

    public ActivityLogKibanaWriter(ILogger logger)
    {
        _logger = logger;
    }

    public void Save(InterviewerActivityEventEntity entity)
    {
        var fields = GetFields(entity);

        using (_logger.BeginScope(fields))
        {
            _logger.Log(entity.LogLevel, new EventId(entity.EventTypeId, entity.EventTypeName), entity.Message);
        }
    }

    private static Dictionary<string, object> GetFields(InterviewerActivityEventEntity entity)
    {
        var fields = new Dictionary<string, object>
        {
            {"ActivityType", "Interviewer"},
            {"InterviewerId", entity.InterviewerId},
            {"ActivityName", entity.EventTypeName},
            {"CompanyId", entity.CompanyId},
            {"CompanyName", entity.CompanyName},
            {"StartTime", entity.StartTime},
            {"FinishTime", entity.FinishTime},
            {"Duration", entity.Duration},
            {"Details", entity.DetailsYaml},
            {"Message", entity.Message}
        };

        if (!string.IsNullOrEmpty(entity.ProjectId))
        {
            fields.Add("ProjectId", entity.ProjectId);
        }

        if (entity.SurveySid != null)
        {
            fields.Add("SurveySid", entity.SurveySid);
        }

        if (entity.InterviewId != null)
        {
            fields.Add("InterviewId", entity.InterviewId);
            fields.Add("RespondentId", entity.InterviewerId.ToString());
        }

        return fields;
    }
}