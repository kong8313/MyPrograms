using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAppLocks
{
    public string ResourceName { get; set; }

    public DateTime? TimeLockEnter { get; set; }

    public DateTime? TimeLockLeave { get; set; }

    public bool? IsLockHeld { get; set; }

    public string ServerName { get; set; }

    public string ResourceOwner { get; set; }
}
