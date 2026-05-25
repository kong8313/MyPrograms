using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvDialerState
{
    public string ServerName { get; set; }

    public int DialerId { get; set; }

    public DateTime LatestGetStateRequestDateTime { get; set; }

    public DateTime LatestSuccessfulGetStateDateTime { get; set; }

    public DateTime LatestDialerNotificationDateTime { get; set; }

    public DateTime DialerNotificationExpirationTime { get; set; }
}
