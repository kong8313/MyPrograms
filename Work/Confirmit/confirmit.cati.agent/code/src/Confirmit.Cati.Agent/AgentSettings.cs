//Feel free to modify this file.
namespace Confirmit.Cati.Agent;

/// <summary>
/// All agent settings. This class can be extended with new settings needed by the agent.
/// All settings needs to be added with the Confirmit:Agent prefix and can then be passed into the agent as command line arguments, environment variables and from the appsettings.json file
/// CommandLine usage: dotnet Confirmit.Cati.Agent.dll --Confirmit:Agent:AgentId=name123 --Confirmit:Agent:MonitorFolder=c:\temp
/// Environment variables: Confirmit__Agent__AgentId and Confirmit__Agent__MonitorFolder can be set as environment variables instead of as command line arguments
/// </summary>
public class AgentSettings
{
    public string AgentId { get; set; }
    public string MonitorFolder { get; set; }
}