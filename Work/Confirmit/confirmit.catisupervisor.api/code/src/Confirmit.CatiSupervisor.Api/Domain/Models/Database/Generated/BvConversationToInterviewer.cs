using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvConversationToInterviewer
{
    public int InterviewerId { get; set; }

    public int ConversationId { get; set; }

    public int? LastReadMessageId { get; set; }

    public virtual BvConversations Conversation { get; set; }

    public virtual BvConversationMessages LastReadMessage { get; set; }
}
