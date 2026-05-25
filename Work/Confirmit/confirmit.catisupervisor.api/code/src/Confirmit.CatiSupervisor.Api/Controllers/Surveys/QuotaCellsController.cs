using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OData.Edm;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
[ApiController]
[Produces("application/json")]
[Route("surveys/{projectId}")]
public class QuotaCellsController : ControllerBase
{
    private readonly QuotaCellsService _quotaCellsService;
    private readonly QuotasService _quotasService;
    private readonly SurveyService _surveyService;
    private readonly QuotaBalancingService _quotaBalancingService;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly IEdmModel _edmModel;

    public QuotaCellsController(QuotaCellsService quotaCellsService, SurveyService surveyService, IUserInfoProvider userInfoProvider, IEdmModel edmModel, QuotasService quotasService, QuotaBalancingService quotaBalancingService)
    {
        _quotaCellsService = quotaCellsService;
        _surveyService = surveyService;
        _userInfoProvider = userInfoProvider;
        _edmModel = edmModel;
        _quotasService = quotasService;
        _quotaBalancingService = quotaBalancingService;
    }

    [HttpGet]
    [Route("quotacells")]
    public async Task<ActionResult<AggregatedQuotasResponse>> GetQuotaCells(
        [FromRoute] string projectId,
        [FromQuery] bool withCallData,
        [FromQuery] bool withVariablesData,
        [FromQuery] bool withDailyAchievedCount,
        [FromQuery(Name = "$top")] int top,
        [FromQuery(Name = "$skip")] int skip,
        [FromQuery(Name = "$orderby")] string orderby,
        [FromQuery(Name = "$filter")] string filter)
    {
        var companyId = _userInfoProvider.CompanyId;
        
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);
        var queryResult = await _quotaCellsService.GetQuotaCells(companyId, projectId, survey.Sid, withCallData, withDailyAchievedCount);
        // Apply query first
        var filterResult = queryResult.ApplyQuery(Request, _edmModel);
        var quotaCells = filterResult.Items.ToList();

        if (withVariablesData)
        {
            // Map answer labels to quota cells
            await _quotaCellsService.PopulateWithAnswers(projectId, quotaCells);
        }

        var balancedQuotas = await _quotaBalancingService.GetBalancedQuotas(companyId, survey.Sid);

        if (balancedQuotas?.Count > 0)
        {
            // Map balancing priority to quota cell
            await _quotaCellsService.SetQuotasBalancingPriority(projectId, quotaCells, balancedQuotas);
        }
        var hasOptimisticQuotas = await _quotasService.HasOptimisticQuota(companyId, survey.Sid);
        return Ok(new AggregatedQuotasResponse()
        {
            Data = filterResult,
            IsBalancingEnabled = balancedQuotas?.Count > 0,
            IsOptimisticQuotaEnabled = hasOptimisticQuotas
        });
    }
    
    [HttpPatch("quotacells")]
    public async Task<ActionResult>UpdateQuotaCells(
        [FromRoute] string projectId,
        [FromBody] PatchQuotaCellLimit[] quotaCells)
    {
        var companyId = _userInfoProvider.CompanyId;
        
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        await _quotaCellsService.UpdateQuotaCellsLimits(companyId, survey.Name, survey.Sid, quotaCells);
        
        return NoContent();
    }
    
    [HttpPatch("quotacells/balancingpriority")]
    public async Task<ActionResult>UpdateBalancingPriority(
        [FromRoute] string projectId,
        [FromBody] PatchQuotaCellBalancingPriority[] quotaCells)
    {
        var companyId = _userInfoProvider.CompanyId;
        
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);;

        await _quotaCellsService.UpdateQuotaCellsBalancingPriority(companyId, survey.Name, survey.Sid, quotaCells);
        
        return NoContent();
    }
    
    [HttpPatch("quotacells/disabledstate")]
    public async Task<ActionResult>UpdateDisabledState(
        [FromRoute] string projectId,
        [FromBody] PatchQuotaCellDisabledState[] quotaCells)
    {
        var companyId = _userInfoProvider.CompanyId;
        
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        await _quotaCellsService.UpdateQuotaCellsDisabledState(companyId, survey.Name, survey.Sid, quotaCells);
        
        return NoContent();
    }
}