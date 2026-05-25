namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class PersonGroup
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public byte InboundBehavior { get; set; }
        public byte TransferBehavior { get; set; }
    }

    public class PersonGroupInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public byte InboundBehavior { get; set; }
        public byte TransferBehavior { get; set; }
    }
}
