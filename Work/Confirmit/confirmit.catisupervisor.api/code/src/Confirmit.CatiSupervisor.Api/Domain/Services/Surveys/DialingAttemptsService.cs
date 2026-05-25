using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using ManagementMultimodeInstance;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;

public class DialingAttemptsService
{
    private readonly ITaskQueries _taskQueries;
    private readonly SurveysQueries _surveysQueries;
    private readonly DialingAttemptsQueries _dialingAttemptsQueries;

    public DialingAttemptsService(ITaskQueries taskQueries, SurveysQueries surveysQueries, DialingAttemptsQueries dialingAttemptsQueries)
    {
        _taskQueries = taskQueries;
        _surveysQueries = surveysQueries;
        _dialingAttemptsQueries = dialingAttemptsQueries;
    }

    public async Task<List<CatiDialingAttempt>> GetDialingAttempts(int companyId, string projectId, int interviewId)
    {
        var surveyId = await _surveysQueries.GetSurveyIdByProjectId(companyId, projectId);
        var task = await _taskQueries.GetInterviewerActivityData(companyId, surveyId, interviewId);
        
        if (task != null)
        {
            var dialingAttempts = task.Context.DialHistories?.Select(x => new CatiDialingAttempt() {
                DialId = x.DialId,
                StartTime = x.StartTime,
                FinishTime = x.FinishTime,
                RingTime = x.RingTime,
                DialerCallerId = x.DialerCallerId,
                CallOutcomeMetadata = x.CallOutcomeMetadata?.ToDictionary(x => x.Key, x => x.Value),
                DialerCallOutcome = (int?)x.DialerCallOutcome,
                TelephoneNumber = x.TelephoneNumber,
                DialerTelephoneNumber = string.Empty
            }).ToList() ?? new List<CatiDialingAttempt>();

            if (task.Context.ActiveDialId.HasValue)
            {
                var dialerTelephoneNumber = await _dialingAttemptsQueries.GetDialerTelephonyNumber(companyId, surveyId, interviewId);
                dialingAttempts.Add(new CatiDialingAttempt() {
                    DialId = task.Context.ActiveDialId.Value,
                    StartTime = task.Context.ActiveDialStart,
                    RingTime = task.Context.ActiveDialRingTime,
                    DialerCallerId = task.Context.ActiveDialDialerCallerId,
                    CallOutcomeMetadata = task.Context.ActiveDialCallOutcomeMetadata?.ToDictionary(x => x.Key, x => x.Value),
                    DialerCallOutcome = (int?)task.Context.ActiveDialCallOutcome,
                    TelephoneNumber = task.Context.ActiveDialTelephoneNumber,
                    DialerTelephoneNumber = dialerTelephoneNumber ?? string.Empty
                });
            }

            return dialingAttempts;
        }

        return await _dialingAttemptsQueries.GetDialingAttempts(companyId, surveyId, interviewId);
    }
}