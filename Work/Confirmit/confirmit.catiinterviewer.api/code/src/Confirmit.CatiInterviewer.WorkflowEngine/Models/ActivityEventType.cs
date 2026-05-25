namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public static class ActivityEventType
    {
        // Interviewer login / logout
        public const int InterviewerLoggedIn = 1001;
        public const int InterviewerLoginFailed = 1002;
        public const int InterviewerLocked = 1003;
        public const int InterviewerLoggedOut = 1004;
        public const int PendingLogoutSet = 1005;
        public const int PendingLogoutCleared = 1006;
        public const int PendingInterviewModeChangeSet = 1007;
        public const int PendingInterviewModeChangeCleared = 1008;
        public const int PasswordChanged = 1009;
        public const int SoftphoneLoggedIn = 1010;
        public const int DialerLoggedIn = 1011;
        public const int DialerLoggedOut = 1012;
        public const int TaskChoiceSelected = 1013;
        public const int DialTypeSelected = 1014;

        // Interviewer session
        public const int InterviewerSessionForcedLogout = 1101;
        public const int ClientWebsocketConnected = 1102;
        public const int ClientWebsocketDisconnected = 1103;

        // Breaks
        public const int PendingBreakSet = 1201;
        public const int PendingBreakCleared = 1202;
        public const int BreakStarted = 1203;
        public const int BreakEnded = 1204;

        // Appointments
        public const int InterviewerAppointmentsListFetched = 1301;
        public const int InterviewAppointmentFetched = 1302;
        public const int InterviewAppointmentSet = 1303;

        // Manual selection screen
        public const int SurveysListFetched = 1401;
        public const int SurveyInterviewsListFetched = 1402;
        public const int InterviewCreated = 1403;
        public const int InterviewSelected = 1404;

        // Interviewing
        public const int InterviewLookupPerformed = 1501;
        public const int InterviewStarted = 1502;
        public const int InterviewFirstPageLoaded = 1503;
        public const int OpenEndReviewStarted = 1504;
        public const int InterviewCompleted = 1505;

        // Dialing
        public const int CallDialed = 1601;
        public const int CallRedialed = 1602;
        public const int CallHangup = 1603;

        // Call transfers
        public const int TransferStarted = 1701;
        public const int TransferCompleted = 1702;
        public const int TransferConnectionStateSet = 1703;
        public const int TransferCanceled = 1704;

        // Dialer notifications
        public const int DialerPreviewInPredictiveCallReady = 1901;
        public const int DialerCallConnected = 1902;
        public const int DialerCallNotConnected = 1903;
        public const int DialerTransferStateChanged = 1904;
        public const int DialerAgentStateChanged = 1905;
        public const int DialerCallDroppedByRespondent = 1906;

        // Other
        public const int AutomaticSurveyChanged = 2101;
    }
}
