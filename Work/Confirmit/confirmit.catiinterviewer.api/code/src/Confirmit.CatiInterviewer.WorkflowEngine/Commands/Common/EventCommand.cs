using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common
{
    public class EventCommand : ICommand
    {
        public EventCommand(string type, string etag, IEvent @event)
        {
            Type = type;
            ETag = etag;
            Event = @event;
        }

        public string Type { get; }
        public string ETag { get; }
        public IEvent Event { get; }
        /// <summary>
        /// Is used to return result of command execution. EventCommand result means that command was accepted or not.
        /// </summary>
        public bool Result { get; set; } = false;
    }
}