namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum CallState
    {
        ToBeAddedFromSample = -3,
        LoadedToDialerPredictively = -2,
        InterviewInProgress = -1,
        ToBeDeleted = 0,
        DisabledByFCD = 1,
        Scheduled = 2,
        DisabledByUser = 3
    }
}
