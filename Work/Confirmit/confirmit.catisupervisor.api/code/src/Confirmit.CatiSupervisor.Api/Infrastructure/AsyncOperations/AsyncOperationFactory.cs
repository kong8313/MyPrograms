using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations.Parameters;
using System;
using System.Linq;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations
{
    public class AsyncOperationFactory
    {
        private readonly AsyncOperationDescriptor[] _operations = {
            new("Configure clustered quota", AsyncOperationType.ConfigureClusteredQuota, typeof(ConfigureClusteredQuotaParameters)),
            new("Synchronize survey respondents", AsyncOperationType.SynchronizeRespondents, typeof(SynchronizeRespondentsParameters)),
            new("Move and reschedule calls", AsyncOperationType.MoveAndRescheduleCalls, typeof(MoveAndRescheduleParameters)),
            new("Reread Survey Replicated Data", AsyncOperationType.RereadSurveyReplicatedData, typeof(RereadSurveyReplicatedDataParameters)),
            new("Enable calls", AsyncOperationType.EnableCalls, typeof(EnableCallsParameters)),
            new("Delete calls", AsyncOperationType.DeleteCalls, typeof(DeleteCallsParameters)),
            new("Update FCD quota", AsyncOperationType.UpdateFcdQuota, typeof(UpdateFcdStatusOfCallsParameters)),
            new("Change shift type of calls", AsyncOperationType.ChangeShiftTypeOfCalls, typeof(ChangeShiftTypeOfCallsParameters)),
            new("Edit calls", AsyncOperationType.EditCalls, typeof(EditCallsParameters)),
        };
        
        public AsyncOperationType GetOperationTypeByParametersType(Type parametersType)
        {
            return _operations.First(x => x.OperationParametersType == parametersType).OperationTypeId;
        }
    }
}