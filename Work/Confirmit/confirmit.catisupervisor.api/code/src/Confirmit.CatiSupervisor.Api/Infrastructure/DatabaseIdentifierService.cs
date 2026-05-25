namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public class DatabaseIdentifierService : IDatabaseIdentifierService
{
    public string GetEscapedIdentifier(string identifier)
    {
        return "[" + identifier.Replace("]", "]]") + "]";
    }
}