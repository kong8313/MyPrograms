using System;

namespace Confirmit.CATI.Monitoring.Common.StateData
{
    class MonitoringNotPermittedStateData : BaseStateData
    {
        public string SurveyName { get; set; }
        public string SurveyId { get; set; }
        public int InterviewId { get; set; }
        public string Position { get; set; }
        public DateTime? TimeCallDelivered { get; set; }
    }
}
