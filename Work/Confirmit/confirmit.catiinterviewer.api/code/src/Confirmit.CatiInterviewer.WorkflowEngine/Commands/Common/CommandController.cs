using System.Text.Json;
using System.Text.Json.Serialization;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common
{
    public abstract class CommandController<TEvent> : ICommandController where TEvent : class, IEvent
    {
        public CommandController(string type)
        {
            Type = type;
            options.Converters.Add(new JsonStringEnumConverter());
        }

        public string Type { get; }

        public abstract string GetEtag(ConsoleState state);
        public abstract bool CanExecute(ConsoleState state);

        public bool Validate(ConsoleState state, IEvent evt)
        {
            return evt is TEvent typedEvent && Validate(state, typedEvent);
        }

        public abstract bool Validate(ConsoleState state, TEvent evt);

        JsonSerializerOptions options = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        
        public EventCommand Parse(string etag, string body)
        {
            var @event = JsonSerializer.Deserialize<TEvent>(body, options);
            return new EventCommand(Type, etag, @event);
        }
    }
}