using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class ExcelReportData
{
    public IEnumerable<IEnumerable<CellData>> Items { get; set; }
    public IEnumerable<CellData> Values { get; set; }
}