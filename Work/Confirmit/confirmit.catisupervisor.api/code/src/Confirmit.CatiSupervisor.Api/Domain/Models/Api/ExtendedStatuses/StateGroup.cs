using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.ExtendedStatuses
{
    public class StateGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public int Deleted { get; set; }

        public StateGroup()
        {
        }

        public StateGroup(BvStateGroup group)
        {
            Id = group.Id;
            Name = group.Name;
            Order = group.Order;
            Deleted = group.Deleted;
        }
    }
}
