using System;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    [Serializable]
    public class VoiceXmlPageModel
    {
        [JsonProperty(PropertyName = "isLastPage")]
        public bool IsLastPage { get; set; }

        [JsonProperty(PropertyName = "voiceXml")]
        public string VoiceXml { get; set; }

        [JsonProperty(PropertyName = "status")]
        public string Status { get; set; }

        [JsonProperty(PropertyName = "its")]
        public string Its { get; set; }

        [JsonProperty(PropertyName = "duration")]
        public int Duration { get; set; }

        [JsonProperty(PropertyName = "transferConfiguration")]
        public CatiCallTransferConfiguration TransferConfiguration { get; set; }
    }

    [Serializable]
    public class CatiCallTransferConfiguration
    {
        [JsonProperty(PropertyName = "type")]
        public CatiCallTransferType Type { get; set; }

        [JsonProperty(PropertyName = "transferTarget")]
        public string TransferTarget { get; set; }
    }

    [Serializable]
    public enum CatiCallTransferType
    {
        InternalCold = 0,
        InternalWarm = 1,
        ExternalWarm = 3,
    }
}
