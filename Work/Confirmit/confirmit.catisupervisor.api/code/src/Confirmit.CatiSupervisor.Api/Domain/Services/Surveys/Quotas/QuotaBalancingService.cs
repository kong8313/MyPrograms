using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class QuotaBalancingService
{
    private const int _defaultPromotionPriority = 500;
    private const int _defaultPromotionThreshold = 10;
    private const float _defaultPromotionCoefficient = 1.0f;
    private readonly QuotasQueries _quotasQueries;
    private readonly QuotaBalancingQueries _quotaBalancingQueries;
    private readonly SurveyService _surveyService;
    private readonly ReplicationColumnsQueries _replicationColumnsQueries;
    private readonly ActivityLogService _activityLogService;

    public QuotaBalancingService(QuotasQueries quotasService,
        SurveyService surveyService,
        ReplicationColumnsQueries replicationColumnsQueries,
        ActivityLogService activityLogService, QuotaBalancingQueries quotaBalancingQueries)
    {
        _quotasQueries = quotasService;
        _surveyService = surveyService;
        _replicationColumnsQueries = replicationColumnsQueries;
        _activityLogService = activityLogService;
        _quotaBalancingQueries = quotaBalancingQueries;
    }

    public async Task<List<BvQuotaBalancing>> GetBalancedQuotas(int companyId, int surveyId)
    {
        return await _quotaBalancingQueries.GetBalancedQuotas(companyId, surveyId);
    }
    
    public async Task<QuotaBalancingConfiguration> GetQuotaBalancingConfiguration(int companyId, string projectId)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);
        var quotas = await _quotasQueries.GetQuotas(companyId, survey.Sid);
        var fields = quotas.SelectMany(quota => quota.Fields).Distinct().ToArray();
        var balancedQuotas = await _quotaBalancingQueries.GetBalancedQuotas(companyId, survey.Sid);
        var balancedFieldIds = (await _quotaBalancingQueries.GetBalancedFields(companyId, survey.Sid)).Select(f => f.ToLower()).ToArray();
        var firstQuota = balancedQuotas.FirstOrDefault();

        return new QuotaBalancingConfiguration() {
            Quotas = quotas.Select(quota => new QuotaBalancingConfiguration.Quota() {
                QuotaId = quota.Id,
                QuotaName = quota.Name,
                QuotaFieldIds = quota.Fields.Select(x => x.ToLower()).ToArray(),
                IsEnabled = balancedQuotas.Any(x => x.QuotaId == quota.Id)
            }).ToArray(),
            Fields = fields.Select(fieldName => new QuotaBalancingConfiguration.Field() {
                FieldId = fieldName.ToLower(),
                FieldName = fieldName,
                IsEnabled = balancedFieldIds.Contains(fieldName.ToLower())
            }).ToArray(),
            PromotionPriority = firstQuota?.Priority ?? _defaultPromotionPriority,
            PromotionThreshold = firstQuota?.PromotionThreshold ?? _defaultPromotionThreshold,
        };
    }

    public async Task SetQuotaBalancingConfiguration(int companyId, string projectId, QuotaBalancingConfiguration configuration)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        var evt = new UpdateQuotaBalancingEvent(survey.Sid, projectId, configuration);

        var selectedQuotas = configuration.Quotas.Where(x => x.IsEnabled).ToList();
        var selectedFields = configuration.Fields.Where(f => f.IsEnabled).ToList();

        var quotas = selectedQuotas.Select(q => new BvQuotaBalancing() {
            SurveyId = survey.Sid,
            QuotaId = q.QuotaId,
            QuotaName = q.QuotaName,
            Priority = configuration.PromotionPriority,
            PromotionCoefficient = _defaultPromotionCoefficient,
            PromotionThreshold = configuration.PromotionThreshold,
            Survey = survey
        }).ToList();

        var filters = selectedFields.Select(f => new BvQuotaFilter() {
            SurveyId = survey.Sid,
            FieldName = f.FieldName,
            Survey = survey
        }).ToList();

        await _quotaBalancingQueries.SetBalancedQuotasForSurvey(companyId, survey.Sid, quotas, filters);

        foreach (var quota in configuration.Quotas.Where(x => x.IsEnabled))
        {
            var filterFields = selectedFields.Where(field => quota.QuotaFieldIds.Contains(field.FieldId)).Select(x => x.FieldName).ToArray();
            await _replicationColumnsQueries.ChangeOrderOfIndexColumns(companyId, survey.Sid, quota.QuotaId, filterFields);
        }

        await _activityLogService.SaveAsync(evt);
    }

    public async Task ResetQuotaBalancingConfiguration(int companyId, string projectId)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        var evt = new ResetQuotaBalancingEvent(survey.Sid, projectId);

        await _quotaBalancingQueries.SetBalancedQuotasForSurvey(companyId, survey.Sid, null, null);

        await _activityLogService.SaveAsync(evt);
    }

    public void ValidateQuotaBalancingParameters(QuotaBalancingConfiguration configuration)
    {
        if (configuration.PromotionPriority < 1)
        {
            throw new ApiException(HttpStatusCode.BadRequest, "The priority can't be less than 1.");
        }

        if (configuration.PromotionThreshold < 1)
        {
            throw new ApiException(HttpStatusCode.BadRequest, "The threshold can't be less than 1.");
        }

        var balancedQuotas = configuration.Quotas.Where(x => x.IsEnabled).ToArray();
        var balancedFields = configuration.Fields.Where(x => x.IsEnabled).ToArray();

        foreach (var balancedQuota in balancedQuotas)
        {
            if (!balancedQuota.QuotaFieldIds.Any(quotaFieldId => balancedFields.Any(f => f.FieldId == quotaFieldId)))
            {
                throw new ApiException(HttpStatusCode.BadRequest, $"Quota balancing configuration doesn't contain balanced fields for quota '{balancedQuota.QuotaName}'.");
            }
        }

        var availableFieldIds = balancedQuotas
            .SelectMany(quota => quota.QuotaFieldIds).Distinct().ToArray();

        foreach (var field in balancedFields)
        {
            if (!availableFieldIds.Contains(field.FieldId))
            {
                throw new ApiException(HttpStatusCode.BadRequest, $"Quota balancing configuration doesn't contain balanced quotas for field '{field.FieldName}'.");
            }
        }
    }
}