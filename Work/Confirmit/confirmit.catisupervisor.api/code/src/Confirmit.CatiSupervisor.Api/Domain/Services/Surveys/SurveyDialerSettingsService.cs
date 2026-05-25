using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class SurveyDialerSettingsService
{
    private readonly SurveysQueries _surveysQueries;
    private readonly DialerDdiNumbersService _dialerDdiNumbersService;
    private readonly SystemSettingsProvider _systemSettingsProvider;
    private readonly ISupervisorService _supervisorService;
    private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;

    public SurveyDialerSettingsService(SurveysQueries surveysQueries,
        DialerDdiNumbersService dialerDdiNumbersService,
        SystemSettingsProvider systemSettingsProvider,
        ISupervisorService supervisorService,
        SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher)
    {
        _surveysQueries = surveysQueries;
        _dialerDdiNumbersService = dialerDdiNumbersService;
        _systemSettingsProvider = systemSettingsProvider;
        _supervisorService = supervisorService;
        _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
    }

    public async Task<SurveyDialerSettings> GetDialerSettings(int companyId, string projectId)
    {
        var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
        if (survey == null)
        {
            return null;
        }

        var dynamicParams = DialerParametersSerializer.DeserializeDialerParameters(survey.DialerParameters).ToArray();

        return new SurveyDialerSettings() {
            DialerParameters = dynamicParams,
            InboundDDINumbers = (await _dialerDdiNumbersService.GetBySurveyId(survey.Sid)).Select(x => x.TelephoneNumber).ToArray(),
            InboundSurveyBehavior = (InboundSurveyBehavior)survey.InboundCallBehavior,
            ExternalTransferType = (ExternalTransferType)survey.ExternalTransferType,
            InternalTransferType = (InternalTransferType)survey.InternalTransferType
        };
    }

    public async Task<bool> PatchDialerSettings(int companyId, string projectId, PatchSurveyDialerSettings patchSurveyDialerSettings)
    {
        var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
        if (survey == null)
            return false;

        if (patchSurveyDialerSettings.DialerParameters != null)
        {
            await UpdateDynamicParameters(survey.Sid, survey.DialerParameters, patchSurveyDialerSettings.DialerParameters);
        }

        survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId); //need to get it again after updating dialer parameters with wcf service

        if (patchSurveyDialerSettings.InboundSurveyBehavior != null)
            survey.InboundCallBehavior = (byte)patchSurveyDialerSettings.InboundSurveyBehavior.Value;

        if (patchSurveyDialerSettings.ExternalTransferType != null)
            survey.ExternalTransferType = (byte)patchSurveyDialerSettings.ExternalTransferType.Value;

        if (patchSurveyDialerSettings.InternalTransferType != null)
            survey.InternalTransferType = (byte)patchSurveyDialerSettings.InternalTransferType.Value;

        await _surveysQueries.UpdateAsync(companyId, survey);
        _sqlTableUpdatedMessagePublisher.PublishBvSurveyUpdated(companyId);

        return true;
    }

    public async Task<bool> ResetDialerParameters(int companyId, string projectId)
    {
        var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
        if (survey == null)
            return false;

        var defaultParameters = _systemSettingsProvider.DefaultSurveyDialerParameters;
        await UpdateDynamicParameters(survey.Sid, defaultParameters, new PatchDialerParameter[] { });

        return true;
    }

    private async Task UpdateDynamicParameters(int surveyId, string dialerParameters, PatchDialerParameter[] patchDialerParameters)
    {
        var dynamicParams = DialerParametersSerializer.DeserializeDialerParameters(dialerParameters).ToArray();
        foreach (var param in dynamicParams)
        {
            var patchParam = patchDialerParameters.FirstOrDefault(x => x.Id == param.Id);
            if (patchParam != null)
                param.Value = patchParam.Value;
        }

        await _supervisorService.SetDialerSurveyParametersAsync(
            surveyId, dynamicParams.Select(x => new MultimodeSupervisorService.DialerParameter() {
                Id = x.Id,
                Name = x.Name,
                Value = x.Value,
                Description = x.Description,
                Type = x.Type
            }).ToArray());
    }
}