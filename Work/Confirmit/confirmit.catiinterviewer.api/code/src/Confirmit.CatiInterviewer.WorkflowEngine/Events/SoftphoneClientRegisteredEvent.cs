using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class SoftphoneClientRegisteredEvent : IEventWithDescription
    {
        public string Login { get; }
        public string Password { get; }
        public string Host { get; }
        public string FrontendUrl { get; }
        public string Extension { get; }
        public string Description => $"SoftphoneClientRegistered[Login={Login}, Host={Host}, FrontendUrl={FrontendUrl}, Extension={Extension}]";

        public SoftphoneClientRegisteredEvent(string login, string password, string host, string frontendUrl, string extension)
        {
            Login = login;
            Password = password;
            Host = host;
            FrontendUrl = frontendUrl;
            Extension = extension;
        }
    }
}
