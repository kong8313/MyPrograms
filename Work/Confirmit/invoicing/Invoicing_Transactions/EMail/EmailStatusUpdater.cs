using InvoicingTransactions.Code;
using InvoicingTransactions.EMail.Interfaces;
using System.Globalization;
using System;
using System.IO;

namespace InvoicingTransactions.EMail
{
    public class EmailStatusUpdater
    {
        private readonly IEmailLogProvider _logProvider;

        private ExcelApplication _excelFile;

        private ExcelApplication Excel  
        {
            get
            {
                if (_excelFile == null)
                {
                    _excelFile = new ExcelApplication();
                    _excelFile.OpenFile(Settings.Default.TransactionsFilePath, false);
                }
                return _excelFile;
            }
        }

        public EmailStatusUpdater(IEmailLogProvider logProvider)
        {
            _logProvider = logProvider;
        }

        public void SetSuccessSendingStatus(string site, string companyName, string emails)
        {
            _logProvider.LogInfo(site, companyName, $"A message was sent to '{emails}' successfully");
            
            var sheet = Excel.GetExcelWorksheet(site);

            var workingRange = sheet.Range["A1"];
            var foundCol = workingRange.Find(companyName);
            if (foundCol != null)
            {
                sheet.Range[$"C{foundCol.Row}"].Value2 = "Sent";
                sheet.SaveAs(Settings.Default.TransactionsFilePath);
            }
            else
            {
                _logProvider.LogError(site, companyName, $"No company with name '{companyName}' in transactions file");
            }
        }

        public void SaveTransactionFile(string year, string monthName)
        {
            try
            {
                string saveTransactionFileFolder = Path.Combine(Settings.Default.SendingMailLogsPath, year);
                if (!Directory.Exists(saveTransactionFileFolder))
                {
                    Directory.CreateDirectory(saveTransactionFileFolder);
                }

                int monthNumber = DateTime.ParseExact(monthName, "MMMM", CultureInfo.InvariantCulture).Month;
                string saveTransactionFilePath = Path.Combine(saveTransactionFileFolder, $"{monthNumber} Transaction.xls");
                File.Copy(Settings.Default.TransactionsFilePath, saveTransactionFilePath, true);
            }
            catch (Exception ex)
            {
                Logger.Exception(ex, "Can't copy transaction file to sending mail logs folder");
            }
        }

        public void Close()
        {
            if (_excelFile != null)
            {
                _excelFile.CloseFile();
                _excelFile.Dispose();
            }
        }
    }
}
