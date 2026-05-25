using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State.Serializer
{
    public class SerializableOperationResultEventJsonConverter : JsonConverter<ISerializableOperationResultEvent>
    {
        static readonly Dictionary<string,Type> _name2type = new Dictionary<string, Type>
        {
            {"Dial.Failed", typeof(DialOperationController.FailedEvent) },
            {"Dial.Completed", typeof(DialOperationController.CompletedEvent) },
            {"Redial.Failed", typeof(RedialOperationController.FailedEvent) },
            {"Redial.Completed", typeof(RedialOperationController.CompletedEvent) },
            {"OutgoingTransfer.Failed", typeof(OutgoingTransferOperationController.FailedEvent) },
            {"OutgoingTransfer.Canceled", typeof(OutgoingTransferOperationController.CanceledEvent) },
            {"OutgoingTransfer.Completed", typeof(OutgoingTransferOperationController.CompletedEvent) },
            {"IncomingTransfer.Completed", typeof(IncomingTransferOperationController.CompletedEvent) },
        };

        private static readonly Dictionary<Type, string> _type2name = _name2type.ToDictionary(x => x.Value, v => v.Key);

        public override ISerializableOperationResultEvent Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var doc = JsonDocument.ParseValue(ref reader))
            {
                var typeName = doc.RootElement.GetProperty(@"type").GetString();
                var body = doc.RootElement.GetProperty(@"body");

                var eventType = _name2type[typeName];

                var r = (ISerializableOperationResultEvent)JsonSerializer.Deserialize(body.GetRawText(), eventType, options);
                return r;
            }
        }

        public override void Write(Utf8JsonWriter writer, ISerializableOperationResultEvent value, JsonSerializerOptions options)
        {
            var eventType = value.GetType();
            var typeName = _type2name[eventType];
            writer.WriteStartObject();
            writer.WriteString("type", typeName);
            writer.WritePropertyName("body");
            JsonSerializer.Serialize(writer, value, eventType, options);
            writer.WriteEndObject();
        }
    }
}