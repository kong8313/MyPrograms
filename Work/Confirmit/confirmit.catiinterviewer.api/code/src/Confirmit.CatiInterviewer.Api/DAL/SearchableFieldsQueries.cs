using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class SearchableFieldsQueries(ISqlConnectionProvider _sqlConnectionProvider) : ISearchableFieldsQueries
    {
        public async Task<IEnumerable<string>> GetEnabledFieldsToFilterDataTable(int companyId, int surveyId)
        {
            var query = @"
                SELECT IIF(IsSystem = 0, 'var_' + FieldName, FieldName) AS FieldName 
                FROM [BvSearchableFieldsOrdered] 
                WHERE [SurveyId] = @SurveyId AND [IsEnabled] = 1 
                ORDER BY [OrderNumber]";
            
            return await GetFields(companyId, surveyId, query);
        }
        
        public async Task<List<string>> GetEnabledSystemFields(int companyId, int surveyId)
        {
            return (await GetEnabledFields(companyId, surveyId, 1)).ToList();
        }
        
        public async Task<IEnumerable<string>> GetEnabledVariableFields(int companyId, int surveyId)
        {
            return await GetEnabledFields(companyId, surveyId, 0);
        }

        private async Task<IEnumerable<string>> GetEnabledFields(int companyId, int surveyId, byte isSystem)
        {
            var query = @$"
                SELECT [FieldName] 
                FROM [BvSearchableFieldsOrdered] 
                WHERE [SurveyId] = @SurveyId AND [IsEnabled] = 1  AND [IsSystem] = {isSystem} 
                ORDER BY [OrderNumber]";
            
            return await GetFields(companyId, surveyId, query);
        }

        private async Task<IEnumerable<string>> GetFields(int companyId, int surveyId, string query) 
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryAsync<string>(query, new { SurveyId = surveyId });
        }
    }
}
