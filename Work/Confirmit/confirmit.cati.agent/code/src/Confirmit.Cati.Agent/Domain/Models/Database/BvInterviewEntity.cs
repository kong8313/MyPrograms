using System;

namespace Confirmit.Cati.Agent.Domain.Models.Database
{
    public partial class BvInterviewEntity
    {
        public int ID { get; set; }

        public int SurveySID { get; set; }

        public string TelephoneNumber { get; set; }

        public string RespondentName { get; set; }

        public int? TimezoneID { get; set; }

        public int TransientState { get; set; }

        public DateTime? LastCallTime { get; set; }

        public int? LastCallPersonSID { get; set; }

        public int? Duration { get; set; }

        public string ExtensionNumber { get; set; }

        public string ConfirmitSid { get; set; }

        public int BatchID { get; set; }

        public byte LastChannelID { get; set; }

        public byte DialingMode { get; set; }

        public int DialerId { get; set; }

        public bool IsSentToReview { get; set; }

        public byte DialTypeId { get; set; }

        public byte ReviewStatus { get; set; }
    }
}
