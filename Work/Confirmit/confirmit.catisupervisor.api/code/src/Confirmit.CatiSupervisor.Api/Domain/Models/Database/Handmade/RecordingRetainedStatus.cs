namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade
{
    public class RecordingRetainedStatus
    {
        public string ProjectId { get; set; }
        public bool IsRetained { get; set; }
        public int SurveySID { get; set; }
        public int InterviewID { get; set; }
    }
}
