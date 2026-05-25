using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvViewPersonAndGroup
{
    public int Sid { get; set; }

    public int CallCenterId { get; set; }

    public string Name { get; set; }

    public int IsGroup { get; set; }

    public string FullName { get; set; }

    public string Description { get; set; }
}
