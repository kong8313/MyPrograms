using Confirmit.Cati.Agent.Domain.Services;
using System.Collections.Generic;

namespace Confirmit.Cati.Agent.Handlers.ReviewSessionStatusChanged
{
    public class ReviewSessionStatusChangedMessage
    {
        public int CompanyId { get; set; }
        public string ProjectId { get; set; }
        public int[] InterviewIds { get; set; }
        public SessionStatus Status { get; set; }
    }
}