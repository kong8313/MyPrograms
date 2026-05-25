namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public class MessageCode
    {
        public const string TheSamePassword = "theSamePassword";
        public const string TooShortPassword = "tooShortPassword";
        public const string NonCompliantPassword = "nonCompliantPassword";

        public const string PasswordExpired = "passwordExpired";
        public const string PasswordNeedsChange = "passwordNeedsChange";
        public const string ExceededMaximumCatiInterviewersCount = "exceededMaximumCatiInterviewersCount";

        public const string IsNotInShift = "isNotInShift";
        public const string InterviewNotFound = "interviewNotFound";
        public const string InvalidAppointmentDateTime = "invalidAppointmentDateTime";
        public const string InvalidExpirationDateTime = "invalidExpirationDateTime";
        public const string WrongInterviewingState = "wrongInterviewingState";

        public const string OperationIsNotInterviewing = "operationIsNotInterviewing";

        public const string BbccDesktopLoginConflict = "bbccDesktopLoginConflict";

        public const string DynamicRespondentsCreationFeatureDisabled = "dynamicRespondentsCreationFeatureDisabled";
        public const string SurveyIsNotFound = "surveyIsNotFound";
        public const string SurveyIsClosed = "surveyIsClosed";
        public const string UnhandledError = "unhandledError";
        public const string UnexpectedEvent = "unexpectedEvent";
        public const string MultiLoginNotification = "multiLoginNotification";
        public const string SurveySwitchNotification = "surveySwitchNotification";
        public const string ReloginWithAnotherStationId = "reloginWithAnotherStationId";
        public const string ConfiguredDialerIdDoesNotExist = "configuredDialerIdDoesNotExist";
        public const string ConfiguredDialerIdDoesnotMatchInterviewerDialType = "configuredDialerIdDoesnotMatchInterviewerDialType";
        public const string ConfiguredDialerIdIsntActivated = "configuredDialerIdIsntActivated";
        public const string ConfiguredDialerIdDoesNotSupportTaskChoice = "configuredDialerIdDoesNotSupportTaskChoice";
        public const string TelephonyConfigurationProblem = "telephonyConfigurationProblem";

        public const string InterviewAlreadyBeenTakenOrDoesNotExist = "interviewAlreadyBeenTakenOrDoesNotExist";
        public const string AgentAlreadyLoggedInToDialer = "agentAlreadyLoggedInToDialer";
        public const string TelephonyProblem = "telephonyProblem";
        public const string WrongExtensionOrTelephoneNumber = "wrongExtensionOrTelephoneNumber";

        public const string ImproperLogout = "improperLogout";
        public const string PredictiveDialingAvailableOnlyInSurveySelectionMode = "predictiveDialingAvailableOnlyInSurveySelectionMode";

        public const string InterviewerGroupNotFound = "interviewerGroupNotFound";
        public const string ExternalNumberNotFound = "externalNumberNotFound";
        public const string TerminateSessionFailed = "terminateSessionFailed";
        public const string TelephoneNumberInBlacklist = "telephoneNumberInBlacklist";
        public const string SurveyIsNotPredictiveForAssistedDialType = "surveyIsNotPredictiveForAssistedDialType";
    }
}
