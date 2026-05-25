using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class RegisterAgentSoftphoneResponse : DialerResponse
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string Host { get; set; }
        public string Extension { get; set; }
        public string FrontendUrl { get; set; }

        public RegisterAgentSoftphoneResponse(DialerErrorCode dialerErrorCode) : base(dialerErrorCode)
        {
        }
    }
}