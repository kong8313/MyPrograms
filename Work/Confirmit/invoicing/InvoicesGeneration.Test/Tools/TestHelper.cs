using InvoicingTransactions.Code;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InvoicesGeneration.Test.Tools
{
    public class TestHelper
    {
        public void CheckUpdatesInExcelFile()
        {
            const string sent = "Sent";
            const string y = "Y";

            using var excelFile = new ExcelApplication();
            excelFile.OpenFile(Settings.Default.TransactionsFilePath, true);

            var sheet = excelFile.GetExcelWorksheet("UK");

            Assert.AreEqual(sent, sheet.Range["C1"].Text.ToString());
            Assert.AreEqual(y, sheet.Range["C2"].Text.ToString());

            sheet = excelFile.GetExcelWorksheet("AUS");

            Assert.AreEqual(sent, sheet.Range["C1"].Text.ToString());
            Assert.AreEqual(sent, sheet.Range["C2"].Text.ToString());
            Assert.AreEqual(y, sheet.Range["C3"].Text.ToString());

            excelFile.CloseFile();
        }
    }
}
