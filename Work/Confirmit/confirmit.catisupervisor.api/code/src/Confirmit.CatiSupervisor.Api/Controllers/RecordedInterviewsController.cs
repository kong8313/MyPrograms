using Confirmit.CatiSupervisor.Api.Attributes;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.OData.Edm;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Controllers
{
    [Authorize(Policy = AuthorizePolicies.AccessRecordedPolicy)]
    [ApiController]
    [Route("[controller]")]
    public class RecordedInterviewsController : ControllerBase
    {
        private readonly RecordedInterviewsService _recordedInterviewsService;
        private readonly TelephonyService _dialerService;
        private readonly ContentTypeProvider _contentTypeProvider;
        private readonly IEdmModel _edmModel;
        private readonly ISurveyPermissionManager _surveyPermissionManager;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly ILogger<RecordedInterviewsController> _logger;

        public RecordedInterviewsController(
            RecordedInterviewsService recordedInterviewsService,
            TelephonyService dialerService,
            ContentTypeProvider contentTypeProvider,
            IEdmModel edmModel,
            ISurveyPermissionManager surveyPermissionManager,
            IUserInfoProvider userInfoProvider,
            ILogger<RecordedInterviewsController> logger)
        {
            _recordedInterviewsService = recordedInterviewsService;
            _dialerService = dialerService;
            _contentTypeProvider = contentTypeProvider;
            _edmModel = edmModel;
            _surveyPermissionManager = surveyPermissionManager;
            _userInfoProvider = userInfoProvider;
            _logger = logger;
        }

        [HttpGet("")]
        [ODataParams(MaxTop = 100)]
        public async Task<ActionResult<ODataQueryResult<RecordedInterview>>> GetRecordedInterviews(
            [FromQuery(Name = "$top")] int top,
            [FromQuery(Name = "$skip")] int skip,
            [FromQuery(Name = "$orderby")] string orderby,
            [FromQuery(Name = "$filter")] string filter)
        {
            var queryResult = await _recordedInterviewsService.GetRecordedInterviews();
            var filterResult = queryResult.ApplyQueryWithNoStableOrdering(Request, _edmModel, _logger);

            return Ok(filterResult);
        }

        [HttpGet("{recordId}")]
        public async Task<ActionResult<RecordedInterviewDTO>> GetRecordedInterviewEvents([FromRoute] int recordId)
        {
            var projectId = await _recordedInterviewsService.GetProjectIdByRecordingId(recordId);

            if (projectId == null)
            {
                return NotFound();
            }

            if (!await HasAccessToSurvey(_userInfoProvider.CompanyId, projectId))
            {
                return Unauthorized($"No access to survey {projectId}");
            }

            var result = await _recordedInterviewsService.GetRecordedInterviewEvents(recordId);
            return Ok(result);
        }

        [HttpGet("retained/count")]
        public async Task<ActionResult<int>> GetRetainedRecordedInterviewsNumber()
        {
            var result = await _recordedInterviewsService.GetRetainedRecordedInterviewsNumber();
            return Ok(result);
        }

        [HttpPatch]
        [Route("{recordId}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult> ChangeRecordedInterviewRetentionStatus([FromRoute] int recordId, [FromBody] RetainedMonitoringRecordData retentionInfo)
        {
            var projectId = await _recordedInterviewsService.GetProjectIdByRecordingId(recordId);
            if (projectId == null)
            {
                return NotFound();
            }

            if (!await HasAccessToSurvey(_userInfoProvider.CompanyId, projectId))
            {
                return Unauthorized($"No access to survey {projectId}");
            }

            var result = await _recordedInterviewsService.ChangeRecordedInterviewRetentionStatus(recordId, retentionInfo.Comment, retentionInfo.IsMarkedForRetention);
            switch (result)
            {
                case RetentionStatusChangeResult.Success:
                    return Ok();
                case RetentionStatusChangeResult.NotFound:
                    return NotFound();
                case RetentionStatusChangeResult.NotAllowed:
                    return Conflict();
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        [HttpGet("audiofile")]
        public async Task<ActionResult> GetAudioFile([FromQuery] int dialerId, [FromQuery] string audioUrl)
        {
            var result = await _dialerService.GetAudioFile(dialerId, audioUrl);
            if (result.Content == null)
            {
                return new FileContentResult(Array.Empty<byte>(), _contentTypeProvider.GetMimeType(string.Empty));
            }

            var audioFileExtension = new FileInfo(result.FileName).Extension;
            return new FileContentResult(result.Content, _contentTypeProvider.GetMimeType(audioFileExtension));
        }

        [HttpGet("deferredinfo")]
        public async Task<ActionResult<List<DeferredRecordInfo>>> GetDeferredRecordInfo([FromQuery] string projectId, [FromQuery] int interviewId, [FromQuery] bool withEncryptedData, [FromQuery] int companyId, [FromQuery] string initialQuestion = "")
        {
            if (!await HasAccessToSurvey(companyId, projectId))
            {
                return Unauthorized($"No access to survey {projectId}");
            }

            var deferredRecordInfo = await _recordedInterviewsService.GetDeferredRecordInfo(companyId, projectId, interviewId, initialQuestion, withEncryptedData);

            if (deferredRecordInfo.Count == 0)
            {
                return NotFound();
            }

            return Ok(deferredRecordInfo);
        }

        private async Task<bool> HasAccessToSurvey(int companyId, string projectId)
        {
            if (projectId != null && _userInfoProvider.HasAccessToAllSurveysInNativeCompany && _userInfoProvider.NativeCompanyId == companyId)
            {
                return true;
            }

            return await _surveyPermissionManager.CheckExplicitPermission(projectId, new CheckProjectPermissionRequirement() {
                SuperviseCati = true
            });
        }
    }
}