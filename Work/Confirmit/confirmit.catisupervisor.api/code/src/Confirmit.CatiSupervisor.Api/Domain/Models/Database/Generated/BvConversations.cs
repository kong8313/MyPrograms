using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvConversations
{
    public int Id { get; set; }

    public string TitleForSupervisor { get; set; }

    public int CallCenterId { get; set; }

    public bool Resolved { get; set; }

    public virtual ICollection<BvConversationMessages> BvConversationMessages { get; set; } = new List<BvConversationMessages>();

    public virtual ICollection<BvConversationToInterviewer> BvConversationToInterviewer { get; set; } = new List<BvConversationToInterviewer>();

    public virtual ICollection<BvConversationToSupervisor> BvConversationToSupervisor { get; set; } = new List<BvConversationToSupervisor>();

    public virtual BvCallCenter CallCenter { get; set; }
}
