using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class TimezoneManagementService
    {
        private readonly TimezoneQueries _timezoneQueries;
        private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;

        public TimezoneManagementService(TimezoneQueries timezoneQueries, SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher)
        {
            _timezoneQueries = timezoneQueries;
            _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
        }

        public async Task ActivateTimezone(int companyId, int timezoneId)
        {
            await _timezoneQueries.ActivateTimezone(companyId, timezoneId);
            _sqlTableUpdatedMessagePublisher.PublishBvTimezoneUpdated(companyId);
        }
    }
}