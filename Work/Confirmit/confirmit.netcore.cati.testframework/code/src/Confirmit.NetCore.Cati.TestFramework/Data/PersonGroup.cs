using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class PersonGroup : TaggedObjectData
    {
        public string Name;
        public string Description = "";
        public string Memberships { get; set; }
        public InboundGroupBehavior InboundBehavior = InboundGroupBehavior.DeliverCallsFromTheSameSurvey;
        public TransferGroupBehavior TransferBehavior = TransferGroupBehavior.Disabled;
    }
}