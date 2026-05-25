using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api;

public class ActiveInterviewerSession
{
    public string ProjectId { get; set; }
    public int InterviewId { get; set; }
    public int InterviewerId { get; set; }
    public string InterviewerName { get; set; }
    public string InterviewerDisplayName { get; set; }
    public string StationId { get; set; }
    public bool IsInboundCall { get; set; }
    public bool IsIvrCall { get; set; }
    public int CallCenterId { get; set; }

    // Needed for serialization/deserialization
    public ActiveInterviewerSession()
    {
            
    }

    public ActiveInterviewerSession(BvPerson person, BvTasks task, string projectId)
    {
        ProjectId = projectId;
        InterviewerId = person.Sid;
        InterviewerName = person.Name;
        InterviewerDisplayName = person.FullName;
        IsIvrCall = person.Type == (byte)AgentType.IvrAgent;
            
        if (task != null)
        {
            CallCenterId = task.CallCenterId;
            InterviewId = task.InterviewId;
            StationId = task.StationId;
            IsInboundCall = task.CallType == (int)CallTypes.Inbound;
        }
    }
}