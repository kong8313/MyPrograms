using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.Api.DAL.Models.Dialer;

public class ConnectInboundCallToAgentParameters
{
    public MultimideManagmentService.CallInfo CallInfo { get; set; }
    public AudioMessageDescriptor AudioMessageDescriptor { get; set; }
}