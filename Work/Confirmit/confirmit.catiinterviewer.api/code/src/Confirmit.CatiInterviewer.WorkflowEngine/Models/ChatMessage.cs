using System;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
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