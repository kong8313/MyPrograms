using System;
using System.Data;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public class AlertQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public AlertQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task AggregateSurveyProcessDelta(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await using var transaction = await connection.BeginTransactionAsync();

            var procedure = "BvSpAggregateSurveyProcessDelta";
            await connection.QueryAsync(procedure, commandType: CommandType.StoredProcedure, transaction: transaction);

            await transaction.CommitAsync();
        }

        public async Task BvSpSampleStatusSummaryProcessDeltaAdapter(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await using var transaction = await connection.BeginTransactionAsync();

            var procedure = "BvSpSampleStatusSummaryProcessDelta";
            await connection.QueryAsync(procedure, commandType: CommandType.StoredProcedure, transaction: transaction);

            await transaction.CommitAsync();
        }

        public async Task RecalculateAll(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await using var transaction = await connection.BeginTransactionAsync();

            var procedure = "BvSpAlert_RecalculateAll";
            var parameters = new { Now = DateTime.UtcNow };
            await connection.QueryAsync(procedure, parameters, commandTimeout: 5 * 60, commandType: CommandType.StoredProcedure, transaction: transaction);

            await transaction.CommitAsync();
        }

        public async Task RecalculateAppointment(int companyId, int shortInterval, int longInterval, int timezoneId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await using var transaction = await connection.BeginTransactionAsync();

            var procedure = "BvSpAlert_RecalculateAppointment";
            var parameters = new
            {
                AppointmentAlert_ShortInterval = shortInterval,
                AppointmentAlert_LongInterval = longInterval,
                @defaultTimeZone = timezoneId
            };
            await connection.QueryAsync(procedure, parameters, commandType: CommandType.StoredProcedure, transaction: transaction);

            await transaction.CommitAsync();
        }
    }
}
