using System.Linq;

namespace Confirmit.Cati.Agent.Infrastructure.Settings;

public class BackgroundTasksSettingsProvider : IBackgroundTasksSettingsProvider
{
    private bool SuspendStartingAsyncOperations => Configuration.ConfirmitConfiguration.GetBoolValue("SuspendStartingAsyncOperations", false);
    private string SuspendStartingAsyncOperationsAllowCompanies => Configuration.ConfirmitConfiguration.GetStringValue("SuspendStartingAsyncOperationsAllowCompanies", "");

    public bool IsCompanySuspended(int companyId)
    {
        if (!SuspendStartingAsyncOperations)
            return false;

        var companies = SuspendStartingAsyncOperationsAllowCompanies.Split(',').Where(x => int.TryParse(x, out _)).Select(int.Parse);

        return !companies.Contains(companyId);
    }
}