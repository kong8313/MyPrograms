using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Dapper;
using Newtonsoft.Json;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class ActiveDialQueries : IActiveDialQueries
    {
        private const string SelectQuery = "SELECT Id, Type, DialerId, DialerTelephoneNumber, RespondentTelephoneNumber, " +
                                           "StartTime, AnswerTime, InboundCallId, TransferId, InitialSurveyId, State, SurveyId, " +
                                           "CampaignId, InterviewId, CallId, MainPersonId, JsonTransferState, TransferType, " +
                                           "JsonCallOutcomeMetadata, RingTime, DialerCallerId, DialerCallOutcome " +
                                           "FROM BvActiveDial";

        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly ITimeService _timeService;
        private readonly IToggleSettingsProvider _toggleSettingsProvider;

        public ActiveDialQueries(ISqlConnectionProvider sqlConnectionProvider, ITimeService timeService, IToggleSettingsProvider toggleSettingsProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
            _timeService = timeService;
            _toggleSettingsProvider = toggleSettingsProvider;
        }

        public async Task<ActiveDial> TryGetById(int companyId, long dialId)
        {
            const string query = SelectQuery + " WHERE Id = @Id";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<ActiveDial>(query, new { CompanyId = companyId, Id = dialId });
            }
        }

        public async Task<ActiveDial> TryGetByCallId(int companyId, int callId)
        {
            const string query = SelectQuery + " WHERE CallId = @CallId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<ActiveDial>(query, new { CompanyId = companyId, CallId = callId });
            }
        }

        public async Task<ActiveDial> TryGetByTransferId(int companyId, string transferId)
        {
            const string query = SelectQuery + " WHERE TransferId = @TransferId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<ActiveDial>(query, new { CompanyId = companyId, TransferId = transferId });
            }
        }

        public async Task<ActiveDial> TryGetByInboundCallId(int companyId, string inboundCallId)
        {
            const string query = SelectQuery + " WHERE InboundCallId = @InboundCallId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<ActiveDial>(query, new { CompanyId = companyId, InboundCallId = inboundCallId });
            }
        }

        public async Task<ActiveDial> Insert(int companyId, ActiveDial activeDial)
        {
            var query = "EXEC BvSpActiveDial_Insert @Type, @DialerId, @DialerTelephoneNumber, @RespondentTelephoneNumber, " +
                        "@State, @InboundCallId, @InitialSurveyId, @SurveyId, @CampaignId, @InterviewId, @CallId, @MainPersonId, @JsonCallOutcomeMetadata, @RingTime, @DialerCallerId, @DialerCallOutcome, @UpdateActiveDialInBvSvySchedule";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<ActiveDial>(query, new
                {
                    Type = activeDial.Type,
                    DialerId = activeDial.DialerId,
                    DialerTelephoneNumber = activeDial.DialerTelephoneNumber,
                    RespondentTelephoneNumber = activeDial.RespondentTelephoneNumber,
                    State = activeDial.State,
                    InboundCallId = activeDial.InboundCallId,
                    InitialSurveyId = activeDial.InitialSurveyId,
                    SurveyId = activeDial.SurveyId,
                    CampaignId = activeDial.CampaignId,
                    InterviewId = activeDial.InterviewId,
                    CallId = activeDial.CallId,
                    MainPersonId = activeDial.MainPersonId,
                    JsonCallOutcomeMetadata = activeDial.JsonCallOutcomeMetadata,
                    RingTime = activeDial.RingTime,
                    DialerCallerId = activeDial.DialerCallerId,
                    DialerCallOutcome = activeDial.DialerCallOutcome,
                    UpdateActiveDialInBvSvySchedule = _toggleSettingsProvider.BvSvyScheduleDeadlockReduction(companyId)
                });
            }
        }

        public async Task Update(int companyId, ActiveDial activeDial)
        {
            var query = "EXEC BvSpActiveDial_Update @Id, @Type, @State, @AnswerTime, @TransferId, @SurveyId, " +
                        "@CampaignId, @InterviewId, @CallId, @MainPersonId, @JsonTransferState, @TransferType, @JsonCallOutcomeMetadata, @RingTime, @DialerCallerId, @DialerCallOutcome, @UpdateActiveDialInBvSvySchedule";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    Id = activeDial.Id,
                    Type = activeDial.Type,
                    State = activeDial.State,
                    AnswerTime = activeDial.AnswerTime,
                    TransferId = activeDial.TransferId,
                    SurveyId = activeDial.SurveyId,
                    CampaignId = activeDial.CampaignId,
                    InterviewId = activeDial.InterviewId,
                    CallId = activeDial.CallId,
                    MainPersonId = activeDial.MainPersonId,
                    JsonTransferState = activeDial.JsonTransferState,
                    TransferType = activeDial.TransferType,
                    JsonCallOutcomeMetadata = activeDial.JsonCallOutcomeMetadata,
                    RingTime = activeDial.RingTime,
                    DialerCallerId = activeDial.DialerCallerId,
                    DialerCallOutcome = activeDial.DialerCallOutcome,
                    UpdateActiveDialInBvSvySchedule = _toggleSettingsProvider.BvSvyScheduleDeadlockReduction(companyId)
                });
            }
        }

        public async Task Delete(int companyId, long id, CallCompleteStatus callCompleteStatus, CallOutcomeData callOutcomeData = null)
        {
            var query = "EXEC BvSpActiveDial_DeleteSingle @ID, @CallCompleteStatus, @JsonCallOutcomeMetadata, @RingTime, @DialerCallerId, @DialerCallOutcome, @UpdateActiveDialInBvSvySchedule";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    ID = id,
                    CallCompleteStatus = (byte)callCompleteStatus,
                    JsonCallOutcomeMetadata = callOutcomeData?.CallOutcomeMetadata != null ? JsonConvert.SerializeObject(callOutcomeData.CallOutcomeMetadata) : null,
                    RingTime = callOutcomeData?.RingTime,
                    DialerCallerId = callOutcomeData?.DialerCallerId,
                    DialerCallOutcome = callOutcomeData?.DialerCallOutcome,
                    UpdateActiveDialInBvSvySchedule = _toggleSettingsProvider.BvSvyScheduleDeadlockReduction(companyId)
                });
            }
        }

        public async Task CreateInboundDialHistory(int companyId, ActiveDial dial, DialOperationType operation)
        {
            var query = @"INSERT INTO BvInboundCallsHistory(SurveyId, InterviewId, FiredTime, InboundTelNumber, RespondentTelNumber, OperationType, InboundCallId) 
                            VALUES(@SurveyId, @InterviewId, @FiredTime, @InboundTelNumber, @RespondentTelNumber, @OperationType, @InboundCallId)";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    InterviewId = dial.InterviewId,
                    SurveyId = dial.SurveyId,
                    FiredTime = _timeService.GetUtcNow(),
                    InboundTelNumber = dial.DialerTelephoneNumber,
                    RespondentTelNumber = dial.RespondentTelephoneNumber,
                    OperationType = (int)operation,
                    InboundCallId = dial.InboundCallId
                });
            }
        }
    }
}
