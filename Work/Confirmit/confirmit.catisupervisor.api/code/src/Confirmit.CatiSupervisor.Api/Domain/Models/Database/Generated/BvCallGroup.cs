using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvCallGroup
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public int? DesignStateGroupId { get; set; }

    public virtual ICollection<BvPerson> BvPerson { get; set; } = new List<BvPerson>();

    public virtual BvStateGroup DesignStateGroup { get; set; }
}
