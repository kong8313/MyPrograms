using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class SurveyVariablesFilterService
{
    private readonly ReplicationColumnsQueries _replicationColumnsQueries;

    public SurveyVariablesFilterService(ReplicationColumnsQueries replicationColumnsQueries)
    {
        _replicationColumnsQueries = replicationColumnsQueries;
    }

    public async Task<string> GetSurveyVariablesFilterString(int surveyId, IEnumerable<SurveyVariable> surveyVariables)
    {
        var filterVariables = new List<string>();
        var columns = await _replicationColumnsQueries.GetBySurveyId(surveyId);
        foreach (var variable in surveyVariables)
        {
            var column = columns.FirstOrDefault(x => x.ColumnName.Equals(variable.Name, StringComparison.OrdinalIgnoreCase));
            if (column == null)
                throw new ApiException(HttpStatusCode.BadRequest, $"survey variable '{variable.Name}' is not available for filtering");

            string value;
            if (IsNumberSqlType((SqlDataType)column.ColumnType))
            {
                if (!decimal.TryParse(variable.Value, out var numericValue))
                    throw new ApiException(HttpStatusCode.BadRequest, $"invalid value '{variable.Value}' for numeric variable {variable.Name}");

                value = numericValue.ToString(CultureInfo.InvariantCulture);
            }
            else
                value = $"'{GetSqlInjectionSafeString(variable.Value)}'";

            filterVariables.Add($"{variable.Name} = {value}");
        }

        return StringService.Join(" AND ", filterVariables);
    }

    private string GetSqlInjectionSafeString(string str)
    {
        return str.Replace("'", "''");
    }

    private bool IsNumberSqlType(SqlDataType type)
    {
        switch (type)
        {
            case SqlDataType.Bit:
            case SqlDataType.Decimal:
            case SqlDataType.Float:
            case SqlDataType.Int:
            case SqlDataType.SmallInt:
            case SqlDataType.BigInt:
            case SqlDataType.TinyInt:
                return true;
            default:
                return false;
        }
    }
}