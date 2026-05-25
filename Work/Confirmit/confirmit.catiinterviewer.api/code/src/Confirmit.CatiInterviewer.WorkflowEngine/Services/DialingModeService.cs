using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services;

public static class DialingModeService
{
    public static DialingMode GetDialingMode(SurveyInfo survey, InterviewInfo interview, DialType dialType)
    {
        if (survey == null)
            return DialingMode.Manual;

        var dialingMode = survey.DialingMode;

        if (interview != null && interview.DialingMode != DialingMode.Undefined)
            dialingMode = interview.DialingMode;

        if (dialType != DialType.Manual) return dialingMode;

        switch (dialingMode)
        {
            case DialingMode.Manual:
            case DialingMode.Preview:
            case DialingMode.SpecialDial:
                break;
            case DialingMode.Automatic:
            case DialingMode.Predictive:
                dialingMode = DialingMode.Preview;
                break;
            default:
                throw new Exception($"Unexpected dialing mode: {dialingMode}");
        }

        return dialingMode;
    }
}