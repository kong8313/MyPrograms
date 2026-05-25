using MultimideManagmentService;

namespace Confirmit.CatiInterviewer.Api.DAL.Models.Dialer;

public class ConnectInboundCallParameters
{
    public CallInfo CallInfo { get; set; }
    public string[] SurveyIdsToBorrowAgentsFrom { get; set; }
    public AudioMessageDescriptor AudioMessageDescriptor { get; set; }
}