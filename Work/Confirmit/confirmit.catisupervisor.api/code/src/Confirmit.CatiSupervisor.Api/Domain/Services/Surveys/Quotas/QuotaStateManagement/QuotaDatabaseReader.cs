using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Quota;

public class QuotaDatabaseReader
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public QuotaDatabaseReader(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<IEnumerable<string>> GetAllFields(int companyId, int surveySid)
    {
        var selectFieldNamesSql =
            @"SELECT [XmlData] 
              FROM dbo.[BvSurveyQuota]
              WHERE [SurveyID] = @SurveyID";
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var reader = await connection.ExecuteReaderAsync(selectFieldNamesSql, new { SurveyID = surveySid });
        var table = new DataTable();
        table.Load(reader);
        
        var result = new List<string>();
        foreach (DataRow row in table.Rows)
        {
            var xmlData = XmlSerialization.Deserialize<QuotaData>((string)row["XmlData"]);
            result.AddRange(xmlData.FieldNames);
        }

        return result.Distinct();
    }

    public async Task<IEnumerable<ClrQuotaInfo>> GetQuotas(int companyId, int surveySid)
    {
        var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        return await GetQuotas(surveySid, connection, null);
    }

    public async Task<IEnumerable<ClrQuotaInfo>> GetQuotas(int surveySid, SqlConnection openedConnection, SqlTransaction transaction)
    {
        var selectFieldsSql =
            @"SELECT *, (case when IsFCD = 1 then 1 else 0 end) isFcdValue
                  FROM dbo.[BvSurveyQuota]
                  WHERE [SurveyID] = @SurveyID
                  ORDER BY [QuotaID]";
        await using var reader = await openedConnection.ExecuteReaderAsync(selectFieldsSql, new { SurveyID = surveySid }, transaction);
        var table = new DataTable();
        table.Load(reader);
    
        return from DataRow row in table.Rows
            select new ClrQuotaInfo
            {
                Id = (int)row["QuotaID"],
                Name = (string)row["Name"],
                TableName = (string)row["TableName"],
                IsFcd = (int)row["isFcdValue"] == 1,
                IsOptimistic = (bool)row["IsOptimistic"]
            };
    }

    public async Task<IEnumerable<string>> GetQuotaFields(int companyId, int surveySid, int quotaId)
    {
        var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        return await GetQuotaFields(surveySid, quotaId, connection, null);
    }

    public async Task<IEnumerable<string>> GetQuotaFields(
        int surveySid, int quotaId, SqlConnection openedConnection, SqlTransaction transaction)
    {
        //
        // Read quota fields info.
        // For it we should read data from quota_field in CF DB.
        // This table contains following data:
        // quotaid - id of quota
        // fieldname - field name is used in quota
        //
        var selectFieldNamesSql =
            @"SELECT [XmlData] 
              FROM dbo.[BvSurveyQuota]
              WHERE [SurveyID] = @SurveyID AND [QuotaID] = @QuotaID";
        
        var reader = await openedConnection.ExecuteReaderAsync(selectFieldNamesSql, 
            new { SurveyID = surveySid, QuotaID = quotaId }, transaction);
        var table = new DataTable();
        table.Load(reader);

        if (table.Rows.Count == 0 || table.Rows[0]["XmlData"] is DBNull || string.IsNullOrEmpty((string)table.Rows[0]["XmlData"]))
        {
            return Array.Empty<string>();
        }

        var xmlData = XmlSerialization.Deserialize<QuotaData>((string)table.Rows[0]["XmlData"]);
        return xmlData.FieldNames;
    }

    public async Task<Dictionary<string, HashSet<string>>> GetFieldPrecodes(
        int companyId, int surveySid, int quotaId)
    {
        var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        return await GetFieldPrecodes(surveySid, quotaId, connection, null);
    }

    public async Task<Dictionary<string, HashSet<string>>> GetFieldPrecodes(
        int surveySid, int quotaId, SqlConnection openedConnection, SqlTransaction transaction)
    {
        var selectFieldsSql =
          @"SELECT [XmlData] 
              FROM dbo.[BvSurveyQuotaCell]
              WHERE [SurveyID] = @SurveyID AND [QuotaID] = @QuotaID AND [CellID] > 0";
        
        var reader = await openedConnection.ExecuteReaderAsync(selectFieldsSql, 
            new { SurveyID = surveySid, QuotaID = quotaId }, transaction);
        var table = new DataTable();
        table.Load(reader);

        var availableValues = new Dictionary<string, HashSet<string>>();
        foreach (DataRow row in table.Rows)
        {
            var cellData = XmlSerialization.Deserialize<QuotaCellData>((string)row["XmlData"]);
            foreach (var fieldValue in cellData.FieldValues)
            {
                if (!availableValues.ContainsKey(fieldValue.Field))
                    availableValues.Add(fieldValue.Field, new HashSet<string>());

                availableValues[fieldValue.Field].Add(fieldValue.Value);
            }
        }

        return availableValues;
    }
    
    public async Task<IEnumerable<string>> GetFieldPrecodes(
        int surveySid, int quotaId, string fieldName, SqlConnection openedConnection, SqlTransaction transaction)
    {
        var selectFieldsSql =
            @"SELECT [XmlData] 
              FROM dbo.[BvSurveyQuotaCell]
              WHERE [SurveyID] = @SurveyID AND [QuotaID] = @QuotaID AND [CellID] > 0";
        
        var reader = await openedConnection.ExecuteReaderAsync(selectFieldsSql, 
            new { SurveyID = surveySid, QuotaID = quotaId }, transaction);
        var table = new DataTable();
        table.Load(reader);

        bool isUnrecordedPrecodeAdded = false;
        var keys = new List<string>();
        foreach (DataRow row in table.Rows)
        {
            var cellData = XmlSerialization.Deserialize<QuotaCellData>((string)row["XmlData"]);
            var value = cellData.FieldValues.FirstOrDefault(f => f.Field == fieldName)?.Value;
            if (value == null)
                isUnrecordedPrecodeAdded = true;
            keys.Add(value);
        }
        if (!isUnrecordedPrecodeAdded)
            keys.Add(null);

        return keys.Distinct();
    }

    public async Task<IEnumerable<QuotaCellInfo>> GetQuotaCells(
        int companyId, int surveySid, int quotaId, string[] fields, bool isSupportOptimisticQuota)
    {
        var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        return await GetQuotaCells(surveySid, quotaId, fields, isSupportOptimisticQuota, connection, null);
    }

    public async Task<IEnumerable<QuotaCellInfo>> GetQuotaCells(
        int surveySid, int quotaId, string[] fields, bool isSupportOptimisticQuota, 
        SqlConnection openedConnection, SqlTransaction transaction)
    {
        var selectFieldsSql =
            @"SELECT * 
              FROM dbo.[BvSurveyQuotaCell]
              WHERE [SurveyID] = @SurveyID AND [QuotaID] = @QuotaID";
        
        var reader = await openedConnection.ExecuteReaderAsync(selectFieldsSql, 
            new { SurveyID = surveySid, QuotaID = quotaId }, transaction);
        var table = new DataTable();
        table.Load(reader);

        var result = new List<QuotaCellInfo>();
        foreach (DataRow row in table.Rows)
        {
            var fieldValues = XmlSerialization.Deserialize<QuotaCellData>((string)row["XmlData"]).FieldValues;
            var cell = new QuotaCellInfo
            {
                Id = (int)row["CellID"],
                Counter = (int)row["Counter"],
                Limit = (int)row["Limit"],
                LiveCounter = isSupportOptimisticQuota ? (int)row["LiveCounter"] : 0,
                LiveLimit = isSupportOptimisticQuota ? (int)row["LiveLimit"] : (int)row["Limit"],
                IsDisabled = (bool)row["IsDisabled"],
                Key = fields.Select(x => fieldValues.FirstOrDefault(fv => fv.Field == x)?.Value).ToArray(),
                IsOpen = (bool)row["IsOpen"],
            };

            // skip load cells with unrecords
            if (cell.KeyUnrecordMask != 0)
                continue;

            result.Add(cell);
        }

        return result;
    }
}