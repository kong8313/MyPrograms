namespace Confirmit.NetCore.Cati.Framework.Common
{
    public enum DialState
    {
        /// <summary>
        /// Respondent is connected to line and routed to active agent/interviewer.
        /// </summary>
        Connected = 1,

        /// <summary>
        /// Respondent is connected to line, but not routed to active agent/interviewer yet. Used for inbound call, then agent/interviewer isn't connected/routed to respondent yet.
        /// </summary>
        Pending = 2,

        /// <summary>
        /// We are attempting to connect/dial to respondent.
        /// </summary>
        Dialing = 3,

        /// <summary>
        /// We are transferring a connected respondent from one agent to another. In this case respondent can be stay in any routing state. so respondent can be routed/connected to some agent, or not.
        /// </summary>
        Transferring = 4,

        /// <summary>
        /// Sent to dialer
        /// </summary>
        Queueing = 5
    }
}
