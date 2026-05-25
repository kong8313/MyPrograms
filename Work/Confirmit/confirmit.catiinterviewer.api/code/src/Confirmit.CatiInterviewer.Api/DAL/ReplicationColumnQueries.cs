using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class ReplicationColumnQueries: IReplicationColumnQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public ReplicationColumnQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        private const string SelectQuery = "SELECT TableID as TableId, ColumnID as ColumnId, ColumnName, ColumnType, ColumnMaxLength FROM BvReplicationColumns";

        public async Task<IEnumerable<ReplicationColumn>> GetBySurveyId(int companyId, int surveyId)
        {
            var query = SelectQuery + " WHERE TableID in (SELECT ID FROM BvReplicationTables WHERE SurveySid = @SurveyId)";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ReplicationColumn>(query, new { SurveyId = surveyId });
            }
        }
    }
}
