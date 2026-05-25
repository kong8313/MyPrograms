namespace Confirmit.NetCore.Cati.Framework.Common
{
    /// <summary>
    /// Outcome state of dialing.
    /// Note: The enum is used in DTO in Interviewer API.
    /// </summary>
    public enum DialingStateOutcome
    {
        NotDefined = 1,
        Connected = 2,
        Busy = 3,
        NoReply = 4
    }
}