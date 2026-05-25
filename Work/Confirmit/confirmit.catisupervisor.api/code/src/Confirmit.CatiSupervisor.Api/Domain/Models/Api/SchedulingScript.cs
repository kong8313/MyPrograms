namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class SchedulingScript
    {
        public int ScheduleId { get; set; }
        public string Name { get; set; }
        public bool IsLaunched { get; set; }
    }

    public class CreateSchedulingScriptModel
    {
        public string Name { get; set; }
        public string Xml { get; set; }
        public int? DesignStateGroupId { get; set; }
    }
}
