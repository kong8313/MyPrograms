namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit.Model
{
    public class CallCenterInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsDefault { get; set; }
        public bool CanBeDeleted { get; set; }
        public int LocalTimezoneId { get; set; }
        public int DialerId { get; set; }
        public bool HidePii { get; set; }
    }

    public class NewCallCenterModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int LocalTimezoneId { get; set; }
        public int DialerId { get; set; }
        public bool HidePii { get; set; }
    }
}