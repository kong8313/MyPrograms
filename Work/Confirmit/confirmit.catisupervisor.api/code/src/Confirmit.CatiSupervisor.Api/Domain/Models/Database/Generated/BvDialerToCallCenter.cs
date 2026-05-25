using System;
using System.Collections.Generic;

#nullable disable

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated
{
    public partial class BvDialerToCallCenter
    {
        public int CallCenterId { get; set; }
        public int DialerId { get; set; }

        public virtual BvCallCenter CallCenter { get; set; }
        public virtual BvDialers Dialer { get; set; }
    }
}
