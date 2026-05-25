using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using BvExternalTransferTelephoneNumberAssignment = Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade.BvExternalTransferTelephoneNumberAssignment;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class ExternalTransferTelephoneNumberService : IExternalTransferTelephoneNumberService
    {
        private readonly ExternalTransferTelephoneNumberQueries _externalTransferTelephoneNumberQueries;

        public ExternalTransferTelephoneNumberService(ExternalTransferTelephoneNumberQueries externalTransferTelephoneNumberQueries)
        {
            _externalTransferTelephoneNumberQueries = externalTransferTelephoneNumberQueries;
        }

        public async Task<IEnumerable<int>> GetAssignedSurveyIdsAsync(int companyId, int externalTransferTelephoneNumberId)
        {
            return await _externalTransferTelephoneNumberQueries.GetAssignedSurveyIds(companyId, externalTransferTelephoneNumberId);
        }

        public async Task InsertNumberAssignmentAsync(int externalTransferTelephoneNumberId, int surveyId)
        {
            var entity = new BvExternalTransferTelephoneNumberAssignment()
            {
                ExternalTransferTelephoneNumberId = externalTransferTelephoneNumberId,
                SurveyId = surveyId
            };
            await _externalTransferTelephoneNumberQueries.AddAssignmentAsync(entity);
        }

        public async Task<int> InsertTelephoneNumberAsync(ExternalNumber number)
        {
            var entity = new BvExternalTransferTelephoneNumber()
            {
                TelephoneNumber = number.Phone,
                Description = number.Description,
                Hidden = number.Hidden
            };

            return await _externalTransferTelephoneNumberQueries.AddAsync(entity);
        }
    }
}
