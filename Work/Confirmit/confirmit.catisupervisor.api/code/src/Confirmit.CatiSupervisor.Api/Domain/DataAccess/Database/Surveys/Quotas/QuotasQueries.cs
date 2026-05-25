using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;

public class QuotasQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public QuotasQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
     public async Task<BvSurveyQuota> TryGetQuotaById(int companyId, int surveyId, int quotaId)
    {
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        return await TryGetQuotaById(surveyId, quotaId, connection, null);
    }

    public async Task<BvSurveyQuota> TryGetQuotaById(
        int surveyId, int quotaId, SqlConnection openedConnection, SqlTransaction transaction)
    {
        var query = "SELECT * FROM [BvSurveyQuota] WHERE [SurveyId] = @surveyId AND [QuotaId] = @quotaId";
        return await openedConnection.QuerySingleOrDefaultAsync<BvSurveyQuota>(query, new { surveyId, quotaId }, transaction);
    }

    public async Task MergeQuota(BvSurveyQuota entity, SqlConnection connection, DbTransaction transaction)
    {
        string mergeSql = @"
            MERGE dbo.[BvSurveyQuota] AS target
            USING
            (
                VALUES
                (
                    @SurveyId,
                    @QuotaId,
                    @Name,
                    @TableName,
                    @Email,
                    @IsFcd,
                    @IsOptimistic,
                    @XmlData
                )
            ) AS source
            (
                SurveyID,
                QuotaID,
                Name,
                TableName,
                Email,
                IsFCD,
                IsOptimistic,
                XmlData
            )
            ON
            (
                target.[SurveyID] = source.[SurveyID] AND
                target.[QuotaID] = source.[QuotaID]
            )
            WHEN MATCHED THEN UPDATE SET
                target.[Name] = source.[Name],
                target.[TableName] = source.[TableName],
                target.[Email] = source.[Email],
                target.[IsFCD] = source.[IsFCD],
                target.[IsOptimistic] = source.[IsOptimistic],
                target.[XmlData] = source.[XmlData]
            WHEN NOT MATCHED BY TARGET THEN INSERT
            (
                [SurveyID],
                [QuotaID],
                [Name],
                [TableName],
                [Email],
                [IsFCD],
                [IsOptimistic],
                [XmlData]
            )
            VALUES
            (
                SurveyID,
                QuotaID,
                Name,
                TableName,
                Email,
                IsFCD,
                IsOptimistic,
                XmlData
            );";
        
        await connection.QueryAsync(mergeSql, new 
            { entity.SurveyId, entity.QuotaId, entity.Name, entity.TableName, 
              entity.Email, entity.IsFcd, entity.IsOptimistic, entity.XmlData }, transaction);
    }

    public async Task<List<Quota>> GetQuotas(int companyId, int surveyId)
    {
        return (await GetSurveyQuotas(companyId, surveyId)).Select(q => new Quota()
        {
            Id = q.QuotaId,
            Name = q.Name,
            Table = q.TableName,
            Fields = ExtractFieldsFromXml(q.XmlData)
        }).ToList();
    }
    
    public async Task<List<BvSurveyQuota>> GetSurveyQuotas(int companyId, int surveyId)
    {
        var sql = "SELECT * FROM BvSurveyQuota WHERE SurveyID = @SurveyId";

        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            return (await conn.QueryAsync<BvSurveyQuota>(sql, new { SurveyId = surveyId })).ToList();
        }
    }

    private string[] ExtractFieldsFromXml(string xmlData)
    {
        if (string.IsNullOrWhiteSpace(xmlData))
            return new string[0];

        var xdoc = XDocument.Parse(xmlData);
        return xdoc.Descendants("FieldNames").Elements("string").Select(f => f.Value).ToArray();
    }
}