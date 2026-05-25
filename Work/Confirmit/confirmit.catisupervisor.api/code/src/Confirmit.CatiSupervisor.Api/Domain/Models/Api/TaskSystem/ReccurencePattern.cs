namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.TaskSystem;

public class RecurrencePattern
{
    public int MaxInstances { get; set; }
    public bool IsActive { get; set; }
    public int StartCode { get; set; }
    public int EndCode { get; set; }
}