//==== DO NOT MODIFY THIS FILE ====
namespace Confirmit.CatiSupervisor.Api
{
    public static partial class DatabaseConfiguration
    {
        public static void ConfigureDatabase()
        {
            ConfigureDatabaseImpl();
        }

        static partial void ConfigureDatabaseImpl();

    }
}