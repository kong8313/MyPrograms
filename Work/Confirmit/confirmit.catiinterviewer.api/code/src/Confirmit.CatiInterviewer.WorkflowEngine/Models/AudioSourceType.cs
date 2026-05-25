namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public enum AudioSourceType
    {
        /// <summary> Text for TTS engine </summary>
        Text = 1,
        /// <summary> VoiceXML </summary>
        VoiceXml = 2,
        /// <summary> URL to get VoiceXml file from </summary>
        VoiceXmlUrl = 3,
        /// <summary> URL to get audio file from </summary>
        AudioUrl = 4
    }
}