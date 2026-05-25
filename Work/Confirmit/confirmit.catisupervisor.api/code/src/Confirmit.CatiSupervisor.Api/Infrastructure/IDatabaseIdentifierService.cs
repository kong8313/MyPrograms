namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public interface IDatabaseIdentifierService
{
    string GetEscapedIdentifier(string identifier);
}