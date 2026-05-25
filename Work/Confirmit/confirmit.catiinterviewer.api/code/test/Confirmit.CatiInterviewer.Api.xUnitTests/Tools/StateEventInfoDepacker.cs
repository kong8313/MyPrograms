using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Confirmit.CATI.Monitoring.Common.Contracts;
using Confirmit.CatiInterviewer.Api.Services;
using Ionic.Zlib;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Tools
{
    public class StateEventInfoDepacker
    {
        private static readonly JsonSerializerSettings JsonSettings = new()
        {
            TypeNameHandling = TypeNameHandling.Auto,
            TypeNameAssemblyFormatHandling = TypeNameAssemblyFormatHandling.Simple,
            SerializationBinder = new EventStateSerializationBinder()
        };

        private readonly Stream _source;

        public StateEventInfoDepacker(Stream source)
        {
            _source = source;
        }

        public StateEventInfoDepacker(byte[] buffer)
        {
            _source = new MemoryStream(buffer);
        }

        private static string RemoveBom(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return text.TrimStart('\uFEFF', '\u200B');
        }
        
        private IEnumerable<StateEventInfo> Deserialize()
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

                throw new InvalidDataException("Invalid stream content. Cannot deserialize JSON block.");
            }

            return deserializedEvents;
        }
        
        public static StateEventInfo[] GetAllEvents(byte[] buffer)
        {
            return new StateEventInfoDepacker(buffer).Deserialize().ToArray();
        }
    }
}
