using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public interface IDatabaseExpressionService
{
    List<DatabaseExpression> Parse(string filter);
}

public class DatabaseExpression
{
    public string ColumnName;
    public string Value;
    public string EscapedSqlColumnName;
}

