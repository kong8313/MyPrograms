using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessTransferPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class TransferController : ControllerBase
    {
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly IExternalTransferTelephoneNumberService _externalTransferTelephoneNumberService;
        private readonly SurveysQueries _surveysQueries;

        public TransferController(IExternalTransferTelephoneNumberService externalTransferTelephoneNumberService, IUserInfoProvider userInfoProvider,
            SurveysQueries surveysQueries)
        {
            _externalTransferTelephoneNumberService = externalTransferTelephoneNumberService;
            _userInfoProvider = userInfoProvider;
            _surveysQueries = surveysQueries;
        }

        [HttpPost("externaltargets")]
        public async Task<ActionResult<int>> AddExternalTransferTarget(ExternalNumber number)
        {
            var insertedId = await _externalTransferTelephoneNumberService.InsertTelephoneNumberAsync(number);
            return Ok(insertedId);
        }

        [HttpPost("externaltargets/{externalNumberId}/assignments")]
        public async Task<ActionResult> AddExternalTelepephoneNumberAssignments(int externalNumberId, string[] projectIds)
        {
            var companyId = _userInfoProvider.CompanyId;
            var alreadyAssignedSurveyIds = await _externalTransferTelephoneNumberService.GetAssignedSurveyIdsAsync(companyId, externalNumberId);

            foreach (var projectId in projectIds)
            {
                var surveyIdToAssign = await _surveysQueries.GetSurveyIdByProjectId(companyId, projectId);
                if (!alreadyAssignedSurveyIds.Any(assignedSurveyId => assignedSurveyId == surveyIdToAssign))
                {
                    await _externalTransferTelephoneNumberService.InsertNumberAssignmentAsync(externalNumberId, surveyIdToAssign);
                }
            }
            return NoContent();
        }
    }
}
