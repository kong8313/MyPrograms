namespace Confirmit.NetCore.Cati.Framework.Common
{
    /// <summary>
    /// State of dialing.
    /// Note: The enum is used in DTO in Interviewer API.
    /// </summary>
    public enum DialingState
    {
        NotDefined = 0,
        Dialing = 1,
        Connected = 2,
        NotConnected = 3,
        Waiting = 4,
        Hold = 5
    }
}