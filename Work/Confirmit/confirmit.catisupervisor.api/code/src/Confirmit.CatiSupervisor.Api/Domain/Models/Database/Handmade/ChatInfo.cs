using System;
using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade
{
    public class ChatInfo
    {
        public DateTime CreationDate { get; set; }
        public ChatCreatorType CreatorType { get; set; }

    }
}
