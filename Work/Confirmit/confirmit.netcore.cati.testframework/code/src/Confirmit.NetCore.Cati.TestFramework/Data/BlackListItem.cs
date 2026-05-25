using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public enum BlacklistPatternType
    {
        Equal = 0,
        StartWith = 1
    }

    public class BlacklistItem : TaggedObjectData
    {
        public string TelephoneNumber { get; set; }
        public BlacklistPatternType Type { get; set; }
    }
}
