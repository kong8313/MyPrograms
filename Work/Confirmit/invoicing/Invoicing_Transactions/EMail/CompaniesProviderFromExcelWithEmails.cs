using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using InvoicingTransactions.Code;
using InvoicingTransactions.EMail.Interfaces;
using InvoicingTransactions.Helpers;
using InvoicingTransactions.InvoiceLogic;
using InvoicingTransactions.Properties;

namespace InvoicingTransactions.EMail
{
    public class CompaniesProviderFromExcelWithEmails : ICompaniesProvider
    {
        public List<CompanyInfo> GetCompanies()
        {
            using (var localExcelFile = new ExcelApplication())
            {
                Logger.Info($"Opening companies file...");
                localExcelFile.OpenFile(Settings.Default.CompaniesFilePath, false);

                Logger.Info($"Validating companies file...");
                if (!InvoicingLogic.ValidateRightFormatCompaniesFile(localExcelFile))
                {
                    throw new ConfigurationErrorsException($"Please check structure and data of the file '{Settings.Default.CompaniesFilePath}'.");
                }

                localExcelFile.Worksheet = localExcelFile.GetExcelWorksheet(Resources.Prepaid_Transactions);

                //TODO : probably not the best way to read Excel data :) 
                var confirmitCompanies = localExcelFile.GetEntireColumnDataFromSpecifiedCell("A" + Constants.CompaniesConstants.StartingRowCompaniesFile)
                    .Select((value, index) => new { Name = value, Id = index });
                var realCompanies = localExcelFile.GetEntireColumnDataFromSpecifiedCell("B" + Constants.CompaniesConstants.StartingRowCompaniesFile)
                    .Select((value, index) => new { Name = value, Id = index });
                var sites = localExcelFile.GetEntireColumnDataFromSpecifiedCell("C" + Constants.CompaniesConstants.StartingRowCompaniesFile)
                    .Select((value, index) => new { Name = value, Id = index });
                var emailTickets = localExcelFile.GetEntireColumnDataFromSpecifiedCell("G" + Constants.CompaniesConstants.StartingRowCompaniesFile)
                    .Select((value, index) => new { Emails = EmailValidator.ConvertToCorrectEmailsString(value), Id = index });
                
                var companiesInfo =
                    from cc in confirmitCompanies
                    where !string.IsNullOrEmpty(cc.Name)
                    join rc in realCompanies on cc.Id equals rc.Id
                    join em in emailTickets on cc.Id equals em.Id
                    join s in sites on cc.Id equals s.Id
                    select new CompanyInfo
                    {
                        ConfirmitName = cc.Name?.Trim(),
                        RealName = rc.Name?.Trim(),
                        Site = s.Name,
                        Emails = em.Emails
                    };

                return companiesInfo.ToList();
            }
        }
    }
}
