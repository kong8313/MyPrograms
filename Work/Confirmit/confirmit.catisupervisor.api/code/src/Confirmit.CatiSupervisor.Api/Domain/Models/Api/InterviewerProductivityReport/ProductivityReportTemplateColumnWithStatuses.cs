using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport
{
    public class ProductivityReportTemplateColumnWithStatuses: ProductivityReportTemplateColumn
    {
        public bool Visible { get; set; }
        public bool IsIncludeStatuses { get; set; }
        public List<int> ExtendedStatuses { get; set; }
    }
}