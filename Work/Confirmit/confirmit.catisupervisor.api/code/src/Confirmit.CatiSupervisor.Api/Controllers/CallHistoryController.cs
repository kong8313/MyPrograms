using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class CallHistoryController : ControllerBase
    {
        public readonly CallHistoryService _callHistoryService;
        private readonly IEdmModel _edmModel;

        public CallHistoryController(CallHistoryService callHistoryService, IEdmModel edmModel)
        {
            _callHistoryService = callHistoryService;
            _edmModel = edmModel;
        }

        /// <remarks>
        /// This endpoint does not filter response by supervisor permissions for surveys.
        /// Instead, it gives access to data from all surveys in a company, but only for CATI Admins.
        /// </remarks>
        [HttpGet("odata")]
        [ODataParams(MaxTop = 10000)]
        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        public ActionResult<NetCore.Rest.Resource.ODataQueryResult<CallHistory>> GetCallHistory(
           [FromQuery(Name = "$top")] int top,
           [FromQuery(Name = "$skip")] int skip,
           [FromQuery(Name = "$orderby")] string orderby,
           [FromQuery(Name = "$filter")] string filter)
        {
            var queryResult = _callHistoryService.GetCallHistoryIQueryable();
            var filterResult = queryResult.ApplyQuery(Request, _edmModel);

            return Ok(filterResult);
        }

        /// <param name="page">Page number. Default value is 1</param>
        /// <param name="surveyId">To filter by multiple ids set the parameter multiple times.</param>
        /// <param name="responseMediaType">Media type of response</param>
        /// <param name="pageSize">Size of the page. Default value is 100</param>
        /// <param name="startTime">Start time</param>
        /// <param name="endTime">End time</param>
        /// <remarks>
        /// This endpoint does not filter response by supervisor permissions for surveys.
        /// Instead, it gives access to data from all surveys in a company, but only for CATI Admins.
        /// </remarks>
        [HttpGet("")]
        [Produces("application/json", "application/x-ndjson")]
        [Authorize(Policy = AuthorizePolicies.AccessCatiAdministratePolicy)]
        public async Task<ActionResult<ResourceCollection<CallHistory>>> GetCallHistory(
           [FromHeader(Name = "Accept")] string responseMediaType = "",
           int pageSize = 100,
           int page = 1,
           [FromQuery]string[] surveyId = null,
           DateTime? startTime = null,
           DateTime? endTime = null)
        {
            if (responseMediaType.Contains("application/x-ndjson"))
            {
                if ((surveyId == null || surveyId.Length == 0) && startTime == null)
                {
                    throw new ApiException(HttpStatusCode.BadRequest, "To receive a response in the application/x-ndjson format, provide either SurveyId or a StartTime.");
                }

                Response.ContentType = "application/x-ndjson";
                var enumerable = _callHistoryService.GetCallHistoryStream(surveyId, startTime, endTime);

                return new StreamActionResult(enumerable.GetAsJson());
            }

            if (pageSize > 10000)
                throw new ApiException(HttpStatusCode.BadRequest, "The PageSize limit is 10000.");

            Response.ContentType = "application/json";
            var result = await _callHistoryService.GetCallHistoryResourceCollection(pageSize, page, surveyId, startTime, endTime);
            return Ok(result);
        }
    }
}
