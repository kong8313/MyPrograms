using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;
using Confirmit.NetCore.Cati.Framework.Common;
using System;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys
{
    public class SurveyOperationsService
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly AsyncOperationService _asyncOperationService;

        public SurveyOperationsService(IUserInfoProvider userInfoProvider, AsyncOperationService asyncOperationService)
        {
            _userInfoProvider = userInfoProvider;
            _asyncOperationService = asyncOperationService;
        }

        public async Task<BvAsyncOperationQueue> RereadSurveyReplicatedData(BvSurvey survey, string reason)
        {
            var title = $"Reread survey replicated data for survey \"{survey.Name}\" ({survey.Description})";

            return await _asyncOperationService.Enqueue(title, false,
                new RereadSurveyReplicatedDataParameters()
                {
                    SurveyId = survey.Sid,
                    Reason = reason
                },
                AsyncOperationPriority.High, _userInfoProvider.UserName);
        }
        
        public async Task<BvAsyncOperationQueue> ChangeShiftTypeOfCalls(
            BvSurvey survey,
            int shiftTypeId,
            BatchParameters batchParameters,
            string supervisorName,
            int callCenterId,
            bool fromSchedulingScriptChange = false)
        {
            if (survey.Sid == 0)
            {
                throw new ArgumentException($"SurveyId identifier {survey.Sid} is not valid.");
            }

            if (shiftTypeId <= 0 &&
                shiftTypeId != (int)CallShiftType.AnyValid &&
                shiftTypeId != (int)CallShiftType.None)
            {
                throw new ArgumentException($"ShiftTypeId identifier {shiftTypeId} is not valid.");
            }

            string title;

            switch (batchParameters.Type)
            {
                case BatchType.Selected:
                    title = $"Change shift type of selected calls \"{survey.Name}\" ({survey.Description})";
                    break;
                case BatchType.Filtered:
                    var text = fromSchedulingScriptChange
                        ? "Change shift type of appropriate calls caused by scheduling script change"
                        : "Change shift type of filtered calls";
                    title = $"{text} \"{survey.Name}\" ({survey.Description})";
                    break;
                default:
                    throw new NotImplementedException();
            }


            var parameters = new ChangeShiftTypeOfCallsParameters
            {
                SurveyId = survey.Sid,
                ShiftTypeID = shiftTypeId,
                BatchParameters = batchParameters
            };

            return await _asyncOperationService.Enqueue(
                title, 
                false, 
                parameters, 
                AsyncOperationPriority.High, 
                supervisorName, 
                callCenterId);
        }
    }
}
