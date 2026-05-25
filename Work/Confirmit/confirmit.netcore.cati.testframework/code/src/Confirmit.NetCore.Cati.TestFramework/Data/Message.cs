using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class Message : TaggedObjectData
    {
        public int Id { get; set; }
        public string Body { get; set; }
        public string SupervisorName { get; set; }
        public bool OneWayMessage { get; set; }
        public bool IsSeen { get; set; }
        public string Assigns { get; set; }
    }
}
