using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvThresholdTypes
{
    public int Id { get; set; }

    public string Description { get; set; }

    public virtual ICollection<BvThresholds> BvThresholds { get; set; } = new List<BvThresholds>();
}
