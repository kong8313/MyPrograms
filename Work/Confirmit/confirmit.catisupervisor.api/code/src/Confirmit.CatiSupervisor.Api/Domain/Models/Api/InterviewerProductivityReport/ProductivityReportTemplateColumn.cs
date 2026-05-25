using System;
using System.Xml.Serialization;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport
{
    [XmlInclude(typeof(ProductivityReportTemplateColumnWithStatuses))]
    public class ProductivityReportTemplateColumn
    {
        public string DisplayName { get; set; }
        public string StandardColumnName { get; set; }
    }
}