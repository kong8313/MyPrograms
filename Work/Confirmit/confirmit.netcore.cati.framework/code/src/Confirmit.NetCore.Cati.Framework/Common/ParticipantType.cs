namespace Confirmit.NetCore.Cati.Framework.Common
{
    /// <summary>
    /// Type of participant.
    /// Note: The enum is used in DTO in Interviewer API.
    /// </summary>
    public enum ParticipantType
    {
        /// <summary>
        /// Unspecified resource.
        /// </summary>
        NotDefined = 0,

        /// <summary>
        /// External, determinate by telephone number.
        /// </summary>
        External = 1,

        /// <summary>
        /// Agent, internal, determinate by agentId.
        /// </summary>
        Agent = 2,

        /// <summary>
        /// Agent group, internal.
        /// </summary>
        AgentGroup = 3
    }
}