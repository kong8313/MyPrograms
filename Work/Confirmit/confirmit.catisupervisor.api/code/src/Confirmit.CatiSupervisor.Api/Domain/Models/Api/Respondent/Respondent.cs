using System.ComponentModel.DataAnnotations;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Respondent
{
    public class Respondent
    {
        public string ProjectId { get; set; }

        [Required]
        public int RespondentId { get; set; }

        [Required]
        public int Its { get; set; }
    }
}