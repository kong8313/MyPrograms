using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Confirmit.CatiSupervisor.Api.Controllers.Surveys;

[Authorize(Policy = AuthorizePolicies.AccessSurveysPolicy)]
[Authorize(Policy = AuthorizePolicies.CheckProjectPermissionPolicy)]
[ApiController]
[Produces("application/json")]
[Route("surveys/{projectId}/quotas")]
public class QuotasController : ControllerBase
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly QuotasService _quotasService;
    private readonly QuotaBalancingService _quotaBalancingService;
    private readonly QuotaClusteringService _quotaClusteringService;

    public QuotasController(IUserInfoProvider userInfoProvider,
        QuotasService quotasService,
        QuotaBalancingService quotaBalancingService,
        QuotaClusteringService quotaClusteringService)
    {
        _userInfoProvider = userInfoProvider;
        _quotasService = quotasService;
        _quotaBalancingService = quotaBalancingService;
        _quotaClusteringService = quotaClusteringService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Quota>>> GetQuotas(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        var quotas = await _quotasService.GetQuotas(companyId, projectId);

        return Ok(quotas);
    }

    [HttpGet]
    [Route("clusteringparameters")]
    public async Task<ActionResult<QuotaClusteringParameters>> GetQuotaClusteringParameters(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        var parameters = await _quotaClusteringService.GetQuotaClusteringParameters(companyId, projectId);

        return Ok(parameters);
    }

    [HttpPut]
    [Route("clusteringparameters")]
    public async Task<ActionResult> UpdateQuotaClusteringParameters(string projectId, [FromBody] QuotaClusteringParameters parameters)
    {
        var companyId = _userInfoProvider.CompanyId;
        await _quotaClusteringService.ValidateQuotaClusteringParameters(companyId, projectId, parameters);
        await _quotaClusteringService.UpdateQuotaClusteringParameters(companyId, projectId, parameters);

        return NoContent();
    }

    [HttpDelete]
    [Route("clusteringparameters")]
    public async Task<ActionResult> ResetQuotaClusteringParameters(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        await _quotaClusteringService.UpdateQuotaClusteringParameters(companyId, projectId, new QuotaClusteringParameters() { QuotaName = null, Threshold = 0 });

        return NoContent();
    }

    [HttpGet]
    [Route("balancingparameters")]
    public async Task<ActionResult<QuotaBalancingConfiguration>> GetQuotaBalancingParameters(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        var parameters = await _quotaBalancingService.GetQuotaBalancingConfiguration(companyId, projectId);

        return Ok(parameters);
    }

    [HttpPut]
    [Route("balancingparameters")]
    public async Task<ActionResult> UpdateQuotaBalancingParameters(string projectId, [FromBody] QuotaBalancingConfiguration parameters)
    {
        var companyId = _userInfoProvider.CompanyId;
        _quotaBalancingService.ValidateQuotaBalancingParameters(parameters);
        await _quotaBalancingService.SetQuotaBalancingConfiguration(companyId, projectId, parameters);

        return NoContent();
    }

    [HttpDelete]
    [Route("balancingparameters")]
    public async Task<ActionResult> ResetQuotaBalancingParameters(string projectId)
    {
        var companyId = _userInfoProvider.CompanyId;
        await _quotaBalancingService.ResetQuotaBalancingConfiguration(companyId, projectId);

        return NoContent();
    }
}