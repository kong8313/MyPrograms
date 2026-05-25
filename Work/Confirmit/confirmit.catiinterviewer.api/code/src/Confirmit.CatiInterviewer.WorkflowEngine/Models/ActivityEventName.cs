namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <summary>
    /// Centralized activity event names for IActivityLoggableEvent implementations.
    /// These names correspond to ActivityEventType IDs and are used for activity logging.
    /// </summary>
    public static class ActivityEventNames
    {
        // Login/Logout
        public const string LoggedIn = "logged_in";
        public const string LoggedOut = "logged_out";
        public const string InterviewerSessionForcedLogout = "logged_out_forced";
        public const string DialerLoggedIn = "dialer_logged_in";
        public const string DialerLoggedOut = "dialer_logged_out";
        public const string SoftphoneLoggedIn = "softphone_logged_in";
        public const string TaskChoiceSelected = "task_choice_selected";
        public const string DialTypeSelected = "dial_type_selected";

        // Authentication
        public const string InterviewerLoginFailed = "login_failed";
        public const string InterviewerLocked = "interviewer_locked";
        public const string PasswordChanged = "password_changed";

        // Interviewer Connection
        public const string ClientWebsocketConnected = "client_websocket_connected";
        public const string ClientWebsocketDisconnected = "client_websocket_disconnected";

        // Manual Selection Screen
        public const string ManualInterviewSelected = "manual_interview_selected";
        public const string InterviewCreated = "interview_created";
        public const string SurveysListFetched = "surveys_list_fetched";
        public const string SurveyInterviewsListFetched = "survey_interviews_list_fetched";

        // Interviewing
        public const string InterviewLookupPerformed = "interview_lookup_performed";
        public const string InterviewStarted = "interview_started";
        public const string InterviewFirstPageLoaded = "interview_first_page_loaded";
        public const string OpenEndReviewStarted = "open_end_review_started";
        public const string InterviewCompleted = "interview_completed";
        public const string AppointmentSet = "appointment_set";
        public const string InterviewAppointmentFetched = "interview_appointment_fetched";
        public const string InterviewerAppointmentsListFetched = "interviewer_appointments_list_fetched";
        public const string AutomaticSurveyChanged = "automatic_survey_changed";

        // Dialing
        public const string CallDialed = "call_dialed";
        public const string CallRedialed = "call_redialed";
        public const string CallHangup = "call_hangup";

        // Dialer notifications
        public const string DialerPreviewInPredictiveCallReady = "dialer_preview_in_predictive_call_ready";
        public const string DialerCallConnected = "dialer_call_connected";
        public const string DialerCallNotConnected = "dialer_call_not_connected";
        public const string DialerTransferStateChanged = "dialer_transfer_state_changed";
        public const string DialerAgentStateChanged = "dialer_agent_state_changed";
        public const string DialerCallDroppedByRespondent = "dialer_call_dropped_by_respondent";

        // Breaks
        public const string BreakStarted = "break_started";
        public const string BreakCompleted = "break_completed";
        public const string PendingBreakSet = "pending_break_set";
        public const string PendingBreakCleared = "pending_break_cleared";

        // Call transfers
        public const string TransferStarted = "transfer_started";
        public const string TransferCompleted = "transfer_completed";
        public const string TransferConnectionStateSet = "transfer_connection_state_set";
        public const string TransferCanceled = "transfer_canceled";

        // Intents
        public const string PendingLogoutSet = "pending_logout_set";
        public const string PendingLogoutCleared = "pending_logout_cleared";
        public const string PendingInterviewModeChangeSet = "pending_interview_mode_change_set";
        public const string PendingInterviewModeChangeCleared = "pending_interview_mode_change_cleared";
    }
}
