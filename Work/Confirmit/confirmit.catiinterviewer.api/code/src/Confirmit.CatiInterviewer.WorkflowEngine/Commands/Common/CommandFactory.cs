namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common
{
    public class CommandFactory
    {
        public EventCommand Create(string type, string etag, string body)
        {
            var controller = new CommandControllerProvider().Get(type);

            return controller.Parse(etag, body);
        }
    }
}