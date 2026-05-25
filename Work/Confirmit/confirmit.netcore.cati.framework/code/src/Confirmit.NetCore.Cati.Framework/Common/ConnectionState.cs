namespace Confirmit.NetCore.Cati.Framework.Common
{
    /// <summary>
    /// Participant of interview transfer.
    /// Note: The structure is used as DTO in Interviewer API.
    /// </summary>
    public enum ConnectionState
    {
        NotDefined = 0,
        InitiatorToRespondent = 1,
        InitiatorToTarget = 2,
        TargetToRespondent = 3,
        Conference = 4
    }
}
