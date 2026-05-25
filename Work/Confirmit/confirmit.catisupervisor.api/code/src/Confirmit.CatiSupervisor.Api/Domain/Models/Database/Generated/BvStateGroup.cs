using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvStateGroup
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int Order { get; set; }

    public int Deleted { get; set; }

    public virtual ICollection<BvCallGroup> BvCallGroup { get; set; } = new List<BvCallGroup>();

    public virtual ICollection<BvSchedule> BvSchedule { get; set; } = new List<BvSchedule>();
}
