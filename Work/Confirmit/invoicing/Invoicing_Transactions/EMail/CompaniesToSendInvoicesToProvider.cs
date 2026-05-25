using System.Collections.Generic;
using System.Linq;
using InvoicingTransactions.Code;
using InvoicingTransactions.EMail.Interfaces;

namespace InvoicingTransactions.EMail
{
    public class CompaniesToSendInvoicesToProvider : ICompaniesProvider
    {
        public List<CompanyInfo> GetCompanies()
        {
            var companies = new List<CompanyInfo>();

            using (var localExcelFile = new ExcelApplication())
            {
                localExcelFile.OpenFile(Settings.Default.TransactionsFilePath, false);

                var sites = new List<string>(Settings.Default.Sites.Select(x => x.SiteName)) { "MERGE" };
                foreach (var site in sites)
                {
                    if (!localExcelFile.IsWorksheetExists(site))
                    {
                        continue;
                    }

                    localExcelFile.Worksheet = localExcelFile.GetExcelWorksheet(site);

                    var startIndex = GetStartedIndex(localExcelFile);

                    //TODO : probably a bit convoluted way to read Excel data :)
                    var companiesNames = localExcelFile.GetUsedRangeForColumn($"A{startIndex}")
                        .Select((value, index) => new { Name = value, Id = index });
                    var sentStatus = localExcelFile.GetEntireColumnDataFromSpecifiedCell($"C{startIndex}")
                        .Select((value, index) => new { Status = value, Id = index });

                    var companiesInfo =
                        from c in companiesNames
                        join s in sentStatus on c.Id equals s.Id
                        where s.Status?.ToLowerInvariant().Trim() == "y"
                        select new CompanyInfo
                        {
                            ConfirmitName = c.Name.Trim(),
                            Site = site
                        };

                    companies.AddRange(companiesInfo.ToList());
                }
            }

            return companies.OrderBy(x => x.ConfirmitName).ToList();
        }

        private int GetStartedIndex(ExcelApplication localExcelFile)
        {
            return localExcelFile.Worksheet.Range["A1"].Value2?.ToString() == "Company name" ? 2 : 1;
        }
    }
}
