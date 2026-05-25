namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum AsyncOperationType : byte
    {
        ActivateCalls = 0,
        EnableCalls = 1,
        MoveCalls = 2,
        MoveAndRescheduleCalls = 3,
        ChangePriorityOfCalls = 4,
        ChangeShiftTypeOfCalls = 5,
        AssignCalls = 6,
        RestoreSurvey = 7,
        DeleteCalls = 8,
        ChangeDialModeOfInterviews = 9,
        LaunchSurvey = 10,
        DeleteSurvey = 11,
        ConfigureClusteredQuota = 12,
        DeleteRespondents = 13,
        UpdateFcdQuota = 14,
        ExecuteRoutineMaintenance = 15,
        DeleteCallsByBlacklist = 16,
        InitializeDeleteCallsByBlacklist = 17,
        EditCalls = 18,
        SynchronizeRespondents = 19,
        RereadSurveyReplicatedData = 20,
        SampleUpload = 21
    }
}