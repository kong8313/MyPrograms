using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvCallCenter
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public bool IsDefault { get; set; }

    public bool CanBeDeleted { get; set; }

    public int LocalTimezoneId { get; set; }

    public int DialerId { get; set; }

    public bool HidePii { get; set; }

    public virtual ICollection<BvConversations> BvConversations { get; set; } = new List<BvConversations>();

    public virtual ICollection<BvDialers> Dialer { get; set; } = new List<BvDialers>();
}
