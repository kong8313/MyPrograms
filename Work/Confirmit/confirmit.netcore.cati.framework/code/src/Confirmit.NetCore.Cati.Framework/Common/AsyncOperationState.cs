namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum AsyncOperationState : byte
    {
        Queued = 0,
        Executing = 1,
        Completed = 2,
        PartiallyCompleted = 3,
        Failed = 4,
        Aborted = 5,
        Hanged = 6
    }
}