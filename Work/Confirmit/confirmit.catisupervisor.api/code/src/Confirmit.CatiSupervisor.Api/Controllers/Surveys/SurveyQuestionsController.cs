using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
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
[Route("surveys/{projectId}/questions")]
public class SurveyQuestionsController: ControllerBase
{
    private readonly SurveyQuestionService _surveyQuestionService;
    private readonly SurveyService _surveyService;
    private readonly IUserInfoProvider _userInfoProvider;

    public SurveyQuestionsController(SurveyQuestionService surveyQuestionService, SurveyService surveyService, IUserInfoProvider userInfoProvider)
    {
        _surveyQuestionService = surveyQuestionService;
        _surveyService = surveyService;
        _userInfoProvider = userInfoProvider;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SurveyQuestion>>> GetQuestions(string projectId, [FromQuery] bool onlyIntegerQuestions, [FromQuery] bool onlyQuotasQuestions, CancellationToken cancellationToken)
    {
        var companyId = _userInfoProvider.CompanyId;
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);
        IEnumerable<SurveyQuestion> questions;
        if (onlyQuotasQuestions)
        {
            questions = await _surveyQuestionService.GetQuotaQuestions(companyId, survey, cancellationToken);
        }
        else
        {
            questions = await _surveyQuestionService.GetSurveyQuestions(survey, onlyIntegerQuestions, cancellationToken);
        }

        return Ok(questions);
    }
}