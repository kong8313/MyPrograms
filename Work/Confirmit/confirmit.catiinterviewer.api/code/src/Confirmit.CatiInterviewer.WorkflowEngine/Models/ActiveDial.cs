using System;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class ActiveDial
    {
        public long Id { get; set; }
        public CallTypes Type { get; set; }
        public int DialerId { get; set; }
        public string DialerTelephoneNumber { get; set; }
        public string RespondentTelephoneNumber { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? AnswerTime { get; set; }
        public string InboundCallId { get; set; }
        public string TransferId { get; set; }
        public int InitialSurveyId { get; set; }
        public DialState State { get; set; }
        public int SurveyId { get; set; }
        public long CampaignId { get; set; }
        public int InterviewId { get; set; }
        public int CallId { get; set; }
        public int MainPersonId { get; set; }
        public string JsonTransferState { get; set; }
        public TransferType? TransferType { get; set; }
        public string DialerCallerId { get; set; }
        public int? RingTime { get; set; }
        public string JsonCallOutcomeMetadata { get; set; }
        public CallOutcome? DialerCallOutcome { get; set; }
    }
}
