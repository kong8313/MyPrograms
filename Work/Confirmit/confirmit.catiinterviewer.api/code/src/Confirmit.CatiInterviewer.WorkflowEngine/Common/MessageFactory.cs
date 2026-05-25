using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public static class MessageFactory
    {
        public static Message CreateMultiLoginNotification()
        {
            return new Message
            {
                Severity = Severity.Info,
                MessageCode = MessageCode.MultiLoginNotification
            };
        }

        public static Message CreateSurveySwitchNotification(string surveyName, string projectId)
        {
            return new Message
            {
                Severity = Severity.Info,
                MessageCode = MessageCode.SurveySwitchNotification,
                Parameters = new Dictionary<string, string> { { "surveyName", surveyName }, { "projectId", projectId } }
            };
        }

        public static Message CreateSurveyNotFoundWarning(string projectId)
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.SurveyIsNotFound,
                Parameters = new Dictionary<string, string> { { "projectId", projectId } }
            };
        }

        public static Message CreateDynamicRespondentsCreationFeatureDisabledWarning(string projectId)
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.DynamicRespondentsCreationFeatureDisabled,
                Parameters = new Dictionary<string, string> { { "projectId", projectId } }
            };
        }

        public static Message CreateUnhandledError(string correlationId, string taskName)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.UnhandledError,
                Parameters = new Dictionary<string, string> { { "correlationId", correlationId }, { "taskName", taskName } }
            };
        }

        public static Message CreateUnexpectedEventError(IEvent evt)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.UnexpectedEvent,
                Parameters = new Dictionary<string, string> { { "eventName", evt.ToString() } }
            };
        }

        public static Message CreateSurveyIsClosedWarning(string projectId)
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.SurveyIsClosed,
                Parameters = new Dictionary<string, string> { { "projectId", projectId } }
            };
        }

        public static Message CreateReloginWithAnotherStationIdWarning(string usedStationId, string newStationId)
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.ReloginWithAnotherStationId,
                Parameters = new Dictionary<string, string> { { "usedStationId", usedStationId }, { "newStationId", newStationId } }
            };
        }

        public static Message CreateConfiguredDialerIdDoesNotExistError(int dialerId)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.ConfiguredDialerIdDoesNotExist,
                Parameters = new Dictionary<string, string> { { "dialerId", dialerId.ToString() } }
            };
        }

        public static Message CreateConfiguredDialerIdDoesNotMatchInterviewerDialTypeError(int dialerId,
            DialType dialerDialType, DialType interviewerDialType)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.ConfiguredDialerIdDoesnotMatchInterviewerDialType,
                Parameters = new Dictionary<string, string>
                {
                    { "dialerId", dialerId.ToString() },
                    { "dialerDialType", dialerDialType.ToString() },
                    { "interviewerDialType", interviewerDialType.ToString() }
                }
            };
        }

        public static Message CreateConfiguredDialerIdIsntActivatedError(int dialerId)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.ConfiguredDialerIdIsntActivated,
                Parameters = new Dictionary<string, string> { { "dialerId", dialerId.ToString() } }
            };
        }

        public static Message CreateConfiguredDialerIdDoesNotSupportTaskChoiceError(int dialerId, TaskChoiceMode taskChoice)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.ConfiguredDialerIdDoesNotSupportTaskChoice,
                Parameters = new Dictionary<string, string>
                {
                    { "dialerId", dialerId.ToString() },
                    {"taskChoice", taskChoice.ToString() },
                }
            };
        }

        public static Message CreateTelephonyConfigurationProblemError()
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.TelephonyConfigurationProblem,
                Parameters = new Dictionary<string, string> { }
            };
        }

        public static Message CreateInterviewAlreadyBeenTakenOrDoesNotExistError()
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.InterviewAlreadyBeenTakenOrDoesNotExist
            };
        }

        public static Message CreateSurveyIsClosedError(string surveyName, string projectId)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.SurveyIsClosed,
                Parameters = new Dictionary<string, string> { { "surveyName", surveyName }, { "projectId", projectId } }
            };
        }

        public static Message CreateAgentAlreadyLoggedInToDialerWarning(int dialerId)
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.AgentAlreadyLoggedInToDialer,
                Parameters = new Dictionary<string, string> { { "dialerId", dialerId.ToString() } }
            };
        }

        public static Message CreateImproperLogoutWarning()
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.ImproperLogout,
            };
        }

        public static Message CreateTelephonyProblemError(DialerErrorCode code, string stationId)
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.TelephonyProblem,
                Parameters = new Dictionary<string, string> { { "code", code.ToString() }, { "stationId", stationId } }
            };
        }

        public static Message CreateCanNotUseTelephonyWarning(string surveyName, string projectId)
        {
            return new Message
            {
                Severity = Severity.Info,
                MessageCode = MessageCode.PredictiveDialingAvailableOnlyInSurveySelectionMode
            };
        }

        public static Message CreateInterviewerGroupNotFoundError(string groupName)
        {
            return new Message()
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.InterviewerGroupNotFound,
                Parameters = new Dictionary<string, string> { { "groupName", groupName } }
            };
        }

        public static Message CreateExternalNumberNotFoundError(string externalNumber)
        {
            return new Message()
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.ExternalNumberNotFound,
                Parameters = new Dictionary<string, string> { { "externalNumber", externalNumber } }
            };
        }
        
        public static Message CreateWrongExtensionOrTelephonyNumberError()
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.WrongExtensionOrTelephoneNumber
            };
        }

        public static Message CreateTerminateSessionFailedError()
        {
            return new Message
            {
                Severity = Severity.Error,
                MessageCode = MessageCode.TerminateSessionFailed
            };
        }

        public static Message CreateTelephoneNumberInBlacklistWarning()
        {
            return new Message
            {
                Severity = Severity.Warning,
                MessageCode = MessageCode.TelephoneNumberInBlacklist
            };
        }

        public static Message CreateSurveyIsNotPredictiveForAssistedDialTypeInfo(string surveyName, string projectId)
        {
            return new Message
            {
                Severity = Severity.Info,
                MessageCode = MessageCode.SurveyIsNotPredictiveForAssistedDialType,
                Parameters = new Dictionary<string, string> { { "surveyName", surveyName }, { "projectId", projectId } }
            };
        }
    }
}
