using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FastExcelLibrary;
using InvoicingTransactions.InvoiceLogic;
using Microsoft.Office.Interop.Excel;
using Constants = InvoicingTransactions.Helpers.Constants;
using DataTable = System.Data.DataTable;
using Application = System.Windows.Forms.Application;

namespace InvoicingTransactions.Code
{
    public class InvoicingEngine
    {
        private const int LimitBlanksColumns = 5;

        public static int CalculateNumActivitiesCompanyHas(DataTable ruleData)
        {
            int blankColumns = 0;
            int lastRow = 1;
            for (int colIndex = 0; blankColumns <= LimitBlanksColumns && colIndex < ruleData.Rows[Constants.RuleConstants.StartingRowRuleFile - 2].ItemArray.Length; colIndex++)
            {
                if (ruleData.Rows[Constants.RuleConstants.StartingRowRuleFile - 2].ItemArray[colIndex].ToString().Length == 0)
                {
                    blankColumns++;
                }
                else
                {
                    lastRow = colIndex;
                    blankColumns = 0;
                }
            }

            return lastRow;
        }

        public static string GetMarkForEmailSending(List<MergeCompanyInfo> mergeInfo, string companyName)
        {
            var companyNameLower = companyName.ToLowerInvariant();

            // Skip mailing to all our companies
            if (companyNameLower.Contains("confirmit") || companyNameLower.Contains("press ganey") || companyNameLower.Contains("forsta"))
                return string.Empty;

            // Skip mailing to all companies that will be merged to one company
            if (mergeInfo.Any(x => x.MergingCompanyInfos.Any(y => y.RealCompanyName.ToLowerInvariant() == companyNameLower)))
                return string.Empty;

            return "y";
        }

        public static void PrepareHeaderSheet(string companyName, _Worksheet worksheet)
        {
            // Company Name
            worksheet.Range["C3"].Value2 = companyName;

            // Current Month
            worksheet.Range["C4"].Value2 = InvoicingLogic.SelectedMonth.ToUpper();
        }

        public static string FindCell(Range activities, string searchText)
        {
            foreach (Range cell in activities.Cells)
            {
                if (cell.Value2 != null && cell.Value2.ToString().Equals(searchText, StringComparison.InvariantCultureIgnoreCase))
                {
                    return cell.Address;
                }
            }

            return null;
        }

        public static decimal LoadRemainingTransactions(
            string objCompanyNameFirm,
            string objCompanyNameReal,
            DataTable ruleData,
            int companyRow)
        {
            // Load the Remaining Transactions (Column G)
            if (InvoicingLogic.SelectedMonth.ToUpper() != "JANUARY")
            {
                var remainingTran = SetRemainingTransactions(ruleData.Rows[companyRow].ItemArray[6].ToString());

                if (remainingTran == 0)
                {
                    Logger.Warn($"The rule file doesn't contain remaining transaction value for company '{objCompanyNameFirm}'.");
                }

                return remainingTran;
            }

            return LoadRemainingTransactionsFromPreviousInvoice(objCompanyNameFirm, objCompanyNameReal);
        }

        public static decimal LoadRemainingTransactionsFromPreviousInvoice(
            string objCompanyNameFirm, string objCompanyNameReal, string sheetName = "Totals")
        {
            // If it is January we will get the remaining transaction from Prev year invoice.
            // Create fullPath
            if (int.TryParse(InvoicingLogic.SelectedYear, out int intYear))
                intYear--;

            // Get the name of company Invoice file from Prev Year
            string nameFile = "Transactions_" + objCompanyNameFirm + "_" + intYear;
            string fullPath = Path.Combine(Settings.Default.InvoicesFolder, $"{intYear}\\{objCompanyNameReal}\\{nameFile}.xls");

            var dInfo = new FileInfo(fullPath);
            if (!dInfo.Exists)
            {
                Logger.Warn($"File '{fullPath}' is not exist so it is impossible to get remaining transaction value for company '{objCompanyNameFirm}'.");
                return 0;
            }

            var totalData = new FastExcelProvider().GetExcelData(fullPath, sheetName);
            var e32Value = totalData.Rows[31].ItemArray[4] is DBNull
                ? ""
                : totalData.Rows[31].ItemArray[4].ToString();
            return SetRemainingTransactions(e32Value);
        }

        private static decimal SetRemainingTransactions(string remainingTrans)
        {
            try
            {
                return !string.IsNullOrEmpty(remainingTrans) ? decimal.Parse(remainingTrans) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static bool DoAllCompaniesHaveUniqueNames(DataTable ruleData)
        {
            var companies = new HashSet<string>();
            int rowNumber = Constants.RuleConstants.StartingRowRuleFile;

            do
            {
                var companyName = ruleData.Rows[rowNumber].ItemArray[0].ToString().Trim();
                if (string.IsNullOrEmpty(companyName))
                {
                    Logger.Warn($"Looks like the file has empty lines at the end. Row number with the empty company name is '{rowNumber + 1}'. If it is a line at the middle of the file you should verify your file structure because all companies after this line will be ignored.");
                    break;
                }

                if (!companies.Add(companyName))
                {
                    Logger.Error($"Confirmit company name '{companyName}' is not unique. Verify that all companies have unique names in the rule file.");
                    return false;
                }

                rowNumber += 3;
            }
            while (rowNumber < ruleData.Rows.Count);

            return true;
        }

        public static List<ActivityType> GetActivityListFromRuleFile(
            DataTable ruleData,
            int rowNumber,
            int startingColumnRuleFile,
            int numActivitiesIDs)
        {
            var companyActivityList = new List<ActivityType>();

            // Get Activity list
            for (int activityColumn = startingColumnRuleFile; activityColumn <= numActivitiesIDs; activityColumn++)
            {
                string localDisplay = ruleData.Rows[rowNumber + 1].ItemArray[activityColumn].ToString();

                if (string.Compare(localDisplay, "yes", StringComparison.OrdinalIgnoreCase) == 0)
                {
                    int localId = Convert.ToInt32(ruleData.Rows[Constants.RuleConstants.StartingRowRuleFile - 2].ItemArray[activityColumn].ToString());
                    string localDescription = ruleData.Rows[Constants.RuleConstants.StartingRowRuleFile - 1].ItemArray[activityColumn].ToString();

                    string localApplPricing = ruleData.Rows[rowNumber].ItemArray[activityColumn].ToString();

                    double localUnitCharge = myStringUtils.TransformUnitCharge(ruleData.Rows[rowNumber + 2].ItemArray[activityColumn].ToString());

                    var objActivity = new ActivityType(localId, localDescription, localApplPricing, localUnitCharge, localDisplay);
                    companyActivityList.Add(objActivity);
                }

            }

            return companyActivityList;
        }

        public static void IncrementProgressBar(ProgressBar ctlProgress)
        {
            ctlProgress.Increment(1);
            Application.DoEvents();
        }

        public static _Worksheet MakeTitleForTransactionFile(_Worksheet worksheet)
        {
            worksheet.UsedRange.ClearContents();

            worksheet.Range["A1"].EntireColumn.ColumnWidth = 40;
            worksheet.Range["B1"].EntireColumn.ColumnWidth = 22;
            worksheet.Range["C1"].EntireColumn.ColumnWidth = 16;

            worksheet.Range["A1", "C1"].Font.Bold = true;

            worksheet.Range["A1"].Value2 = "Company name";
            worksheet.Range["B1"].Value2 = "Number of transactions";
            worksheet.Range["C1"].Value2 = "Status (Y or Sent)";

            return worksheet;
        }
    }
}