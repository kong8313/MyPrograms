using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;

public class CatiInterviewsQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    
    public CatiInterviewsQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task<CatiInterview[]> GetCatiInterviews(
        int companyId, string query, List<DatabaseExpression> parsedFilter, SqlParameter[] parameters)
    {
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        
        await using var command = connection.CreateCommand();
        command.CommandText = query;
        command.CommandType = CommandType.Text;
        command.Parameters.AddRange(parameters);
        
        await using var reader = await command.ExecuteReaderAsync();
        var results = new List<CatiInterview>();

        while (await reader.ReadAsync())
        {
            var readerForSelect = reader;
            var result = new CatiInterview
            {
                ProjectId = (string)reader["ProjectId"],
                RespondentId = (int)reader["InterviewId"],
                RespondentName = reader["RespondentName"] as string,
                TelephoneNumber = reader["TelephoneNumber"] as string,
                Filters = string.Join(",", parsedFilter.Select(e => $"{e.ColumnName}={readerForSelect[e.ColumnName]}"))
            };

            results.Add(result);
        }

        return results.ToArray();
    }

    public async Task<CatiInterview[]> GetCatiInterviews(int companyId, List<LinkedChainItem> chain)
    {
        var interviews = BvInterviewTypeOrderedAdapter.CreateTable(chain.Select(x =>
            new BvInterviewTypeOrderedEntity
            {
                OrderId = x.Id, 
                IID = x.InterviewId, 
                SurveySid = x.SurveyId
            }));
                
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId) ;
        string sql = "EXEC BvSpGetInterviews @Interviews";
        var result = await connection.QueryAsync<BvSpGetInterviewsEntity>(sql, new { Interviews = interviews.AsTableValuedParameter("BvInterviewTypeOrdered") }, commandType: CommandType.Text);
        
        return result
            .Select(x => new CatiInterview
            {
                ProjectId = x.ProjectId, 
                RespondentId = x.InterviewId ?? 0,
                RespondentName = x.RespondentName, 
                TelephoneNumber = x.TelephoneNumber, 
                Filters = null
            }).ToArray();
    }
}