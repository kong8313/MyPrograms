using Confirmit.NetCore.Rest.Resource;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Models
{
    public class CallHistory
    {
        public int Id { get; set; }

        public DateTime Time { get; set; }

        public DateTime EndTime { get; set; }

        public string SurveyId { get; set; }

        public int? InterviewId { get; set; }

        public string InterviewerName { get; set; }

        public int? InterviewerId { get; set; }

        public string TelephoneNumber { get; set; }

        public short? ExtendedStatus { get; set; }

        public string AaporCode { get; set; }

        public int? Duration { get; set; }
        
        public int? OpenEndReviewDuration { get; set; }

        public int? WaitingTime { get; set; }
        
        public int? PreviewTime { get; set; }
        
        public int? ConnectedTime { get; set; }
        
        public int? WrapTime { get; set; }
        
        public int CallCenterId { get; set; }
        public int? CallAttemptNumber { get; set; }
        
        public string Custom1 { get; set; }
        public string Custom2 { get; set; }
        public string Custom3 { get; set; }
        public string Custom4 { get; set; }
        public string Custom5 { get; set; }
    }
}
