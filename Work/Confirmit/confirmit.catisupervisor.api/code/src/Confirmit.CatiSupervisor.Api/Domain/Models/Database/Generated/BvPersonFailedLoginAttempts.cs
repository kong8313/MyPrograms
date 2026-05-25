using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonFailedLoginAttempts
{
    public int PersonId { get; set; }

    public int Count { get; set; }
}
