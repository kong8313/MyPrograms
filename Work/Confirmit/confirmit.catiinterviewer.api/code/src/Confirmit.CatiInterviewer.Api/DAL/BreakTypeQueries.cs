using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class BreakTypeQueries: IBreakTypeQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public BreakTypeQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<IEnumerable<BreakType>> GetAllAsync(int companyId)
        {
            const string query = "SELECT * FROM BvBreakType";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<BreakType>(query);
            }
        }
    }
}
