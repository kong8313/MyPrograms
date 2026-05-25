using System.ComponentModel.DataAnnotations;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model
{
    public class SurveyAssignmentListItem
    {
        [Key]
        public int PersonId { get; set; }
        public int SurveyId { get; set; }
        public string Name { get; set; }
        public int Type { get; set; }
        public int AssignmentLevel { get; set; }
        public int AssignedCallsCount { get; set; }
    }
}