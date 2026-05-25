namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public enum OperationType
    {
        Login = 1,
        LookupInterview,
        DeliveryInterview,
        NoCalls,
        SelectingInterview,
        Interviewing,
        Logout,
        Break,
        SelectingTaskChoice,
        SelectingSurvey,
        ApplyingTaskChoice,
        Confirm,
        Error,
        CompleteInterview,
        PredictiveLookupInterview,
        StartLinkedInterview,

        DetectTelephonyConfiguration,
        EditTelephonyConfiguration,
        LogoutFromDialer,
        LoginToDialer,
        ChangeSurveyOnDialer,

        Dialing,
        Redialing,
        ConfirmOperationResult,
        IncomingTransfer,
        OutgoingTransfer,
        LoginToSoftphone,
        
        SelectingDialType,
        
        IVRWaitingSchedule,

        ConfigureTaskChoiceWorkflow = 1000,
        DeliveryInterviewWorkflow,
        LookupInterviewWorkflow,
        InterviewingWorkflow,
        SetupTelephonyWorkflow,
        ApplyTelephonyWorkflow,
        LogoutWorkflow,
        ConfigureDialTypeWorkflow,
        ConfigureIVRWorkflow
    }
}