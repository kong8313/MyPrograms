using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State.Serializer
{
    public class ConsoleOperationStateJsonConverter : JsonConverter<ConsoleOperationState>
    {
        public override ConsoleOperationState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var doc = JsonDocument.ParseValue(ref reader))
            {
                var type = doc.RootElement.GetEnumProperty<OperationType>(@"type");

                var controller = ConsoleWorkflowController.Controllers.Get(type);

                return (ConsoleOperationState)JsonSerializer.Deserialize(doc.RootElement.GetRawText(), controller.StateType, options);
            }
        }

        public override void Write(Utf8JsonWriter writer, ConsoleOperationState value, JsonSerializerOptions options)
        {
            var type = value.GetType();
            JsonSerializer.Serialize(writer, value, type, options);
        }
    }
}