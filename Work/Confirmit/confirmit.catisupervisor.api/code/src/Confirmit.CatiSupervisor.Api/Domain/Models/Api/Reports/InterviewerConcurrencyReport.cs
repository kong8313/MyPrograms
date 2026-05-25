using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports
{
    public class InterviewerConcurrencyReport
    {
        public List<InterviewerConcurrencyReportItem> Data { get; set; }

        public InterviewerConcurrencyReport()
        {
            Data = new List<InterviewerConcurrencyReportItem>();
        }
    }

    public class InterviewerConcurrencyReportItem
    {
        public DateTime Date { get; set; }
        public int ConcurrentLogins { get; set; }
        public int TotalLogins { get; set; }
    }

    public class LoginsCountModel
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
    }
}