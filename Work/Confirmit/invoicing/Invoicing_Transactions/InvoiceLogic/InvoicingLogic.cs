using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using FastExcelLibrary;
using InvoicingTransactions.Code;
using InvoicingTransactions.EMail;
using InvoicingTransactions.Properties;

using Constants = InvoicingTransactions.Helpers.Constants;
using DataTable = System.Data.DataTable;

namespace InvoicingTransactions.InvoiceLogic
{
    public class InvoicingLogic
    {
        public static string SelectedYear { get; set; }
        public static string SelectedMonth { get; set; }

        public static bool ValidateRightFormatRuleFile(DataTable ruleData, string site)
        {
            string[] rightStructurePrepaid =
            {
                Resources.HeaderRulePREPAIDCompanyName,
                Resources.HeaderRulePREPAIDTransPurchased,
                Resources.HeaderRulePREPAIDActivityPurchased,
                Resources.HeaderRulePREPAIDRemainingTrans,
                Resources.HeaderRulePREPAIDActivityId
            };

            string[] actualStructure =
            {                 
                ruleData.Rows[2].ItemArray[0].ToString(),
                ruleData.Rows[2].ItemArray[4].ToString(),
                ruleData.Rows[2].ItemArray[5].ToString(),
                ruleData.Rows[2].ItemArray[6].ToString(),
                ruleData.Rows[2].ItemArray[7].ToString()
            };

            for (int i = 0; i < rightStructurePrepaid.Length; i++)
            {
                if (string.Compare(rightStructurePrepaid[i], actualStructure[i], true) != 0)
                {
                    Logger.Error($"Column header ({actualStructure[i]}) is not expected ({rightStructurePrepaid[i]}).");
                    return false;
                }
            }

            var mainHeader = ruleData.Rows[0].ItemArray[0].ToString();
            if (!mainHeader.Contains(site))
            {
                Logger.Error($"Rule header (cell A1) doesn't contain name of site ({site})");
                return false;
            }

            return InvoicingEngine.DoAllCompaniesHaveUniqueNames(ruleData);
        }

        public static bool ValidateRightFormatCompaniesFile(ExcelApplication companies)
        {
            if (companies.Workbook == null)
            {
                throw new InvocingAppException("Internal error - excel workbook is not opened yet");
            }

            companies.GetExcelWorksheet(Resources.Prepaid_Transactions);

            if (companies.Worksheet.Range["A1"].Text.ToString() != "COMPANY NAME")
            {
                Logger.Error("A1 cell must contain 'COMPANY NAME' value");
                return false;
            }

            if (companies.Worksheet.Range["A2"].Text.ToString() != "Confirmit")
            {
                Logger.Error("A2 cell must contain 'Confirmit' value");
                return false;
            }

            if (companies.Worksheet.Range["B2"].Text.ToString() != "REAL")
            {
                Logger.Error("B2 cell must contain 'REAL' value");
                return false;
            }

            if (companies.Worksheet.Range["C2"].Text.ToString() != "Server")
            {
                Logger.Error("C2 cell must contain 'Server' value");
                return false;
            }

            if (companies.Worksheet.Range["G2"].Text.ToString() != "Email")
            {
                Logger.Error("G2 cell must contain 'Email' value");
                return false;
            }

            if (string.IsNullOrWhiteSpace(companies.Worksheet.Range["A" + Constants.CompaniesConstants.StartingRowCompaniesFile].Text.ToString()))
            {
                Logger.Error($"A{Constants.CompaniesConstants.StartingRowCompaniesFile} cell is empty. Looks like '{companies.FileName}' file doesn't contain companies or has a wrong format. All data must begin from row number {Constants.CompaniesConstants.StartingRowCompaniesFile}");
                return false;
            }

            var leftTopCell = "A" + Constants.CompaniesConstants.StartingRowCompaniesFile;
            var rowsCount = companies.GetEntireColumnDataFromSpecifiedCell(leftTopCell).Length;
            var rightBottomCell = "M" + (rowsCount + Constants.CompaniesConstants.StartingRowCompaniesFile - 1);
            var data = myStringUtils.ConvertArrayInToArrayOfStrings((Array)companies.Worksheet.Range[leftTopCell, rightBottomCell].Value2);

            var uniqueCompanies = new HashSet<string>();
            var fileIsCorrect = true;
            for (int i = 0; i < rowsCount; i++)
            {
                string companyName = data[i, 1];

                if (string.IsNullOrEmpty(companyName) && string.IsNullOrEmpty(data[i, 0]))
                {
                    continue;
                }

                if (!uniqueCompanies.Add(companyName))
                {
                    Logger.Error($"Real company name must be unique. Company '{companyName}' has duplicate values");
                    fileIsCorrect = false;
                }

                if (string.IsNullOrEmpty(companyName) && !string.IsNullOrEmpty(data[i, 0]))
                {
                    Logger.Error($"Real company name for company '{data[i, 0]}' is empty. Both names for all companies must be filled");
                    fileIsCorrect = false;
                }

                if (string.IsNullOrEmpty(data[i, 0]))
                {
                    Logger.Error($"Confirmit company name for company '{companyName}' is empty. Both names for all companies must be filled");
                    fileIsCorrect = false;
                }

                if (string.IsNullOrEmpty(data[i, 2]))
                {
                    Logger.Error($"'Server' value for '{companyName}' company is empty. Server values for all companies must be filled");
                    fileIsCorrect = false;
                }

                var emails = data[i, 6];
                if (string.IsNullOrEmpty(emails))
                {
                    Logger.Warn($"'Email' value for '{companyName}' company is empty");
                }
                else if (!EmailValidator.ValidateEmails(emails, out var wrongEmail))
                {
                    Logger.Error($"Email '{wrongEmail}' for '{companyName}' company is wrong. Email values for all companies must be correct. Emails can be separated by line breaks, spaces, commas or semicolons.");
                    fileIsCorrect = false;
                }
            }

            return fileIsCorrect;
        }

        public static List<MergeCompanyInfo> LoadMergeInfoFromMergeInfoDataTable(DataTable mergeInfoData)
        {
            var mergeInfo = new List<MergeCompanyInfo>();

            if (mergeInfoData.Rows[0].ItemArray[0].ToString().Trim().ToLowerInvariant() != "merged company name" ||
                mergeInfoData.Rows[0].ItemArray[1].ToString().Trim().ToLowerInvariant() != "real company name 1" ||
                mergeInfoData.Rows[0].ItemArray[2].ToString().Trim().ToLowerInvariant() != "alias 1")
            {
                throw new Exception($"Merge info file has unexpected structure. There should be 'Merged Company Name', 'Real Company Name 1' and 'Alias 1' titles for the first three columns.");
            }

            var currentRow = 1;
            while (currentRow < mergeInfoData.Rows.Count &&
                !string.IsNullOrWhiteSpace(mergeInfoData.Rows[currentRow].ItemArray[0].ToString()))
            {
                var mergeCompanyInfo = new MergeCompanyInfo(mergeInfoData.Rows[currentRow].ItemArray[0].ToString().Trim());
                
                var currentColumn = 1;
                while (currentColumn < mergeInfoData.Rows[currentRow].ItemArray.Length &&
                       !string.IsNullOrWhiteSpace(mergeInfoData.Rows[currentRow].ItemArray[currentColumn].ToString()))
                {
                    if(currentColumn + 1 >= mergeInfoData.Rows[currentRow].ItemArray.Length ||
                       string.IsNullOrWhiteSpace(mergeInfoData.Rows[currentRow].ItemArray[currentColumn + 1].ToString()))
                    {
                        throw new Exception($"Company for merge '{mergeInfoData.Rows[currentRow].ItemArray[currentColumn].ToString().Trim()}' has empty alias");
                    }

                    mergeCompanyInfo.MergingCompanyInfos.Add(new MergingCompanyInfo(
                        mergeInfoData.Rows[currentRow].ItemArray[currentColumn].ToString().Trim(),
                        mergeInfoData.Rows[currentRow].ItemArray[currentColumn + 1].ToString().Trim()));
                    
                    currentColumn += 2;
                }

                mergeInfo.Add(mergeCompanyInfo);
                currentRow++;
            }

            return mergeInfo;
        }

        public static Dictionary<string, Company> LoadCompaniesFromRuleFile(DataTable ruleData)
        {
            var companies = new Dictionary<string, Company>();
            
            // Get from the rule file the number of companies and the number of activities
            int numCompanies = (ruleData.Rows.Count - 3) / 3;

            // The number of activities are the same for all the companies from the same file.
            int numActivitiesIDs = InvoicingEngine.CalculateNumActivitiesCompanyHas(ruleData);

            int startDataRow = Constants.RuleConstants.StartingRowRuleFile;
            string companyType = ruleData.Columns[0].ToString().Trim();

            // Reason increase 3:Each CompanyRow has three rows in the Excel file
            for (int companyRow = startDataRow; companyRow - startDataRow < numCompanies * 3; companyRow += 3)
            {
                var companyName = ruleData.Rows[companyRow].ItemArray[0].ToString().Trim();
                if (string.IsNullOrEmpty(companyName))
                {
                    break;
                }

                var startingColumnActivityIdRule = Constants.RuleConstants.StartingColumnActivityIdRulePrepaidFile - 1;

                var objCompany = new Company
                {
                    CompanyType = companyType,
                    NameFIRM = companyName,
                    NameREAL = ruleData.Rows[companyRow].ItemArray[2].ToString().Trim(),
                    Password = ruleData.Rows[companyRow].ItemArray[3].ToString().Trim(),
                };

                // Load the Purchase Transactions (Column E)
                objCompany.NumTrans = int.TryParse(ruleData.Rows[companyRow].ItemArray[4].ToString(), out var numTrans) 
                                                ? numTrans 
                                                : 0;

                // Load Date Purchased (Column F)
                objCompany.DatePurchased = DateTime.TryParse(ruleData.Rows[companyRow].ItemArray[5].ToString(), out var datePurchased) 
                                                        ? datePurchased 
                                                        : Convert.ToDateTime("01/01/1999");

                // Load the Remaining Transactions (if JANUARY from Prev_Invoices  - else from Rule file)
                objCompany.RemainingTrans = Settings.Default.UploadRemainingTransactions
                    ? InvoicingEngine.LoadRemainingTransactions(objCompany.NameFIRM, objCompany.NameREAL, ruleData, companyRow)
                    : 0;

                // Get Activity list                
                objCompany.ActivityList = InvoicingEngine.GetActivityListFromRuleFile(ruleData, companyRow, startingColumnActivityIdRule, numActivitiesIDs);

                try
                {
                    companies.Add(objCompany.NameFIRM, objCompany);
                }
                catch
                {
                    Logger.Error($"Confirmit company name '{companyName}' is not unique. The problem row in file is '{companyRow}'.");
                    throw;
                }
            }

            return companies;
        }

        public static void PreparePivotTableAndGenerateInvoices(
            string transactionsFilePath, string pivotTableFilePath, string mergeInfoFilePath, 
            string sourceFilePath, string sourceReportalFilePath, string rulesFilePath, string site, ProgressBar ctrlProgress)
        {
            Logger.Info($"============= PREPARATION STEPS =================");
            var startTime = DateTime.Now;

            if (!File.Exists(transactionsFilePath))
            {
                Logger.Info($"Creating new transactions file");
                ExcelApplication.CreateEmpty(transactionsFilePath);
            }

            Dictionary<string, Dictionary<string, List<PivotTableEntry>>> pivotTableData;
            Dictionary<string, Company> companiesFromRuleFile;
            var fastExcelProvider = new FastExcelProvider();

            Logger.Info($"Loading all data from merge info file");
            var mergeInfoData = fastExcelProvider.GetExcelData(mergeInfoFilePath, "MergeInfo");

            var mergeInfo = LoadMergeInfoFromMergeInfoDataTable(mergeInfoData);

            using (var sourceFile = new ExcelApplication())
            using (var sourceReportalFile = new ExcelApplication())
            using (var pivotTable = new ExcelApplication())
            {
                Logger.Info($"Opening source files");
                sourceFile.OpenFile(sourceFilePath, false);

                sourceReportalFile.OpenFile(sourceReportalFilePath, true);

                Logger.Info($"Validating source files");
                if (!GenerateInvoiceEngine.ValidateRightFormatSourceFile(sourceFile))
                    throw new Exception($"Source file has invalid format. Please check the file '{sourceFilePath}' structure.");

                if (!GenerateInvoiceEngine.ValidateRightFormatSourceReportalFile(sourceReportalFile))
                    throw new Exception($"Source reportal file has invalid format. Please check the file '{sourceReportalFilePath}' structure.");

                Logger.Info($"Loading all data from rule file");
                var ruleData = fastExcelProvider.GetExcelData(rulesFilePath, $"PREPAID {site}");

                Logger.Info($"Validating rule file");
                if (!ValidateRightFormatRuleFile(ruleData, site))
                    throw new Exception($"Rule file has invalid format. Please check the file '{rulesFilePath}' structure.");

                Logger.Info($"Temporary copy data from the first sheet of reportal source file to the second sheet of source file");
                sourceReportalFile.CopyDataToNewSheet(sourceFile, "Reportal");

                /////////////////////////////////////////////////////////////////////////////////////////////////////////////////

                companiesFromRuleFile = LoadCompaniesFromRuleFile(ruleData);

                Logger.Info($"{companiesFromRuleFile.Count} companies from {site} rules loaded");

                Logger.Info("Creating pivot table");

                GenerateInvoiceEngine.TransformIntoPivotTable(sourceFile, pivotTable);

                pivotTable.SaveAs(pivotTableFilePath);

                pivotTableData = GenerateInvoiceEngine.ReadPivotTable(pivotTable);

                Logger.Info("============= PREPARATION FINISHED ==================", startTime);
            } // usings

            using (var transactions = new ExcelApplication())
            {
                Logger.Info("============= GENERATING INVOICES ==================");
                startTime = DateTime.Now;

                transactions.OpenFile(transactionsFilePath, false);
                if (!transactions.IsWorksheetExists(site))
                {
                    transactions.CreateNewWorksheet(site);
                }

                GenerateInvoiceEngine.GenerateInvoices(
                    mergeInfo,
                    pivotTableData,
                    companiesFromRuleFile,
                    transactions,
                    site,
                    ctrlProgress,
                    SelectedMonth,
                    SelectedYear);

                transactions.Save();

                var companiesWithoutRulesDefined = pivotTableData.Keys.Except(companiesFromRuleFile.Keys).ToList();

                if (companiesWithoutRulesDefined.Any())
                {
                    Logger.Error("============= COMPANIES WITHOUT RULES SET ==================");
                    companiesWithoutRulesDefined.ToList().ForEach(x => Logger.Error($"'{x}'"));
                }

                Logger.Info("============= GENERATING INVOICES FINISHED ==================", startTime);
            } // using
        }

        public static void MergeInvoices(
            string mergeInfoFilePath,
            string transactionsFilePath,
            string site, 
            ProgressBar ctlProgress)
        {
            var set = Settings.Default;

            var startTime = DateTime.Now;

            Logger.Info("============= MERGE INVOICES ==================");
            Logger.Info($"Loading all data from merge info file");
            var fastExcelProvider = new FastExcelProvider();
            var mergeInfoData = fastExcelProvider.GetExcelData(mergeInfoFilePath, "MergeInfo");

            var mergeInfo = InvoicingLogic.LoadMergeInfoFromMergeInfoDataTable(mergeInfoData);

            Logger.Info($"Information about {mergeInfo.Count} companies for merge loaded");
            
            using (var transactions = new ExcelApplication())
            {
                transactions.OpenFile(transactionsFilePath, false);
                if (!transactions.IsWorksheetExists(site))
                {
                    transactions.CreateNewWorksheet(site);
                }

                var transactionsWorksheet =
                    InvoicingEngine.MakeTitleForTransactionFile(transactions.GetExcelWorksheet(site));
                var transactionsData = new object[mergeInfo.Count, 3];

                var counter = 0;

                string actualMonth = SelectedMonth.ToUpper();

                using (var companyInvoice = new ExcelApplication())
                {
                    ctlProgress.Maximum = mergeInfo.Count;

                    foreach (var companyMergeInfo in mergeInfo)
                    {
                        var companyNameFromMergeInfo = companyMergeInfo.MergeCompanyName;
                        Logger.Verb($"Processing '{companyNameFromMergeInfo}' company...");

                        try
                        {
                            var invoiceFileName = $"Transactions_{companyNameFromMergeInfo}_{SelectedYear}";
                            var invoiceFolder = Path.Combine(set.InvoicesFolder, SelectedYear);
                            var invoicePath = Path.Combine(invoiceFolder, companyNameFromMergeInfo,
                                $"{invoiceFileName}.xls");

                            // Don't spend the time on closing the excel, just close the file and open in the same excel process
                            companyInvoice.CloseFile();

                            if (!File.Exists(invoicePath))
                            {
                                if (!Directory.Exists(Path.GetDirectoryName(invoicePath)))
                                {
                                    Directory.CreateDirectory(Path.GetDirectoryName(invoicePath) ?? string.Empty);
                                }

                                //Read template
                                Logger.Verb(
                                    $"Invoice file '{invoicePath}' is not found, using template '{set.InvoiceTemplateFilePath}'");
                                companyInvoice.OpenFile(set.InvoiceTemplateFilePath, false);
                            }
                            else
                            {
                                companyInvoice.OpenFile(invoicePath, false);
                            }

                            var monthWorksheet = companyInvoice.GetExcelWorksheet(actualMonth);
                            var monthInFile = monthWorksheet
                                .Range[$"A{Constants.InvoiceConstants.StartingRowDescriptions + 1}"].Text.ToString();
                            double totalCharge = 0;

                            if (actualMonth == monthInFile)
                            {
                                Logger.Warn(
                                    $"Transactions of company '{companyNameFromMergeInfo}' for month '{actualMonth}' already exist. Generation was skipped.");
                            }
                            else
                            {
                                var mainWorksheet =
                                    companyInvoice.GetExcelWorksheet(Resources.Invoice_WorkSheetName_Main);

                                // Row in the main worksheet that corresponding to the month being processed
                                var monthBeingProcessed =
                                    DateTime.ParseExact(actualMonth, "MMMM", new CultureInfo("en-US")).Month;
                                var monthTotalSumRowInMainWorksheet =
                                    Constants.PrepaidConstants.StartingRowPurchasedMainWorksheet +
                                    monthBeingProcessed * 2;

                                // Read all invoices to merge
                                // Key is real company name, value is alias and data from file
                                var mergedCompaniesData = MergingEngine.ReadTransactionFilesToMerge(
                                    companyMergeInfo.MergingCompanyInfos, invoiceFolder, actualMonth);

                                var activities = MergingEngine.GetDifferentActivities(mergedCompaniesData);
                                var activitiesCount = activities.Count;
                                GenerateInvoiceEngine.PrepareActivityColumns(monthWorksheet, activitiesCount);

                                // Creates new Total column and puts corresponding formula
                                GenerateInvoiceEngine.CreateNewTotalColumnAfterTheLastActivity(monthWorksheet,
                                    activitiesCount);

                                // Create Sum Row with formula(companyInvoice.GetExcelWorksheet(Resources.Invoice_WorkSheetName_Main),companyRules)
                                var totalColumnCell = GenerateInvoiceEngine.CreateSumRowInvoicePrepaid(monthWorksheet,
                                    activitiesCount,
                                    companyNameFromMergeInfo);

                                // Upper we have changed total column in the details ws, so, we have to update corresponding cell in the totals aka main ws
                                mainWorksheet.Range["C" + monthTotalSumRowInMainWorksheet].Value2 =
                                    $"={actualMonth}!{totalColumnCell}";

                                if (set.UploadRemainingTransactions)
                                {
                                    var remainingAccount = InvoicingEngine.LoadRemainingTransactionsFromPreviousInvoice(
                                        companyNameFromMergeInfo, companyNameFromMergeInfo);
                                    mainWorksheet.Range[$"E{Constants.PrepaidConstants.StartingRowRemainingTrans}"]
                                        .Value2 = remainingAccount;
                                }

                                object[,] mergedInvoicingData = MergingEngine.MakeMergedDataWithAllProjects(
                                    mergedCompaniesData,
                                    activitiesCount, out Dictionary<string, int> startedRowIndexes);
                                MergingEngine.FillTransactionData(mergedInvoicingData, mergedCompaniesData, activities,
                                    startedRowIndexes,
                                    monthWorksheet, companyNameFromMergeInfo);

                                MergingEngine.PasteData(monthWorksheet, mergedInvoicingData);

                                // Get the totalSum and save into CompanyProperty
                                var totalRowValue = mainWorksheet.Range["C" + monthTotalSumRowInMainWorksheet].Text
                                    .ToString();
                                totalCharge = myStringUtils.TransformUnitCharge(totalRowValue);

                                InvoicingEngine.PrepareHeaderSheet(companyNameFromMergeInfo, mainWorksheet);

                                monthWorksheet.Range[$"A{Constants.InvoiceConstants.StartingRowDescriptions + 1}"]
                                        .Value2 =
                                    actualMonth;
                                monthWorksheet.Range[$"A{Constants.InvoiceConstants.StartingRowDescriptions + 1}"]
                                    .EntireColumn.AutoFit();

                                MergingEngine.BringBeauty(monthWorksheet, startedRowIndexes);

                                if (companyNameFromMergeInfo.Equals("Best Buy Merged",
                                        StringComparison.CurrentCultureIgnoreCase))
                                {
                                    string taColumnLetter =
                                        MergingEngine.GetTextAnalyticsColumnLetter(monthWorksheet, totalColumnCell);
                                    if (taColumnLetter == null)
                                    {
                                        Logger.Warn(
                                            "'Genius Text Analytics Transactions' activity was not found. 0 will be put instead of the cell address on 'TA Totals' sheet for current month.");
                                    }

                                    MergingEngine.TuneTaTotalsForBestBuy(companyInvoice,
                                        monthTotalSumRowInMainWorksheet, taColumnLetter, companyNameFromMergeInfo);
                                }

                                companyInvoice.SaveAs(invoicePath);

                                Logger.Success("TRANSACTIONS CREATED: \t " + companyNameFromMergeInfo +
                                               " \t TOTAL CHARGE: " + totalCharge);
                            }

                            transactionsData[counter, 0] = companyNameFromMergeInfo;
                            transactionsData[counter, 1] = totalCharge;
                            transactionsData[counter, 2] = "y";
                            counter++;
                        } // try, process invoice per company
                        catch (Exception e)
                        {
                            Logger.Exception(e, $"Processing '{companyNameFromMergeInfo}' company failed");
                        }

                        InvoicingEngine.IncrementProgressBar(ctlProgress);
                    }
                }

                counter++;
                transactionsWorksheet.Range["A2", "C" + counter].Value2 = transactionsData;

                ctlProgress.Value = ctlProgress.Maximum;

                transactions.Save();

                Logger.Info("============= MERGING INVOICES FINISHED ==================", startTime);
            } // using
        }

        public static void MassUpload(DataTable massUploadData, ProgressBar ctlProgress)
        {
            var massUploadInfo = MassUploadDataParser.LoadMassUploadInfoFromMassUploadInfoDataTable(massUploadData);

            var companiesChangeData = MassUploadDataParser.GetDataForChangeCompaniesFile(massUploadInfo);
            var invoiceChangeData = MassUploadDataParser.GetDataForChangeInvoiceFiles(massUploadInfo);
            var rulesChangeData = MassUploadDataParser.GetDataForChangeRuleFiles(massUploadInfo);

            var companiesChangeCount = companiesChangeData.Count > 0 ? 1 : 0;
            var allActionsCount = companiesChangeCount +
                                  invoiceChangeData.Count +
                                  rulesChangeData.Count;

            ctlProgress.Maximum = allActionsCount;
            Logger.Info($"Information about {massUploadInfo.Count} companies for mass upload loaded.");


            object[,] companiesData = MassUploadEngine.ChangeCompaniesFile(companiesChangeData, ctlProgress);
            
            if (invoiceChangeData.Count > 0)
            {
                MassUploadEngine.ChangeInvoiceFiles(invoiceChangeData, companiesData, ctlProgress);
            }

            if (rulesChangeData.Count > 0)
            {
                MassUploadEngine.ChangeRuleFiles(rulesChangeData, ctlProgress);
            }
            
            ctlProgress.Value = ctlProgress.Maximum;
        }
    }
}
