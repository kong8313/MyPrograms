namespace Confirmit.Cati.Agent.Infrastructure.Settings;

public interface IBackgroundTasksSettingsProvider
{
    bool IsCompanySuspended(int companyId);
}