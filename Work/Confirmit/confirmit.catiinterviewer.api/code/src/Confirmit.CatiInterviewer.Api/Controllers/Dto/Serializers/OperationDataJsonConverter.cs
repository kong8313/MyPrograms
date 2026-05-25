using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers
{
    public class OperationDataJsonConverter : JsonConverter<OperationData>
    {
        public override OperationData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var doc = JsonDocument.ParseValue(ref reader))
            {
                var stringType = doc.RootElement.GetProperty(@"type").GetString().ToCharArray();
                if (stringType.Length > 0)
                {
                    stringType[0] = char.ToUpper(stringType[0]);
                }

                OperationType type = Enum.Parse<OperationType>(new string(stringType));

                var stateType = typeof(SimpleOperationData);

                switch (type)
                {
                    case OperationType.Interviewing:
                        stateType = typeof(InterviewingOperationData);
                        break;
                    case OperationType.Break:
                        stateType = typeof(BreakOperationData);
                        break;
                    case OperationType.NoCalls:
                        stateType = typeof(NoCallsOperationData);
                        break;
                    case OperationType.ConfiguringTelephony:
                        stateType = typeof(ConfiguringTelephonyOperationData);
                        break;
                    case OperationType.Confirm:
                        stateType = typeof(ConfirmOperationData);
                        break;
                    case OperationType.Error:
                        stateType = typeof(ErrorOperationData);
                        break;
                }

                return (OperationData)JsonSerializer.Deserialize(doc.RootElement.GetRawText(), stateType, options);
            }
        }

        public override void Write(Utf8JsonWriter writer, OperationData value, JsonSerializerOptions options)
        {
            var type = value.GetType();
            JsonSerializer.Serialize(writer, value, type, options);
        }
    }
}
