using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    public interface IFilterService
    {
        string GenerateSqlWithSelect(
            SqlFilter filter,
            int surveySid,
            int stateGroupID,
            FilterGenerateMode mode,
            RangingArgs rangingArgs,
            ReplicatedColumn[] replicatedColumns,
            out string counterQuery);

        string GenerateSqlWithSelect(
            SqlFilter filter,
            int stateGroupID,
            int stateGroupSid,
            FilterGenerateMode mode);

        SqlFilter ExtendFilter(SqlFilter filter, IEnumerable<SqlCondition> conditions);
    }
}