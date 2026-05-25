using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvConversationMessages
{
    public int Id { get; set; }

    public int ConversationId { get; set; }

    public DateTime Date { get; set; }

    public string Body { get; set; }

    public bool SenderType { get; set; }

    public string SenderId { get; set; }

    public string SenderFullName { get; set; }

    public virtual ICollection<BvConversationToInterviewer> BvConversationToInterviewer { get; set; } = new List<BvConversationToInterviewer>();

    public virtual ICollection<BvConversationToSupervisor> BvConversationToSupervisor { get; set; } = new List<BvConversationToSupervisor>();

    public virtual BvConversations Conversation { get; set; }
}
