using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model
{
    public class Survey
    {
        public int Id { get; set; }
        public string ProjectId { get; set; }
        public string Name { get; set; }
        public int ScheduleId { get; set; }
        public SurveyState State { get; set; }
        public InboundSurveyBehavior InboundCallBehavior { get; set; }
        public string ClusteredQuotaName { get; set; }
        public int ClusteredQuotaThreshold { get; set; }
    }
}