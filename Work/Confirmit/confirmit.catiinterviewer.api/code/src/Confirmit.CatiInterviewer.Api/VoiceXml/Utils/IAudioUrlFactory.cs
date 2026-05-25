namespace Confirmit.CatiInterviewer.Api.VoiceXml.Utils
{
    public interface IAudioUrlFactory
    {
        string Create(int companyId, string projectId, string questionId, string langId);
    }
}