using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class CallTransferQueries : ICallTransferQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CallTransferQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<IEnumerable<InternalTransferTarget>> GetInternalTransferTargets(
            int companyId, int personId, int surveyId, DialType dialTypeId, bool allowTransferToAssignedSurveysOnly, int callCenterId)
        {
            var andQuery = allowTransferToAssignedSurveysOnly
                ? @$"left join [BvPersonOrGroupAssignmentOnSurvey] ass ON pg.SID = ass.PersonOrGroupId 
WHERE pg.IsAdministrative = 0 AND pg.CallTransferBehavior <> {(int)TransferGroupBehavior.Disabled} AND ass.SurveyId = @surveyId AND ass.CallCenterID = @callCenterId"
                : $"WHERE pg.IsAdministrative = 0 AND pg.CallTransferBehavior <> {(int)TransferGroupBehavior.Disabled}";
            
            var query = @$"
SELECT Name, Description, CallTransferBehavior, c.*
    FROM BvPersonGroup pg
             cross apply (
        SELECT count(*) AS CountOfTotalInterviewersLoggedIn,
               ISNULL( SUM( CASE WHEN t.InterviewState IN( {(int)InterviewState.NO_CALLS}, {(int)InterviewState.SELECTING}, {(int)InterviewState.WAITING}) 
                                      AND t.StatusLogout IN({(int)LoginState.LOGGED_IN}, {(int)LoginState.PENDING_LOGOUT}, {(int)LoginState.PENDING_BREAK}) 
                   THEN 1 ELSE 0 END ), 0) AS CountOfFreeInterviewersLoggedIn
        FROM BvLoginGroup lg
                 INNER JOIN BvTasks t ON lg.PersonSID = t.PersonSID AND lg.DialTypeId = @dialTypeId
        WHERE lg.ObjectSID = pg.SID AND lg.PersonSID <> @personId AND
              ( pg.CallTransferBehavior = {(int)TransferGroupBehavior.DeliverCallsFromOtherSurvey} OR lg.SurveySID = @surveyId OR lg.SurveySID = 0 )
    ) AS c
" + andQuery;
                
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<InternalTransferTarget>(query, 
                    new { personId, surveyId, dialTypeId, callCenterId });
            }
        }

        public async Task<IEnumerable<ExternalTransferTarget>> GetExternalTransferTargets(int companyId, int surveyId)
        {
            var query = "EXEC BvSpTransfer_GetExternalTargets @SurveyId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<ExternalTransferTarget>(query, new { SurveyId = surveyId });
            }
        }
    }
}
