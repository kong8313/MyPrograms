using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class QuotasService
{
    private readonly QuotasQueries _quotasQueries;
    private readonly SurveyService _surveyService;

    public QuotasService(QuotasQueries quotasService, SurveyService surveyService)
    {
        _quotasQueries = quotasService;
        _surveyService = surveyService;
    }

    public async Task<List<Models.Api.Survey.Quotas.Quota>> GetQuotas(int companyId, string projectId)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        return await _quotasQueries.GetQuotas(companyId, survey.Sid);
    }
    
    public async Task<bool> HasOptimisticQuota(int companyId, int surveyId)
    {
        return (await _quotasQueries.GetSurveyQuotas(companyId, surveyId)).Any(x => x.IsOptimistic);
    }
}