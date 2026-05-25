using System;
using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class ChatPreviewData : ChatMessageData
    {
        public int ChatId { get; set; }
        public string ChatTitle { get; set; }
        public bool IsWaitingResponseFromSupervisor { get; set; }
        public ChatCreatorType CreatorType { get; set; }
        public DateTime ChatCreationDate { get; set; }
        public bool IsResolved { get; set; }
    }
}
