using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement
{
    public class CallManagementOperationsService
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly AsyncOperationService _asyncOperationService;

        public CallManagementOperationsService(IUserInfoProvider userInfoProvider,
            AsyncOperationService asyncOperationService)
        {
            _userInfoProvider = userInfoProvider;
            _asyncOperationService = asyncOperationService;
        }

        public async Task<BvAsyncOperationQueue> EnqueueMoveAndReschedule(BvSurvey survey, BatchParameters parameters,
            int stateId, Appointment appointment)
        {
            var title = GetTitleForAsyncOperation("Move and reschedule calls", survey);

            return await _asyncOperationService.Enqueue(title, false,
                new MoveAndRescheduleParameters()
                {
                    BatchParameters = parameters,
                    StateId = stateId,
                    SurveyId = survey.Sid,
                    AppointmentPrm = appointment
                },
                AsyncOperationPriority.High, _userInfoProvider.UserName);
        }

        public async Task<BvAsyncOperationQueue> EnqueueEditCalls(BvSurvey survey, BatchParameters batchParameters,
            CallProperties callProperties)
        {
            var title = GetTitleForAsyncOperation("Edit calls", survey);
                
            return await _asyncOperationService.Enqueue(title, false,
                new EditCallsParameters()
                {
                    SurveyId = survey.Sid,
                    BatchParameters = batchParameters,
                    CallPriority = callProperties.CallPriority,
                    CallState = callProperties.CallState,
                    DialingMode = callProperties.DialingMode,
                    ExtendedStatus = callProperties.ExtendedStatus,
                    ShiftType = callProperties.ShiftType,
                    TimeToCall = callProperties.TimeToCall,
                    TimeToExpire = callProperties.TimeToExpire,
                },
                AsyncOperationPriority.High, _userInfoProvider.UserName);
        }
        
        private static string GetTitleForAsyncOperation(string text, BvSurvey survey)
        {
            return $"{text} for survey \"{survey.Name}\" ({survey.Description})";
        }
    }
}