using System.ComponentModel.DataAnnotations;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Feedback
{
    public class Feedback
    {
        [EmailAddress]
        [Required]
        public string ContactEmail { get; set; }

        [Required]
        public string ContactName { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string ProductArea { get; set; }

        [Required]
        public string Summary { get; set; }
    }
}