using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class Assignment
    {
        public Assignment() { }

        public Assignment(AssignmentQueries.InterviewerAssignment assigmnent)
        {
            SurveyId = assigmnent.SurveyId;
            ProjectId = assigmnent.ProjectId;
            SurveyName = assigmnent.SurveyName;
            ResourceId = assigmnent.ResourceId;
            ResourceName = assigmnent.ResourceName;
            Type = assigmnent.Type;
            Count = assigmnent.Count;
        }

        public int SurveyId { get; set; }
        public string ProjectId { get; set; }
        public string SurveyName { get; set; }
        public int ResourceId { get; set; }
        public string ResourceName { get; set; }
        public int Type { get; set; }
        public int Count { get; set; }
    }
}