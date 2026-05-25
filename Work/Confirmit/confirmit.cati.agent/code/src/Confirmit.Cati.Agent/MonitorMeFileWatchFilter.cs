//==== DO NOT MODIFY THIS FILE ====
using Microsoft.Extensions.Options;

namespace Confirmit.Cati.Agent;

internal class MonitorMeFileWatchFilter(
    IOptions<AgentSettings> agentSettings) 
    : IFileWatchFilter
{
    private readonly AgentSettings _agentSettings 
        = agentSettings.Value;

    public string Filter => $"{_agentSettings.AgentId}.monitor";
}