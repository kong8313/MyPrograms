using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class ChatMessageData
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Body { get; set; }
        public string SenderFullName { get; set; }
        public bool? IsSeen { get; set; }
        public bool IsSenderSelf { get; set; }
    }
}
