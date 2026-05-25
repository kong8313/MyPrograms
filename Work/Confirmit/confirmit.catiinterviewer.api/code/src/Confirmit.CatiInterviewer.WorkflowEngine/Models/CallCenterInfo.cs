namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class CallCenterInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DialerId { get; set; }
        public int[] DialerIds { get; set; }
        public int LocalTimezoneId { get; set; }
    }
}
