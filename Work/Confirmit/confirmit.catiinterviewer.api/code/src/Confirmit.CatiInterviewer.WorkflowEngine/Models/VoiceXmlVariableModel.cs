using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class VoiceXmlVariableModel
{

    [JsonProperty(PropertyName = "name")]
    public string Name { get; set; }

    [JsonProperty(PropertyName = "value")]
    public string Value { get; set; }
    
}