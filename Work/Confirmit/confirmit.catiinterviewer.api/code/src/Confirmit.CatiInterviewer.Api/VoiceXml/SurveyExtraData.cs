namespace Confirmit.CatiInterviewer.Api.VoiceXml
{
    public class SurveyExtraData
    {
        public string AudioUrl { get; set; }
        public bool IsAudioAvailable { get; set; }
        public string WrongInputAudioUrl { get; set; }
        public string WrongInputText { get; set; }
        public string WrongInputExitAudioUrl { get; set; }
        public string WrongInputExitText { get; set; }
        public string TermChar { get; set; }
        public string RecordType { get; set; }
        public string Beep { get; set; }
        public string MaxTime { get; set; }
        public string FinalSilence { get; set; }
        public string DtmfTerm { get; set; }

        public SurveyExtraData()
        {
            // Default values
            IsAudioAvailable = true;
        }
    }
}