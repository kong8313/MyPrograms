using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class ConsoleStateReader
    {
        public static SurveyInfo GetSurvey(ConsoleState state)
        {
            if (state == null) return null;

            var operationState = state.ActiveOperation<IStateWithSurveyInfo>();
            
            return operationState?.Survey ?? state.TaskChoice?.Survey;
        }

        public static PersonInfo GetPerson(ConsoleState state)
        {
            return state?.Person;
        }

        public static InterviewInfo GetInterview(ConsoleState state)
        {
            var operationState = state?.ActiveOperation<IStateWithInterviewInfo>();
            
            return operationState?.Interview;
        }

        public static DialingMode? GetDialingMode(ConsoleState state)
        {
            if (state.Telephony.Dialer == null) return DialingMode.Manual;

            if (state.Person.DialType == DialType.Manual) return DialingMode.Preview;

            var interview = GetInterview(state);

            if (interview != null && interview.DialingMode != 0)
                return interview.DialingMode;

            return GetSurvey(state)?.DialingMode;
        }

        public static int GetDialerId(ConsoleState state)
        {
            return state.ActiveOperation<ConfigureTelephonyWorkflowController.State>()?.Configuration?.DialerId
                ?? state.Telephony.Dialer?.DialerId ?? 0;
        }
    }
}