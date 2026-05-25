using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.NetCore.Rest.Resource;
using System.ComponentModel.DataAnnotations;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey
{
    public class SurveyAssignmentListItem
    {
        [Key]
        public int PersonId { get; set; }
        public int SurveyId { get; set; }
        public string Name { get; set; }
        /// <summary>
        /// See <see cref="Confirmit.CatiSupervisor.Api.Common.Enums.AssignmentType"/> for possible values.
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// See <see cref="Confirmit.CatiSupervisor.Api.Common.Enums.AssignmentLevel"/> for possible values.
        /// </summary>
        public int AssignmentLevel { get; set; }
        public int AssignedCallsCount { get; set; }
    }
}