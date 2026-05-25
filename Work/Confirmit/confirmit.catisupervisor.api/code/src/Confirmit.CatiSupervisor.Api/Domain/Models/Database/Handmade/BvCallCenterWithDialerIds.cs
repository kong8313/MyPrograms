using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using System.Linq;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade
{
    public class BvCallCenterWithDialerIds : BvCallCenter
    {
        public int[] DialerIds { get; set; }

        public BvCallCenterWithDialerIds()
        {

        }

        public BvCallCenterWithDialerIds(BvCallCenter callCenter, int[] dialerIds)
        {
            Id = callCenter.Id;
            Name = callCenter.Name;
            Description = callCenter.Description;
            IsDefault = callCenter.IsDefault;
            CanBeDeleted = callCenter.CanBeDeleted;
            LocalTimezoneId = callCenter.LocalTimezoneId;
            DialerId = dialerIds.FirstOrDefault();
            HidePii = callCenter.HidePii;
            DialerIds = dialerIds;
        }
    }
}
