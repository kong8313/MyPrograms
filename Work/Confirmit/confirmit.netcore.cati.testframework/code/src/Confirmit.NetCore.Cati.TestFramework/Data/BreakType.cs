using Confirmit.NetCore.Cati.TestFramework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class BreakType : TaggedObjectData
    {
        public string Name { get; set; }
        public string Description { get; set; } = "Test break type description";
        public bool IsPaid { get; set; } = true;
        public int? YellowThreshold { get; set; }
        public int? RedThreshold { get; set; }
    }
}
