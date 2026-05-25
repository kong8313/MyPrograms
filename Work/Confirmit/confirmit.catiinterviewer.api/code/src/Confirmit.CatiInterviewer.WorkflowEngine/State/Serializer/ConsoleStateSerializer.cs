using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using YamlDotNet.Serialization;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State.Serializer
{
    public class ConsoleStateSerializer
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions()
        {
            Converters =
            {
                new ConsoleOperationStateJsonConverter(),
                new JsonStringEnumConverter(),
                new TimeSpanJsonConverter(),
                new SerializableOperationResultEventJsonConverter()
            },
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public static ConsoleState Deserialize(string json)
        {
            return JsonSerializer.Deserialize<ConsoleState>(json, Options);
        }

        public static string Serialize(ConsoleState state)
        {
            return JsonSerializer.Serialize(state, Options);
        }
    }
}
