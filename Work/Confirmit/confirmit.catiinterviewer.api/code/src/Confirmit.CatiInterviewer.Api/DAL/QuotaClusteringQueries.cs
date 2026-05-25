using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class QuotaClusteringQueries : IQuotaClusteringQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public QuotaClusteringQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<bool> IncrementLiveInterviewsCountForQuotaCell(int companyId, int surveyId, int callId, bool force)
        {
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SurveyID", surveyId, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@CallId", callId, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@Force", force, DbType.Boolean, ParameterDirection.Input);
                parameters.Add("@ReturnValue", DbType.Boolean, direction: ParameterDirection.ReturnValue);

                await connection.ExecuteAsync("BvSpCluster_TryIncrenent", parameters, commandType: CommandType.StoredProcedure);
                return parameters.Get<int>("@ReturnValue") > 0;
            }
        }
    }
}