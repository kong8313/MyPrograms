using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface IExternalTransferTelephoneNumberService
    {
        Task<int> InsertTelephoneNumberAsync(ExternalNumber number);
        Task<IEnumerable<int>> GetAssignedSurveyIdsAsync(int companyId, int externalTransferTelephoneNumberId);
        Task InsertNumberAssignmentAsync(int externalTransferTelephoneNumberId, int surveyId);
    }
}
