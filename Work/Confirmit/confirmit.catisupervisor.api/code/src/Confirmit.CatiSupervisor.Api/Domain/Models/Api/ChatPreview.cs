using System;
using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class ChatPreview : ChatMessage
    {
        public int ChatId { get; set; }
        public ChatCreatorType CreatorType { get; set; }
        public DateTime ChatCreationDate { get; set; }
    }
}
