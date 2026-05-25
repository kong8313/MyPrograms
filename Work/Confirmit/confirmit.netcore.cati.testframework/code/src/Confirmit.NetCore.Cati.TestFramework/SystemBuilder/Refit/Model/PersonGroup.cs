namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model
{
    public class PersonGroup
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public byte InboundBehavior { get; set; }
        public byte TransferBehavior { get; set; }
        public int[] ParentsGroup { get; set; } = new int[0];
    }
}