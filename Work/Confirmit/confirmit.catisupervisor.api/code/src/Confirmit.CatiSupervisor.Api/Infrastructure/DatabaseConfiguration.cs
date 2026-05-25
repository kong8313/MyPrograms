using Confirmit.Configuration;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    internal static class DatabaseConfiguration
    {
        public static string PrimarySqlInstance => ConfigSettings.SqlServerName;

        public static string DatabaseIdentity => ConfirmitConfiguration.SqlSettings.DeployC;
    }
}
