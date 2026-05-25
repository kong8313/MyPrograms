using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public string Body { get; set; }
        public DateTime CreateTime { get; set; }
        public string Source { get; set; }
        public bool? IsSeen { get; set; }
        public bool IsSenderSelf { get; set; }
    }
}
