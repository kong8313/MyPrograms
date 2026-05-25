namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class UpdateChatInfo
    {
        public int CallCenterId { get; set; }
        public int? ChatId { get; set; }
        public bool IsResolved { get; set; }
    }
}
