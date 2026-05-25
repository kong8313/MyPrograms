using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class QuotaClusteringService
{
    private readonly SurveysQueries _surveysQueries;
    private readonly SurveyService _surveyService;
    private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;
    private readonly QuotasService _quotasService;

    public QuotaClusteringService(
        SurveysQueries surveysQueries,
        SurveyService surveyService,
        SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher,
        QuotasService quotasService1)
    {
        _surveysQueries = surveysQueries;
        _surveyService = surveyService;
        _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
        _quotasService = quotasService1;
    }

    public async Task<QuotaClusteringParameters> GetQuotaClusteringParameters(int companyId, string projectId)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        return new QuotaClusteringParameters() {
            QuotaName = survey.ClusteredQuotaName,
            Threshold = survey.ClusteredQuotaThreshold
        };
    }

    public async Task UpdateQuotaClusteringParameters(int companyId, string projectId, QuotaClusteringParameters parameters)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        survey.ClusteredQuotaName = parameters.QuotaName;
        survey.ClusteredQuotaThreshold = parameters.Threshold;

        await _surveyService.ApplyClusteredQuotaConfiguration(survey);
        await _surveysQueries.UpdateAsync(companyId, survey);
        _sqlTableUpdatedMessagePublisher.PublishBvSurveyUpdated(companyId);
    }

    public async Task ValidateQuotaClusteringParameters(int companyId, string projectId, QuotaClusteringParameters parameters)
    {
        var quotas = await _quotasService.GetQuotas(companyId, projectId);
        if (quotas.All(x => x.Name != parameters.QuotaName))
            throw new ApiException(HttpStatusCode.BadRequest, $"Quota with Name {parameters.QuotaName} not found");

        if (parameters.Threshold < 1 || parameters.Threshold > 100)
            throw new ApiException(HttpStatusCode.BadRequest, $"Threshold should be an integer in range between 1 and 100");
    }
}