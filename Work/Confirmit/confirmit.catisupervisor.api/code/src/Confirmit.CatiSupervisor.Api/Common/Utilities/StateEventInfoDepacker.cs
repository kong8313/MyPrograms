using System.Collections.Generic;
using System.IO;
using System.Text;
using Confirmit.CATI.Monitoring.Common;
using Confirmit.CATI.Monitoring.Common.Contracts;
using Confirmit.CATI.Monitoring.Common.StateData;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;
using Newtonsoft.Json;
using Ionic.Zlib;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Common.Utilities
{
    public class StateEventInfoDepacker
    {
        private readonly MemoryStream _source;
        private readonly ILogger _logger;
        
        private static readonly JsonSerializerSettings JsonSettings = new()
        {
            TypeNameHandling = TypeNameHandling.Auto,
            TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple,
            SerializationBinder = new EventStateDeserializationBinder()
        };
        
        public StateEventInfoDepacker(ILogger logger, byte[] buffer)
        {
            _logger = logger;
            _source = new MemoryStream(buffer);
        }

        public List<MonitoringEvent> GetAllEvents()
        {
            var deserializedEvents = DeserializeEvents();
            return ConvertToMonitoringEvents(deserializedEvents);
        }

        private List<MonitoringEvent> ConvertToMonitoringEvents(List<StateEventInfo> deserializedEvents)
        {
            var result = new List<MonitoringEvent>();
            if (deserializedEvents.Count > 0)
            {
                foreach (var stateEvent in deserializedEvents)
                {
                    result.Add(new MonitoringEvent
                    {
                        TimeStamp = stateEvent.TimeStamp,
                        MessageType = (int)stateEvent.MessageType,
                        Data = DeserializeState(stateEvent.MessageType, stateEvent.State)
                    });
                }
            }
            return result;
        }

        private static string RemoveBom(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return text.TrimStart('\uFEFF', '\u200B');
        }
        
        public List<StateEventInfo> DeserializeEvents()
        {
            var deserializedEvents = new List<StateEventInfo>();

            long curPos = _source.Position;

            while (curPos < _source.Length)
            {
                // Reset stream to logical block start
                _source.Seek(curPos, SeekOrigin.Begin);

                using var ds = new DeflateStream(_source, CompressionMode.Decompress, leaveOpen: true);
                using var ms = new MemoryStream();
                ds.CopyTo(ms);

                var jsonBytes = ms.ToArray();

                curPos += ds.Position;
                string json = Encoding.UTF8.GetString(jsonBytes);
                json = RemoveBom(json);

                // Try to deserialize as collection
                try
                {
                    var collection = JsonConvert.DeserializeObject<List<StateEventInfo>>(json, JsonSettings);
                    if (collection != null)
                    {
                        deserializedEvents.AddRange(collection);
                        continue;
                    }
                }
                catch { }

                // Try to deserialize as single object
                try
                {
                    var single = JsonConvert.DeserializeObject<StateEventInfo>(json, JsonSettings);
                    if (single != null)
                    {
                        deserializedEvents.Add(single);
                        continue;
                    }
                }
                catch { }
                
                throw new InvalidDataException("Invalid stream content. Cannot deserialize JSON block: " + json);
            }

            return deserializedEvents;
        }

        public static BaseStateData DeserializeState(MonitoringMessageTypes type, byte[] binary)
        {
            if (binary == null || binary.Length == 0)
            {
                return null;
            }
            
            byte[] jsonBytes = binary;

            if (type == MonitoringMessageTypes.MonitoringInitialMessage ||
                type == MonitoringMessageTypes.InterviewInitialMessage ||
                type == MonitoringMessageTypes.InterviewPageBrowserPageCompletedMessage)
            {
                using var input = new MemoryStream(binary);
                using var deflate = new DeflateStream(input, CompressionMode.Decompress);
                using var output = new MemoryStream();

                deflate.CopyTo(output);
                jsonBytes = output.ToArray();
            }

            string json = Encoding.UTF8.GetString(jsonBytes);
            json = RemoveBom(json);
            
            return JsonConvert.DeserializeObject<BaseStateData>(json, JsonSettings);
        }
    }
}
