using System;
using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport
{
    public class InterviewerProductivityReportTemplate
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateCreated { get; set; }
        public string CreatorName { get; set; }
        public string CreatorLogin { get; set; }
        public byte AccessType { get; set; }
        public DateTime LastModified { get; set; }
        public bool IsPortrait { get; set; }
        public bool IsDefault { get; set; }
        public bool IncludeZeroValues { get; set; }
        public bool ShowDialerAttempts { get; set; }
        public bool IncludeBreakTimeInCalculations { get; set; }
        public bool CanAccessTypeBeChanged { get; set; }
        public bool SplitBySurvey { get; set; }
        public TimeRepresentationType TimeRepresentationType { get; set; }

        [JsonProperty(ItemTypeNameHandling = TypeNameHandling.Auto)]
        public List<ProductivityReportTemplateColumn> Columns { get; set; }
    }
}