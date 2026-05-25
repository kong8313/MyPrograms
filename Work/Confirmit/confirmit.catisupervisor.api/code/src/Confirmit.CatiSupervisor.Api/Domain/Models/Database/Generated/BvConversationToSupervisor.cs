using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvConversationToSupervisor
{
    public string SupervisorName { get; set; }

    public int ConversationId { get; set; }

    public int? LastReadMessageId { get; set; }

    public bool IsSubscribed { get; set; }

    public virtual BvConversations Conversation { get; set; }

    public virtual BvConversationMessages LastReadMessage { get; set; }
}
