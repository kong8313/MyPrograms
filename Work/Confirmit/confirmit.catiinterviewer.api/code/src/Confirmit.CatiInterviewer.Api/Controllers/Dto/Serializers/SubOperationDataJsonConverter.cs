using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Serializers
{
    public class SubOperationDataJsonConverter : JsonConverter<SubOperationData>
    {
        public override SubOperationData Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using (var doc = JsonDocument.ParseValue(ref reader))
            {
                var stringType = doc.RootElement.GetProperty(@"type").GetString().ToCharArray();
                if (stringType.Length > 0)
                {
                    stringType[0] = char.ToUpper(stringType[0]);
                }

                OperationType type = Enum.Parse<OperationType>(new string(stringType));

                var stringStatus = doc.RootElement.GetProperty(@"status").GetString().ToCharArray();
                if (stringStatus.Length > 0)
                {
                    stringStatus[0] = char.ToUpper(stringStatus[0]);
                }

                OperationStatus status = Enum.Parse<OperationStatus>(new string(stringStatus));

                var stateType = typeof(SimpleOperationData);

                switch (type)
                {
                    case OperationType.Dialing when status == OperationStatus.Running:
                        stateType = typeof(DialOperationData);
                        break;
                    case OperationType.Dialing when status == OperationStatus.Completed:
                        stateType = typeof(DialCompletedOperationData);
                        break;
                    case OperationType.Dialing when status == OperationStatus.Failed:
                        stateType = typeof(DialFailedOperationData);
                        break;
                    case OperationType.Redialing when status == OperationStatus.Running:
                        stateType = typeof(RedialOperationData);
                        break;
                    case OperationType.Redialing when status == OperationStatus.Completed:
                        stateType = typeof(RedialCompletedOperationData);
                        break;
                    case OperationType.Redialing when status == OperationStatus.Failed:
                        stateType = typeof(RedialFailedOperationData);
                        break;
                    case OperationType.Transfering when status == OperationStatus.Running:
                        stateType = typeof(OutgoingTransferOperationData);
                        break;
                    case OperationType.Transfering when status == OperationStatus.Completed:
                    case OperationType.Transfering when status == OperationStatus.Canceled:
                        stateType = typeof(OutgoingTransferCompletedOperationData);
                        break;
                    case OperationType.Transfering when status == OperationStatus.Failed:
                        stateType = typeof(OutgoingTransferFailedOperationData);
                        break;
                    case OperationType.IncomingTransfer when status == OperationStatus.Completed:
                        stateType = typeof(IncomingTransferCompletedOperationData);
                        break;
                    case OperationType.IncomingTransfer when status == OperationStatus.Running:
                        stateType = typeof(IncomingTransferOperationData);
                        break;
                }

                return (SubOperationData)JsonSerializer.Deserialize(doc.RootElement.GetRawText(), stateType, options);
            }
        }

        public override void Write(Utf8JsonWriter writer, SubOperationData value, JsonSerializerOptions options)
        {
            var type = value.GetType();
            JsonSerializer.Serialize(writer, value, type, options);
        }
    }
}