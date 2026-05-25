using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class CallCenter : TaggedObjectData
    {
        public static CallCenter Default => new CallCenter() { Tag = "CC.Default", Name = "Default" };

        public string Name { get; set; }
        public string Dialer { get; set; }
    }
}