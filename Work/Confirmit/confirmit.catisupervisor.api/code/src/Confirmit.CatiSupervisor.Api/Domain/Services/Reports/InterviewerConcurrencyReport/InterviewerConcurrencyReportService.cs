using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports
{
    public class InterviewerConcurrencyReportService : IInterviewerConcurrencyReportService
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly ICallCentersProvider _callCentersProvider;
        private readonly ITimezoneService _timezoneService;

        public InterviewerConcurrencyReportService(IUserInfoProvider userInfoProvider, ISqlConnectionProvider sqlConnectionProvider, ICallCentersProvider callCentersProvider, ITimezoneService timezoneService)
        {
            _userInfoProvider = userInfoProvider;
            _sqlConnectionProvider = sqlConnectionProvider;
            _callCentersProvider = callCentersProvider;
            _timezoneService = timezoneService;
        }

        public async Task<IEnumerable<LoginsCountModel>> GetConcurrentLogins(int companyId, DateTime from, DateTime to, int timeZoneBias, int? callCenterId)
        {
            var query = @"WITH
                            Sessions AS (
                            SELECT LoginTime, LogoutTime
                            FROM CatiInterviewerSessionHistory sh
                            WHERE LogoutTime IS NOT NULL AND CompanyId = @CompanyID AND LoginTime >= @FromDate AND LogoutTime <= @ToDate AND 
                                (CallCenterId = @CallCenterId OR @CallCenterId IS NULL)
                            ),
                            EventsWithIncrements (EventTime, Increment) AS (
                            SELECT LoginTime, 1 FROM Sessions
                            UNION ALL
                            SELECT LogoutTime, -1 FROM Sessions
                            ),
                            EventsWithCounts (EventTime, EventDate, ActiveSessions) AS (
                            SELECT
                            EventTime,
                            CAST(DATEADD(minute, -@Bias, EventTime) AS date) AS EventDate,
                            SUM(Increment) OVER (ORDER BY EventTime ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS ActiveSessions
                            FROM EventsWithIncrements
                            )
                            SELECT EventDate as Date, MAX(ActiveSessions) as Count
                            FROM EventsWithCounts
                            GROUP BY EventDate
                            ORDER BY EventDate";

            var connectionInfo = DbLib.GetConfirmlogConnectInfo();
            using (var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectionInfo))
            {
                return await connection.QueryAsync<LoginsCountModel>(query, new { CompanyID = companyId, FromDate = from, ToDate = to, Bias = timeZoneBias, CallCenterId = callCenterId });
            }
        }

        public async Task<IEnumerable<LoginsCountModel>> GetTotalLogins(int companyId, DateTime from, DateTime to, int tzBias, int? callCenterId)
        {
            var query = @"WITH 
                        logins AS (
	                        SELECT InterviewerId, CAST(DATEADD(minute, -@Bias, LoginTime) AS date) LoginDate
	                        FROM CatiInterviewerSessionHistory
	                        WHERE LogoutTime IS NOT NULL AND CompanyId = @CompanyID AND (LoginTime BETWEEN @FromDate AND @ToDate) AND 
                                (CallCenterId = @CallCenterId OR @CallCenterId IS NULL)
                            UNION ALL
                            SELECT InterviewerId, CAST(DATEADD(minute, -@Bias, LogoutTime) AS date) LoginDate
                            FROM CatiInterviewerSessionHistory
                            WHERE LogoutTime IS NOT NULL AND CompanyId = @CompanyID AND (LogoutTime BETWEEN @FromDate AND @ToDate) AND 
                                (CallCenterId = @CallCenterId OR @CallCenterId IS NULL)
                        ),
                        uniqLogins AS (
	                        SELECT LoginDate, InterviewerId
	                        FROM logins
	                        GROUP BY  LoginDate, InterviewerId
                        )
                        SELECT LoginDate as Date, count(*) as Count
                        FROM uniqLogins
                        GROUP BY  LoginDate";

            var connectionInfo = DbLib.GetConfirmlogConnectInfo();
            using (var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectionInfo))
            {
                return await connection.QueryAsync<LoginsCountModel>(query, new { CompanyID = companyId, FromDate = from, ToDate = to, Bias = tzBias, CallCenterId = callCenterId });
            }
        }

        public async Task<InterviewerConcurrencyReport> BuildReport(DateTime from, DateTime to, bool filterByCallCenter)
        {
            var companyId = _userInfoProvider.CompanyId;
            int? callCenterId = filterByCallCenter ? (await _callCentersProvider.GetCurrent()).Id : null;
            var timezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
            var bias = await _timezoneService.GetDifferenceFromUtc(companyId, timezoneId);
            var convertedDateFrom = await _timezoneService.ConvertTimeToUtc(companyId, timezoneId, from);
            var convertedDateTo = await _timezoneService.ConvertTimeToUtc(companyId, timezoneId, to);

            var concurrentLogins = await GetConcurrentLogins(companyId, convertedDateFrom, convertedDateTo, (int)bias.TotalMinutes, callCenterId);
            var totalLogins = await GetTotalLogins(companyId, convertedDateFrom, convertedDateTo, (int)bias.TotalMinutes, callCenterId);

            InterviewerConcurrencyReport report = new InterviewerConcurrencyReport();

            foreach (var login in concurrentLogins)
            {
                report.Data.Add(new InterviewerConcurrencyReportItem()
                    { Date = login.Date, ConcurrentLogins = login.Count, TotalLogins = totalLogins.FirstOrDefault(l => l.Date == login.Date)?.Count ?? 0 });
            }

            return report;
        }
    }
}