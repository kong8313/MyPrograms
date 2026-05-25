using System;
using System.Text;
using YamlDotNet.Serialization;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

public abstract class BaseInterviewerActivityEvent
{
    private string EventName { get; set; }
    public DateTime StartTime { get; set; }
    public int? InterviewerId { get; set; }
    public int? InterviewId { get; set; }
    public int? SurveySid { get; set; }
    public string ProjectId { get; set; }
    public int CompanyId { get; set; }
    
    /// <summary>
    /// Gets or sets the additional event parameters
    /// </summary>
    public object Details { get; set; }

    protected BaseInterviewerActivityEvent(int companyId, int interviewerId, string eventName)
    {
        EventName = eventName;
        CompanyId = companyId;
        InterviewerId = interviewerId;
        Details = null;
    }

    /// <summary>
    /// Serializes the additional event parameters to YAML.
    /// </summary>
    internal string DetailsToYaml()
    {
        if (Details == null) return null;

        var serializer = new SerializerBuilder().Build();
        var yaml = serializer.Serialize(Details);

        return yaml;
    }

    public override string ToString()
    {
        return $"Interviewer activity: {EventName} InterviewerId={InterviewerId}{GetMessageParameters()}";
    }

    private string GetMessageParameters()
    {
        var message = new StringBuilder();
        if (!string.IsNullOrEmpty(ProjectId))
        {
            message.Append($" ProjectId={ProjectId}");
        }

        if (SurveySid != null)
        {
            message.Append($" SurveySid={SurveySid}");
        }
        
        if (InterviewId != null)
        {
            message.Append($" InterviewId={InterviewId}");
        }

        return message.ToString();
    }
}