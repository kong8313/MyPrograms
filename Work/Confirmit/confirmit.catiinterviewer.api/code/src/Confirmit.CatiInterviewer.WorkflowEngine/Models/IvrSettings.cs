namespace Confirmit.CatiInterviewer.Api.DAL.Models;

public class IvrSettings
{
    public int LanguageId { get; set; }
    public string LanguageDescription { get; set; }
    public string WrongInputAudioUrl { get; set; }
    public string WrongInputText { get; set; }
    public string WrongInputExitAudioUrl { get; set; }
    public string WrongInputExitText { get; set; }
}