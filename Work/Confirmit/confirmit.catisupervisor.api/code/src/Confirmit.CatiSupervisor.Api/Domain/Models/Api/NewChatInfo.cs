using System.ComponentModel.DataAnnotations;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class NewChatInfo
    {
        [Required]
        public int InterviewerId { get; set; }
        [Required]
        public string InitialMessage { get; set; }
        [Required]
        public string TitleForSupervisor { get; set; }
        [Required]
        public int CallCenterId { get; set; }
    }
}
