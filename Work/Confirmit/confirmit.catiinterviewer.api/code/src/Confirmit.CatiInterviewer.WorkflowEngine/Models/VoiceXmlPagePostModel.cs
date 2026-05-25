using System.Collections.Generic;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class VoiceXmlPagePostModel
{
    [JsonProperty(PropertyName = "companyId")]
    public int CompanyId { get; set; }

    [JsonProperty(PropertyName = "projectId")]
    public string ProjectId { get; set; }

    [JsonProperty(PropertyName = "interviewId")]
    public int? InterviewId { get; set; }

    [JsonProperty(PropertyName = "callId")]
    public int? CallId { get; set; }

    [JsonProperty(PropertyName = "interviewerId")]
    public int? InterviewerId { get; set; }

    [JsonProperty(PropertyName = "sid")]
    public string Sid { get; set; }

    [JsonProperty(PropertyName = "settingsModel")]
    public SettingsModel SettingsModel { get; set; }

    [JsonProperty(PropertyName = "variables")]
    public IList<VoiceXmlVariableModel> Variables { get; set; }
}