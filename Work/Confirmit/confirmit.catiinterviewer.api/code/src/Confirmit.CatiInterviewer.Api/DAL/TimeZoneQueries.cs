using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class TimezoneQueries: ITimezoneQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public TimezoneQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<IEnumerable<CustomTimezone>> GetActiveTimezones(int companyId)
        {
            var query = @"SELECT 
                ID, 
                Name, 
                Bias,
                DaylightType,
                StandardName,
                StandardStart,
                StandardDayOfWeek,
                StandardBias,
                DaylightName,
                DaylightStart,
                DaylightDayOfWeek,
                DaylightBias 
                FROM BvTimezone";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<CustomTimezone>(query);
            }
        }

        public async Task<TimeZoneData> GetById(int companyId, int timeZoneId)
        {
            var query = @"SELECT Id, Name, Bias FROM BvTimezone WHERE Id=@id";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<TimeZoneData>(query, new { Id = timeZoneId });
            }
        }
    }
}
