using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class SessionState
{
    public string SessionId { get; set; }

    public string ResourceId { get; set; }

    public DateTime ModifiedDate { get; set; }

    public byte[] ResourceData { get; set; }
}
