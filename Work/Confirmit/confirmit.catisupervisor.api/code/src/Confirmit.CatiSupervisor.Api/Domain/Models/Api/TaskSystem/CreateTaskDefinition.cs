namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.TaskSystem;

public class CreateTaskDefinition
{
    public int TaskTypeId { get; set; }
    public string ProjectId { get; set; }
    public string CmdLine { get; set; }
    public bool IsConverted { get; set; }
    public string CreatedByUserId { get; set; }
    public string UserId { get; set; }
    public int CompanyId { get; set; }
    public string UserComment { get; set; }
    public RecurrencePattern RecurrencePattern { get; set; }
    public int Id { get; set; }
    public int HubId { get; set; }
}