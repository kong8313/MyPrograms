using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using BvExternalTransferTelephoneNumberAssignment = Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade.BvExternalTransferTelephoneNumberAssignment;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class ExternalTransferTelephoneNumberQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly CatiDatabaseContext _databaseContext;

        public ExternalTransferTelephoneNumberQueries (CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<int> AddAsync(BvExternalTransferTelephoneNumber number)
        {
            var result = await _databaseContext.BvExternalTransferTelephoneNumber.AddAsync(number);
            await _databaseContext.SaveChangesAsync();
            return result.Entity.Id;
        }

        public async Task<IEnumerable<int>> GetAssignedSurveyIds(int companyId, int externalTransferTelephoneNumberId)
        {
            var query = "SELECT SurveyId FROM BvExternalTransferTelephoneNumberAssignment WHERE ExternalTransferTelephoneNumberId = @ExternalTransferTelephoneNumberId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<int>(query, new { ExternalTransferTelephoneNumberId = externalTransferTelephoneNumberId });
            }
        }

        public async Task<int> AddAssignmentAsync(BvExternalTransferTelephoneNumberAssignment entity)
        {
            var query = "INSERT INTO BvExternalTransferTelephoneNumberAssignment(ExternalTransferTelephoneNumberId, SurveyId) VALUES (@ExternalTransferTelephoneNumberId, @SurveyId)";
            return await _databaseContext.Database.ExecuteSqlRawAsync(query,
                    new SqlParameter("@ExternalTransferTelephoneNumberId", entity.ExternalTransferTelephoneNumberId),
                    new SqlParameter("@SurveyId", entity.SurveyId));
        }
    }
}
