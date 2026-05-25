using Confirmit.CatiInterviewer.Api.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class ChatPreviewData : ChatMessage
    {
        public bool IsOneWay { get; set; }
        public int ChatId { get; set; }
        public ChatCreatorType CreatorType { get; set; }
        public DateTime ChatCreationDate { get; set; }
    }
}
