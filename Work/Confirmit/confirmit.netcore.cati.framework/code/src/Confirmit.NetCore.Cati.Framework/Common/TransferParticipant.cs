namespace Confirmit.NetCore.Cati.Framework.Common
{
    /// <summary>
    /// Participant of interview transfer.
    /// Note: The structure is used as DTO in Interviewer API.
    /// </summary>
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class TransferParticipant
    {
        /// <summary>
        /// Type of participant - external or internal.
        /// </summary>
        public ParticipantType ParticipantType { get; set; }

        /// <summary>
        /// Contains telephone number or agentId depended by ParticipantType.
        /// </summary>
        public string Resource { get; set; }

        /// <summary>
        /// State of dialing to participant.
        /// </summary>
        public DialingState DialingState { get; set; }

        /// <summary>
        /// Outcome state of dialing to participant.
        /// </summary>
        public DialingStateOutcome DialingStateOutcome { get; set; }
    }
}