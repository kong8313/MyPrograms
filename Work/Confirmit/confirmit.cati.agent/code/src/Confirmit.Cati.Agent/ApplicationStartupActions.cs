//==== DO NOT MODIFY THIS FILE ====
namespace Confirmit.Cati.Agent;

internal static partial class ApplicationStartupActions
{
    public static void UpdateDatabase() => UpdateDatabaseImpl();

    /// <summary>
    /// Implement this in another file to run database update code on startup
    /// </summary>
    static partial void UpdateDatabaseImpl();
}