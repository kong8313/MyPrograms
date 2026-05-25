using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport
{
    public class InterviewerProductivityReportTemplateForList
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatorName { get; set; }
        public DateTime LastModified { get; set; }
        public bool IsDefault { get; set; }
        public byte AccessType { get; set; }
    }
}