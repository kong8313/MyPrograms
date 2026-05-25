using Confirmit.CatiSupervisor.Api.Common.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation
{
    public class SqlFilterService
    {
        private readonly SqlFilterProvider _sqlFilterProvider;

        public SqlFilterService(SqlFilterProvider sqlFilterProvider)
        {
            _sqlFilterProvider = sqlFilterProvider;
        }

        public BaseQuery GenerateQuery(SqlFilter filter,
            int surveySid,
            int stateGroupId)
        {
            BaseQuery query = new InterviewsStatesQuery(surveySid, stateGroupId);

            TableTypes usedFusionTables = 0;

            //Get filter from BE and get list of cf variables.
            //It used only for custom filters.
            //Because all filtration for default filter is in template
            if (filter != null)
            {
                usedFusionTables = filter.GetUsedTables();

                query.AddWhereParameter(filter);
            }

            //add joins on fusion tables, which don't exist in default query
            query.AddMissingJoin(usedFusionTables);

            return query;
        }
        public async Task<SqlFilter> GetExtendedFilter(int? filterId, int surveyId, IEnumerable<SqlCondition> conditions)
        {
            var filter = await _sqlFilterProvider.TryToGetFilter(filterId, surveyId);

            if (conditions.Count() == 0)
            {
                return filter;
            }

            var result = ExtendFilter(filter, conditions);

            return result;
        }

        public async Task<int> AddTempFilter(SqlFilter filter, int surveyId)
        {
            if (filter == null)
                return 0;
            
            return await _sqlFilterProvider.AddTempFilter(filter, surveyId);
        }

        public SqlFilter ExtendFilter(SqlFilter filter, IEnumerable<SqlCondition> conditions)
        {
            if (filter == null)
            {
                var result = new SqlFilter(AndOrOperator.And);
                result.Conditions.AddRange(conditions);
                return result;
            }

            if (filter.AndOrOperator == AndOrOperator.And)
            {
                var result = filter.Clone();
                result.Conditions.AddRange(conditions);
                return result;
            }
            else
            {
                var result = new SqlFilter(AndOrOperator.And);
                result.SubFilters.Add(filter);
                result.Conditions.AddRange(conditions);
                return result;
            }
        }
    }
}