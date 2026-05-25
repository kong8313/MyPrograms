using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class HistoryCustomFieldsQueries : IHistoryCustomFieldsQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public HistoryCustomFieldsQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<List<HistoryCustomField>> GetActiveCustomFieldsAsync(int companyId)
        {
            var query = @"
                SELECT 
                    Id,
                    SourceTable,
                    SourceFieldName,
                    IsActive,
                    '' as Value
                FROM BvHistoryCustomFields
                WHERE IsActive = 1";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var result = await connection.QueryAsync<HistoryCustomField>(query);
                return result.ToList();
            }
        }
    }
}
