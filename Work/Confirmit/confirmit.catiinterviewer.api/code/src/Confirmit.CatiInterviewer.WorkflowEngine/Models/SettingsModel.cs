using System.Collections.Generic;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class SettingsModel
{
    
    [JsonProperty(PropertyName = "termChar")]
    public string TermChar { get; set; }

    [JsonProperty(PropertyName = "recordType")]
    public string RecordType { get; set; }

    [JsonProperty(PropertyName = "beep")]
    public bool? Beep { get; set; }

    [JsonProperty(PropertyName = "maxTime")]
    public int? MaxTime { get; set; }

    [JsonProperty(PropertyName = "finalSilence")]
    public int? FinalSilence { get; set; }

    [JsonProperty(PropertyName = "dtmfTerm")]
    public bool? DtmfTerm { get; set; }

    [JsonProperty(PropertyName = "languageSpecificSettings")]
    public IList<LanguageSpecificSettingsModel> LanguageSpecificSettings { get; set; }
}