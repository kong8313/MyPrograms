using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InvoicingTransactions.InvoiceLogic
{
    public class PivotTableEntry
    {
        public int Transactions { get; set; }
        public int ActivityType { get; set; }
        public string Company { get; set; }
        public string Description { get; set; }
    }
}
