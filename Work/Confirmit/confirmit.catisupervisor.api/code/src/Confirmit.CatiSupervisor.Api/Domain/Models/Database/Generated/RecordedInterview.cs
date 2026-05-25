using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated
{
    //generated BvSpGetDeferredMonitoringListPageEntity
    public class RecordedInterview
    {
        public int? ID { get; set; }
        public int? PersonSID { get; set; }
        public int? SurveySID { get; set; }
        public bool? HasAudio { get; set; }
        public int? InterviewID { get; set; }
        public int? ExtendedStatus { get; set; }
        public string ExtendedStatusName { get; set; }
        public DateTime? TimeStamp { get; set; }
        public string SurveyName { get; set; }
        public string SurveyConfirmitName { get; set; }
        public string PersonLogin { get; set; }
        public string PersonName { get; set; }
        public string RespondentName { get; set; }
        public string TelephoneNumber { get; set; }
        public int? CallCenterId { get; set; }
        public string CallCenterName { get; set; }
        public int? InterviewDuration { get; set; }
        public bool IsOldInterface { get; set; }
        public bool IsRetained { get; set; }
        public string Comment { get; set; }
    }
}
