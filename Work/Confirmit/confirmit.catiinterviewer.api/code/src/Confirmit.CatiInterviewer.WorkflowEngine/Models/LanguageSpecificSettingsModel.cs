using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models;

public class LanguageSpecificSettingsModel
{
    [JsonProperty(PropertyName = "languageId")]
    public int? LanguageId { get; set; }

    [JsonProperty(PropertyName = "wrongInputAudioUrl")]
    public string WrongInputAudioUrl { get; set; }

    [JsonProperty(PropertyName = "wrongInputText")]
    public string WrongInputText { get; set; }

    [JsonProperty(PropertyName = "wrongInputExitAudioUrl")]
    public string WrongInputExitAudioUrl { get; set; }

    [JsonProperty(PropertyName = "wrongInputExitText")]
    public string WrongInputExitText { get; set; }
}