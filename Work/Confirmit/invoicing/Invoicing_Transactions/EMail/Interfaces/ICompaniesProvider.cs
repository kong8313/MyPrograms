using System.Collections.Generic;

namespace InvoicingTransactions.EMail.Interfaces
{
    public interface ICompaniesProvider
    {
        List<CompanyInfo> GetCompanies();
    }
}
