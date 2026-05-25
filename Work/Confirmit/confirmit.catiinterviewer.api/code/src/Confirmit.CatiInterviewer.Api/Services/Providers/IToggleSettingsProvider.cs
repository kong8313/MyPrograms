namespace Confirmit.CatiInterviewer.Api.Services.Providers;

public interface IToggleSettingsProvider
{
    bool GetUseNewDialerApiEnabled(int companyId);
    bool GetReadInterviewLanguageDirectly(int companyId);
    bool GetEnforceCatiHostNameForSurveys(int companyId);
    bool IsIvrEnabled(int companyId);
    bool IvrThread(int companyId);
    bool BvSvyScheduleDeadlockReduction(int companyId);
    bool SendConsoleStateInRmqPayload(int companyId);
}