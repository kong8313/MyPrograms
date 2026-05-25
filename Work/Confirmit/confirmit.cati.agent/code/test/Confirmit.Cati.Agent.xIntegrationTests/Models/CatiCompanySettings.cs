namespace Confirmit.Cati.Agent.xIntegrationTests.Models;

public class CatiCompanySettings
{
    public bool TelephonyEnabled { get; set; }
    public bool PredictiveDiallingEnabled { get; set; }
    public string CatiCompanyIdentifier { get; set; }
    public int MaxConcurrentInterviewers { get; set; }
    public int MaxIvrAgents { get; set; }
}