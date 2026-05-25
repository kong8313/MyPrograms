using Confirmit.NetCore.Rest.Resource;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class InterviewsListItem : InterviewsListItemBase, IHyperMediaResource
    {
        [Key]
        new public int InterviewId { get; set; }
        [NotMapped]
        [JsonProperty("confirmitVariables")]
        public Links Links { get; set; }
    }
}
