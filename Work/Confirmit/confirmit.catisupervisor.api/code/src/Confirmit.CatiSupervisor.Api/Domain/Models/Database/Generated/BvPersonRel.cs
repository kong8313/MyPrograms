using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonRel
{
    public int PersonSid { get; set; }

    public int ObjectSid { get; set; }

    public int RoleId { get; set; }

    public int Type { get; set; }
}
