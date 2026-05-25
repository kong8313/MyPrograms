using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonGroup
{
    public int Sid { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public byte InboundCallBehavior { get; set; }

    public byte CallTransferBehavior { get; set; }

    public bool IsAdministrative { get; set; }
}
