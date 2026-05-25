using Confirmit.CatiInterviewer.Api.Services.Providers;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

public class StubIToggleSettingsProvider : IToggleSettingsProvider
{
    public bool GetRabbitMqCacheInvalidationEnabled(int companyId)
    {
        return false;
    }

    public bool GetReadInterviewLanguageDirectly(int companyId)
    {
        return true;
    }

    public bool GetEnforceCatiHostNameForSurveys(int companyId)
    {
        return false;
    }

    public bool IsIvrEnabled(int companyId)
    {
        throw new System.NotImplementedException();
    }

    public bool IvrThread(int companyId)
    {
        throw new System.NotImplementedException();
    }

    public bool BvSvyScheduleDeadlockReduction(int companyId)
    {
        return false;
    }

    public bool GetUseNewDialerApiEnabled(int companyId)
    {
        return true;
    }

    public bool SendConsoleStateInRmqPayload(int companyId)
    {
        return false;
    }
}