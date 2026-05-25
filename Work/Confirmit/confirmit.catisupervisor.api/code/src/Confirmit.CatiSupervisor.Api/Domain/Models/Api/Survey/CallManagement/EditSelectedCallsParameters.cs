namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

public class EditSelectedCallsParameters : CallProperties
{
    public int[] Ids { get; set; }    
}