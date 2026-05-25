using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using InvoicingTransactions.Code;
using InvoicingTransactions.EMail.Interfaces;
using SendGrid.Helpers.Mail;

namespace InvoicingTransactions.EMail
{
    public class EmailProcessor : IEmailProcessor
    {
        private readonly ICompaniesProvider _companiesProviderWithEMails;
        private readonly ICompaniesProvider _companiesToSend;
        private readonly IEmailClient _emailClient;
        private readonly EmailStatusUpdater _emailStatusUpdater;
        private readonly string  _month;
        private readonly string _year;

        public EmailProcessor(ICompaniesProvider companiesWithEMails, ICompaniesProvider companiesToSend, IEmailClient emailClient, string month, string year, EmailStatusUpdater emailStatusUpdater)
        {
            _companiesProviderWithEMails = companiesWithEMails;
            _companiesToSend = companiesToSend;
            _emailClient = emailClient;
            _emailStatusUpdater = emailStatusUpdater;
            _month = month;
            _year = year;
        }

        public async Task<bool> ProcessEmails(string from, ProgressBar ctlProgress)
        {
            var startTime = DateTime.Now;

            var companiesFromCompaniesFile = _companiesProviderWithEMails.GetCompanies();
            Logger.Info($"{companiesFromCompaniesFile.Count} companies were load from companies file");

            var companiesFromTransactionFile = _companiesToSend.GetCompanies();
            Logger.Info($"{companiesFromTransactionFile.Count} companies were load from transaction file");

            var companiesToSend = new List<CompanyInfo>();
            foreach (var companyFromTransactionFile in companiesFromTransactionFile)
            {
                Logger.Info($"Company {companyFromTransactionFile.ConfirmitName} ({companyFromTransactionFile.Site} site) invoice selected to be sent");

                var company = companiesFromCompaniesFile.FirstOrDefault(x => x.ConfirmitName == companyFromTransactionFile.ConfirmitName && x.Site == companyFromTransactionFile.Site);
                if (company == null)
                {
                    Logger.Error($"Company {companyFromTransactionFile.ConfirmitName} ({companyFromTransactionFile.Site} site) does not have corresponding row in the Companies.xls (see column A and C). Please check company spelling and extra spaces.");
                }
                else if (!myStringUtils.IsEmailIgnored(company.Emails))
                {
                    companiesToSend.Add(company);
                }
            }
           
            if (!companiesToSend.Any())
            {
                Logger.Error(@"ERROR : No companies available to send emails to. Please check Transactions.xlsx and Companies.xls file. " +
                                             @"Companies in Transactions file should have matching companies in Companies file (from column A).");
                return false;
            }

            int errorsCount = 0;
            ctlProgress.Maximum = companiesToSend.Count;
            foreach (var company in companiesToSend)
            {
                try
                {
                    if (string.IsNullOrEmpty(company.Emails))
                    {
                        IncrementProgressBar(ctlProgress);
                        Logger.Warn(
                            $"An emails message should be sent to the company {company.ConfirmitName} ({company.Site} site) but there is " +
                            "no correlated emails in the Companies.xls, so email was not sent to this company. It is not a problem if a company's " +
                            "invoice was merged. Put 'ignore' to email cell related to the company to remove this warning.");
                        continue;
                    }

                    var mailMessage = PrepareMailMessage(from, company);
                    await _emailClient.SendAsync(mailMessage);

                    _emailStatusUpdater.SetSuccessSendingStatus(company.Site, company.ConfirmitName, company.Emails);
                }
                catch (Exception ex)
                {
                    Logger.Exception(ex, $"{company.Site}:{company.ConfirmitName}. An error has occurred while sending emails.");
                    errorsCount++;
                }

                IncrementProgressBar(ctlProgress);
            }
           
            Logger.Info($"Elapsed time : {DateTime.Now - startTime}. Errors count: {errorsCount}");
            _emailStatusUpdater.SaveTransactionFile(_year, _month);

            return errorsCount == 0;
        }

        private void IncrementProgressBar(ProgressBar ctlProgress)
        {
            ctlProgress.Increment(1);
            Application.DoEvents();
        }

        private SendGridMessage PrepareMailMessage(string from, CompanyInfo company)
        {
            var msg = new SendGridMessage
            {
                From = new EmailAddress(from),
                Subject = $"Forsta Plus SaaS Usage Report for {company.RealName}",
                PlainTextContent = $@"
Dear All,

Please find attached your usage report for {_month}.

Best Regards
Forsta Technical Support
Forsta | Voice of the Customer, Employee Engagement, and Market Research
"
            };

            var fileName = $"Transactions_{company.ConfirmitName}_{_year}.xls";
            var filePath = Path.Combine(Settings.Default.InvoicesFolder, _year, company.RealName, fileName);

            if (!File.Exists(filePath))
            {
                throw new Exception($"File '{filePath}' does not exist. Can't send mail to {company.RealName}");
            }

            byte[] byteData = File.ReadAllBytes(filePath);
            msg.AddAttachment(fileName, Convert.ToBase64String(byteData), "application/vnd.ms-excel", "attachment");

            var emails = company.Emails.Split(',').Select(x => new EmailAddress(x)).ToList();
            msg.AddTos(emails);

            return msg;
        }
    }
}
