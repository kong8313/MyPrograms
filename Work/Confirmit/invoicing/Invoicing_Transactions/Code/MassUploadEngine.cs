using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using InvoicingTransactions.InvoiceLogic;
using InvoicingTransactions.Properties;
using Microsoft.Office.Interop.Excel;

namespace InvoicingTransactions.Code
{
    public class MassUploadEngine
    {
        private class Activity
        {
            public string ShortName { get; set; }
            public string Index { get; set; }
            public object DefaultValue { get; set; }
        }

        private static readonly List<Activity> Activities = new List<Activity>
        {
            new Activity { ShortName = "cati", Index = "75", DefaultValue = 0 },
            new Activity { ShortName = "capi-0", Index = "46", DefaultValue = 0 },
            new Activity { ShortName = "capi-1", Index = "46", DefaultValue = 1 },
            new Activity { ShortName = "askme", Index = "112", DefaultValue = 1 },
            new Activity { ShortName = "digital feedback", Index = "130", DefaultValue = 1 },
            new Activity { ShortName = "discussions", Index = "144", DefaultValue = 1 },
            new Activity { ShortName = "genius", Index = "9990", DefaultValue = 0.25 },
            new Activity { ShortName = "user list", Index = "9991", DefaultValue = 0 },
            new Activity { ShortName = "user list", Index = "9992", DefaultValue = 0 },
            new Activity { ShortName = "panel", Index = "57", DefaultValue = 0.25 },
            new Activity { ShortName = "transaction type", Index = "50", DefaultValue = 0.2 },
            new Activity { ShortName = "transaction type", Index = "51", DefaultValue = 0.4 },
            new Activity { ShortName = "transaction type", Index = "52", DefaultValue = 0.6 },
            new Activity { ShortName = "sample", Index = "81", DefaultValue = 0.25 }
        };
        
        public static object[,] ChangeCompaniesFile(List<MassUploadInfo> companiesChangeData, ProgressBar ctlProgress)
        {
            Logger.Info("Processing companies file...");
            object[,] companiesData;

            using (var companiesApplication = new ExcelApplication())
            {
                companiesApplication.OpenFile(Settings.Default.CompaniesFilePath, false);
                if (!InvoicingLogic.ValidateRightFormatCompaniesFile(companiesApplication))
                {
                    throw new ConfigurationErrorsException($"Please check structure and data of the file '{Settings.Default.CompaniesFilePath}'.");
                }

                var companyWorksheet = companiesApplication.GetExcelWorksheet(Resources.Prepaid_Transactions);
                companiesData = (object[,])companyWorksheet.UsedRange.Value2;

                if (companiesChangeData.Count > 0)
                {
                    Logger.Info($"Change '{Settings.Default.CompaniesFilePath}' file.");

                    // Add new companies
                    var companyAllNewData = new List<object[]>();
                    var createNewData = companiesChangeData.Where(x => x.Action == TypeAction.CreateNew);
                    foreach (var newCompanyData in createNewData)
                    {
                        if (IsCompanyFileContainNewCompany(companiesData, newCompanyData))
                        {
                            Logger.Warn($"Companies file already contain company '{newCompanyData.RealCompanyName}'. Add companies operation for it was skipped.");
                            continue;
                        }

                        var companyNewData = new object[8];
                        companyNewData[0] = newCompanyData.CompanyName;
                        companyNewData[1] = newCompanyData.RealCompanyName;
                        companyNewData[2] = newCompanyData.SiteName;
                        companyNewData[3] = "Prepaid";
                        companyNewData[4] = "";
                        companyNewData[5] = "";
                        companyNewData[6] = newCompanyData.AdditionalInfo;
                        companyNewData[7] = newCompanyData.EndDate;
                        companyAllNewData.Add(companyNewData);
                        Logger.Info($"Add new company '{newCompanyData.RealCompanyName}'.");
                    }

                    if (companyAllNewData.Count > 0)
                    {
                        var companyStartIndex = companiesApplication.CalculateStartRow(companyWorksheet) + 1;
                        companyWorksheet.Range["A" + companyStartIndex, "H" + (companyStartIndex + companyAllNewData.Count - 1)].Value2 =
                            myStringUtils.ConvertListWithArraysInTo2DArray(companyAllNewData);
                    }

                    // Change end date
                    companiesData = (object[,])companyWorksheet.UsedRange.Value2;
                    var rowCount = companiesData.GetLength(0);
                    var changeEndDateData = companiesChangeData.Where(x => x.Action != TypeAction.CreateNew);

                    foreach (var data in changeEndDateData)
                    {
                        if (string.IsNullOrWhiteSpace(data.EndDate))
                        {
                            Logger.Warn($"Company {data.RealCompanyName} do not have end date. Change companies operation for it was skipped.");
                            continue;
                        }

                        int rowToChange = GetRowWithCompanyFromCompaniesData(companiesData, data.CompanyName, data.SiteName);

                        if (rowToChange == rowCount + 1)
                        {
                            Logger.Warn($"Company {data.RealCompanyName} was not found in the Companies.xls file. Change companies operation for it was skipped.");
                            continue;
                        }

                        companiesData[rowToChange, 8] = data.EndDate;
                        Logger.Info($"Set end date '{data.EndDate}' for company '{data.RealCompanyName}' (line '{rowToChange}').");
                    }

                    companyWorksheet.UsedRange.Value2 = companiesData;
                    companiesApplication.Save();
                }
                else
                {
                    Logger.Info($"Nothing to change in '{Settings.Default.CompaniesFilePath}' file. Just read data.");
                }
            }

            InvoicingEngine.IncrementProgressBar(ctlProgress);
            return companiesData;
        }

        private static bool IsCompanyFileContainNewCompany(object[,] companiesData, MassUploadInfo newCompanyData)
        {
            var rowCount = companiesData.GetLength(0);
            for (int i = 1; i <= rowCount; i++)
            {
                if (companiesData[i, 2]?.ToString() == newCompanyData.RealCompanyName ||
                    (companiesData[i, 1]?.ToString() == newCompanyData.CompanyName &&
                     companiesData[i, 3]?.ToString() == newCompanyData.SiteName))
                {
                    return true;
                }
            }

            return false;
        }

        private static int GetRowWithCompanyFromCompaniesData(object[,] companiesData, string companyName, string siteName)
        {
            int rowToChange = 1;
            var rowCount = companiesData.GetLength(0);
            while (rowToChange <= rowCount &&
                   (!string.Equals(companiesData[rowToChange, 1]?.ToString().Trim(), companyName, StringComparison.InvariantCultureIgnoreCase) ||
                    !string.Equals(companiesData[rowToChange, 3]?.ToString().Trim(), siteName, StringComparison.InvariantCultureIgnoreCase)))
            {
                rowToChange++;
            }

            return rowToChange;
        }

        private static int GetRowWithCompanyFromRuleData(object[,] ruleData, string companyName)
        {
            int rowToChange = 1;
            var rowCount = ruleData.GetLength(0);
            while (rowToChange <= rowCount &&
                   !string.Equals(ruleData[rowToChange, 1]?.ToString().Trim(), companyName, StringComparison.InvariantCultureIgnoreCase))
            {
                rowToChange++;
            }

            return rowToChange;
        }

        public static void ChangeInvoiceFiles(List<MassUploadInfo> invoiceChangeData, object[,] companiesData, ProgressBar ctlProgress)
        {
            Logger.Info("Processing invoice files...");

            using (var invoicingApplication = new ExcelApplication())
            {
                foreach (var data in invoiceChangeData)
                {
                    if (string.IsNullOrWhiteSpace(data.StartDate))
                    {
                        Logger.Warn(
                            $"Company {data.RealCompanyName} do not have start date. Change invoice operation for it was skipped.");
                        InvoicingEngine.IncrementProgressBar(ctlProgress);
                        continue;
                    }

                    int rowToChange = GetRowWithCompanyFromCompaniesData(companiesData, data.CompanyName, data.SiteName);
                    var rowCount = companiesData.GetLength(0);
                    if (rowToChange == rowCount + 1)
                    {
                        Logger.Warn($"Company {data.RealCompanyName} was not found in the Companies.xls file. Change invoice operation for it was skipped.");
                        continue;
                    }
                    
                    var realCompanyName = companiesData[rowToChange, 2]?.ToString() ?? data.CompanyName;
                    var sd = Convert.ToDateTime(data.StartDate);
                    var month = sd.Month;
                    var year = sd.Year;
                    if (sd.Day > 20)
                    {
                        month++;
                    }

                    if (month == 13)
                    {
                        year++;
                        month = 1;
                    }

                    var invoiceFilePath = Path.Combine(
                        Settings.Default.InvoicesFolder, year.ToString(), realCompanyName,
                        $"Transactions_{data.CompanyName}_{year}.xls");
                    if (!File.Exists(invoiceFilePath))
                    {
                        Logger.Warn(
                            $"The invoice file for company {data.RealCompanyName} was not found. RenewalUnitPurchasesWithRollover operation for it was skipped.\r\nWrong path is '{invoiceFilePath}'.");
                        InvoicingEngine.IncrementProgressBar(ctlProgress);
                        continue;
                    }

                    invoicingApplication.OpenFile(invoiceFilePath, false);
                    Logger.Info($"Change '{invoiceFilePath}' file.");

                    var worksheet = invoicingApplication.GetExcelWorksheet(Resources.Invoice_WorkSheetName_Main);

                    var rowNum = 5 + month * 2;
                    if (data.Action == TypeAction.Renewal)
                    {
                        worksheet.Range["F" + rowNum].Value2 = data.UnitsPurchased;
                        Logger.Info($"Set purchase '{data.UnitsPurchased}' to cell 'F{rowNum}'.");
                    }
                    else
                    {
                        int currentValue = 0;
                        if (worksheet.Range["F" + rowNum].Value2 != null)
                        {
                            int.TryParse(worksheet.Range["F" + rowNum].Value2.ToString(), out currentValue);
                        }

                        worksheet.Range["F" + rowNum].Value2 = currentValue + data.UnitsPurchased;
                        Logger.Info($"Add purchase '{data.UnitsPurchased}' to cell 'F{rowNum}'.");
                    }

                    if (data.Action == TypeAction.Renewal && !data.UnitsRollover)
                    {
                        rowNum -= 2;
                        if (rowNum == 5) rowNum++;

                        if (float.TryParse(worksheet.Range["E" + rowNum].Value2?.ToString(), out var remainingAccount) && remainingAccount > 0)
                        {
                            worksheet.Range["E" + rowNum].Value2 = 0;
                            Logger.Info($"Set remaining account '0' to cell 'E{rowNum}'.");
                        }
                    }

                    invoicingApplication.Save();
                    invoicingApplication.CloseFile();

                    InvoicingEngine.IncrementProgressBar(ctlProgress);
                }
            }
        }

        public static void ChangeRuleFiles(Dictionary<string, List<MassUploadInfo>> rulesChangeData, ProgressBar ctlProgress)
        {
            Logger.Info("Processing rule files...");

            using (var rulesApplication = new ExcelApplication())
            {
                foreach (var siteName in rulesChangeData.Keys)
                {
                    var ruleFiles = Settings.Default.GetRuleFiles(siteName);

                    if (ruleFiles.Count != 1)
                    {
                        Logger.Warn($"Folder with rule files must contain only one file for '{siteName}' site. Processing rule file for this site are skipped.");
                        InvoicingEngine.IncrementProgressBar(ctlProgress);
                        continue;
                    }

                    Logger.Info($"Change '{ruleFiles[0]}' file");
                
                    rulesApplication.OpenFile(ruleFiles[0], false);
                    var ruleWorksheet = rulesApplication.GetExcelWorksheet($"PREPAID {siteName}");

                    // Add new companies
                    var createNewData = rulesChangeData[siteName].Where(x => x.Action == TypeAction.CreateNew).ToList();
                    CreateNewCompanyInRuleFile(createNewData, rulesApplication, ruleWorksheet);

                    // Change products
                    ChangeActivitiesInRuleFile(rulesChangeData[siteName], ruleWorksheet, ruleFiles[0]);

                    rulesApplication.Save();
                    rulesApplication.CloseFile();
                    InvoicingEngine.IncrementProgressBar(ctlProgress);
                }
            }
        }

        private static bool IsRuleFileContainNewCompany(object[,] ruleData, MassUploadInfo newCompanyData)
        {
            var rowCount = ruleData.GetLength(0);
            for (int i = 1; i <= rowCount; i++)
            {
                if (ruleData[i, 1]?.ToString() == newCompanyData.CompanyName ||
                    ruleData[i, 3]?.ToString() == newCompanyData.RealCompanyName)
                {
                    return true;
                }
            }

            return false;
        }

        private static void CreateNewCompanyInRuleFile(List<MassUploadInfo> createNewData, ExcelApplication rulesApplication, _Worksheet ruleWorksheet)
        {
            if (createNewData.Count > 0)
            {
                var ruleStartIndex = rulesApplication.CalculateStartRow(ruleWorksheet) + 1;
                var ruleAllNewData = new List<object[]>();

                object[,] ruleData = (object[,])ruleWorksheet.UsedRange.Value2;

                foreach (var newCompanyData in createNewData)
                {
                    if (string.IsNullOrWhiteSpace(newCompanyData.StartDate))
                    {
                        Logger.Warn(
                            $"New company {newCompanyData.RealCompanyName} do not have start date but execution was continued.");
                    }

                    if (IsRuleFileContainNewCompany(ruleData, newCompanyData))
                    {
                        Logger.Warn($"Rule file '{rulesApplication.FileName}' already contain company '{newCompanyData.RealCompanyName}'. Add companies operation for it was skipped.");
                        continue;
                    }

                    var ruleNewData0 = new object[34];
                    var ruleNewData1 = new object[34];
                    var ruleNewData2 = new object[34];
                    ruleNewData0[0] = newCompanyData.CompanyName;
                    ruleNewData0[2] = newCompanyData.RealCompanyName;
                    ruleNewData0[4] = newCompanyData.UnitsPurchased;
                    ruleNewData0[5] = newCompanyData.StartDate;
                    ruleNewData0[7] = "Applicable pricing";
                    ruleNewData1[7] = "Display";
                    ruleNewData2[7] = "Unit Charge";

                    // 1  - Completed Surveys - normal
                    // 12 - Invitation / Reminder emails sent
                    // 35 - Reportal Export
                    // 37 - Reportal Public Access
                    ruleNewData0[8] = ruleNewData0[9] = ruleNewData0[10] = ruleNewData0[11] =
                    ruleNewData1[8] = ruleNewData1[9] = ruleNewData1[10] = ruleNewData1[11] = "yes";
                    ruleNewData2[8] = 1.0;
                    ruleNewData2[9] = 0.0;
                    ruleNewData2[10] = ruleNewData2[11] = 3;

                    // 46 - Interview Completed  - CAPI
                    ruleNewData0[12] = ruleNewData1[12] = "no";

                    // 50 - Completed Surveys - Mini
                    // 51 - Completed Surveys - Small
                    // 52 - Completed Surveys - Medium
                    ruleNewData0[13] = ruleNewData0[14] = ruleNewData0[15] =
                    ruleNewData1[13] = ruleNewData1[14] = ruleNewData1[15] = "no";

                    // 55 - Respondent PDF Export
                    ruleNewData0[16] = ruleNewData1[16] = "yes";
                    ruleNewData2[16] = 3;

                    // 57 - Complete – Registration Survey
                    ruleNewData0[17] = ruleNewData1[17] = "no";

                    // 75 - Interview Complete - Cati
                    ruleNewData0[18] = ruleNewData1[18] = "no";

                    // 79 - Interview Poll
                    ruleNewData0[19] = ruleNewData1[19] = "yes";
                    ruleNewData2[19] = 0.1;

                    // 81 - Complete - Sample Only Survey
                    ruleNewData0[20] = ruleNewData1[20] = "no";

                    // 98 - External Data Uploaded
                    ruleNewData0[21] = ruleNewData1[21] = "yes";
                    ruleNewData2[21] = 0;

                    // 112 - Completed interview - AskMe
                    ruleNewData0[22] = ruleNewData1[22] = "no";
                    
                    // 130 - Completed interview - Digital Feedback
                    ruleNewData0[23] = ruleNewData1[23] = "no";

                    // 141 - Discussions Project – meeting minutes
                    ruleNewData0[24] = ruleNewData1[24] = "no";

                    // 9990 - Genius Text Analytics Transactions
                    ruleNewData0[25] = ruleNewData1[25] = "no";

                    // 9991 - Total unique active users in month by enduser list
                    // 9992 - Total unique active end users in month
                    ruleNewData0[26] = ruleNewData1[26] =
                    ruleNewData0[27] = ruleNewData1[27] = "no";

                    // 9994 - WebService Hit Count
                    // 9995 - Encrypted DB Storage Usage (in MB)
                    // 9996 - SmartHub Storage Usage (in MB)
                    // 9997 - Image Upload Storage Usage (in MB)
                    // 9998 - Current Active Projects
                    // 9999 - File Library Storage Usage (in KB)
                    
                    ruleNewData0[28] = ruleNewData0[29] = ruleNewData0[30] =
                    ruleNewData0[31] = ruleNewData0[32] = ruleNewData0[33] =
                    ruleNewData1[28] = ruleNewData1[29] = ruleNewData1[30] = 
                    ruleNewData1[31] = ruleNewData1[32] = ruleNewData1[33] = "yes";
                    ruleNewData2[28] = ruleNewData2[29] = ruleNewData2[30] =
                    ruleNewData2[31] = ruleNewData2[32] = ruleNewData2[33] = 0;

                    var range = ruleWorksheet.Range["A" + (ruleStartIndex + ruleAllNewData.Count),
                       "B" + (ruleStartIndex + ruleAllNewData.Count + 2)];
                    range.Borders[XlBordersIndex.xlEdgeRight].LineStyle = XlLineStyle.xlContinuous;

                    range = ruleWorksheet.Range["A" + (ruleStartIndex + ruleAllNewData.Count),
                        "D" + (ruleStartIndex + ruleAllNewData.Count + 2)];
                    range.Borders[XlBordersIndex.xlEdgeLeft].LineStyle =
                    range.Borders[XlBordersIndex.xlEdgeRight].LineStyle =
                    range.Borders[XlBordersIndex.xlEdgeTop].LineStyle =
                    range.Borders[XlBordersIndex.xlEdgeBottom].LineStyle = XlLineStyle.xlContinuous;

                    range = ruleWorksheet.Range["E" + (ruleStartIndex + ruleAllNewData.Count), "AH" + (ruleStartIndex + ruleAllNewData.Count + 2)];
                    range.Borders[XlBordersIndex.xlEdgeLeft].LineStyle =
                    range.Borders[XlBordersIndex.xlEdgeRight].LineStyle =
                    range.Borders[XlBordersIndex.xlEdgeTop].LineStyle =
                    range.Borders[XlBordersIndex.xlEdgeBottom].LineStyle =
                    range.Borders[XlBordersIndex.xlInsideVertical].LineStyle = XlLineStyle.xlContinuous;
                    range.HorizontalAlignment = XlHAlign.xlHAlignCenter;

                    range = ruleWorksheet.Range["I" + (ruleStartIndex + ruleAllNewData.Count + 2), "AH" + (ruleStartIndex + ruleAllNewData.Count + 2)];
                    range.NumberFormat = "General";

                    ruleAllNewData.Add(ruleNewData0);
                    ruleAllNewData.Add(ruleNewData1);
                    ruleAllNewData.Add(ruleNewData2);
                    Logger.Info($"Add new company '{newCompanyData.RealCompanyName}'.");
                }

                if (ruleAllNewData.Count > 0)
                {
                    ruleWorksheet.Range["A" + ruleStartIndex, "AH" + (ruleStartIndex + ruleAllNewData.Count - 1)]
                            .Value2 =
                        myStringUtils.ConvertListWithArraysInTo2DArray(ruleAllNewData);
                }
            }
        }

        private static void ChangeActivitiesInRuleFile(List<MassUploadInfo> changeProductsData, _Worksheet ruleWorksheet, string ruleFilePath)
        {
            if (changeProductsData.Count > 0)
            {
                object[,] ruleData = (object[,])ruleWorksheet.UsedRange.Value2;
                var rowCount = ruleData.GetLength(0);
                var columnCount = ruleData.GetLength(1);
                var supportedActivities = string.Join(", ", Activities.Select(x => x.ShortName));

                foreach (var data in changeProductsData)
                {
                    var rowToChange = GetRowWithCompanyFromRuleData(ruleData, data.CompanyName);
                    if (rowToChange == rowCount + 1)
                    {
                        Logger.Warn(
                            $"Company {data.RealCompanyName} was not found in the '{Path.GetFileName(ruleFilePath)}' file. Change rule operation for this company was skipped.");
                        continue;
                    }

                    foreach (var removedAction in data.ProductRemoved)
                    {
                        var activitiesToChange = Activities.Where(x=>x.ShortName == removedAction).ToList();
                        if (activitiesToChange.Count == 0)
                        {
                            Logger.Warn(
                                $"Removing of activity '{removedAction}' for company '{data.RealCompanyName}' is not supported. Supported activities list: {supportedActivities}. Change rule operation for this activity was skipped.");
                            continue;
                        }

                        foreach (var activityToChange in activitiesToChange)
                        {
                            var columnToChange = GetColumnWithActivity(ruleData, activityToChange.Index);
                            if (columnToChange == columnCount + 1)
                            {
                                Logger.Warn(
                                    $"Activity with index '{activityToChange.Index}' for company '{data.RealCompanyName}' was not found in the '{Path.GetFileName(ruleFilePath)}' file. Change rule operation for this activity was skipped.");
                                continue;
                            }

                            ruleData[rowToChange, columnToChange] = "no";
                            ruleData[rowToChange + 1, columnToChange] = "no";
                            ruleData[rowToChange + 2, columnToChange] = string.Empty;
                            Logger.Info($"Switch off activity '{activityToChange.ShortName}' for company '{data.RealCompanyName}' with index '{activityToChange.Index}' (row '{rowToChange}', column '{columnToChange}').");
                        }
                    }

                    foreach (var addedAction in data.ProductAdded)
                    {
                        var activitiesToChange = Activities.Where(x => x.ShortName == addedAction).ToList();
                        if (activitiesToChange.Count == 0)
                        {
                            Logger.Warn(
                                $"Adding of activity '{addedAction}' for company '{data.RealCompanyName}'  is not supported. Supported activities list: {supportedActivities}. Change rule operation for this activity was skipped.");
                            continue;
                        }

                        foreach (var activityToChange in activitiesToChange)
                        {
                            var columnToChange = GetColumnWithActivity(ruleData, activityToChange.Index);
                            if (columnToChange == columnCount + 1)
                            {
                                Logger.Warn(
                                    $"Activity with index '{activityToChange.Index}' for company '{data.RealCompanyName}' was not found in the '{Path.GetFileName(ruleFilePath)}' file. Change rule operation for this activity was skipped.");
                                continue;
                            }

                            ruleData[rowToChange, columnToChange] = "yes";
                            ruleData[rowToChange + 1, columnToChange] = "yes";
                            ruleData[rowToChange + 2, columnToChange] = activityToChange.DefaultValue;
                            Logger.Info($"Switch on activity '{activityToChange.ShortName}' for company '{data.RealCompanyName}' with index '{activityToChange.Index}' (row '{rowToChange}', column '{columnToChange}'). Set value '{activityToChange.DefaultValue}'.");
                        }
                    }
                }

                ruleWorksheet.UsedRange.Value2 = ruleData;
            }
        }

        private static int GetColumnWithActivity(object[,] companiesData, string removedAction)
        {
            int columnToChange = 9;
            var columnCount = companiesData.GetLength(1);
            while (columnToChange <= columnCount &&
                   !string.Equals(companiesData[3, columnToChange]?.ToString().Trim(), removedAction, StringComparison.InvariantCultureIgnoreCase))
            {
                columnToChange++;
            }

            return columnToChange;

        }
    }
}