using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using FastExcelLibrary;
using InvoicingTransactions.InvoiceLogic;
using InvoicingTransactions.Properties;
using Microsoft.Office.Interop.Excel;
using Constants = InvoicingTransactions.Helpers.Constants;
using DataTable = System.Data.DataTable;

namespace InvoicingTransactions.Code
{
    public class MergingEngine
    {
        public static string GetTextAnalyticsColumnLetter(_Worksheet monthWorksheet, string totalColumnCell)
        {
            string columnLetter = myStringUtils.GetLetters(totalColumnCell);

            var activities = monthWorksheet.Range[$"D5:{columnLetter}5"];
            var taActivityCell = InvoicingEngine.FindCell(activities, "Genius Text Analytics Transactions");
            return taActivityCell != null ? myStringUtils.GetLetters(taActivityCell) : null;
        }

        public static void TuneTaTotalsForBestBuy(
            ExcelApplication companyInvoice, int monthTotalSumRowInMainWorksheet, string taColumnLetter, string bestBuyMergedName)
        {
            var taTotalsSheetName = "TA Totals";

            var totalsSheet = companyInvoice.GetExcelWorksheet(Resources.Invoice_WorkSheetName_Main);
            _Worksheet taTotalsSheet;
            if (companyInvoice.IsWorksheetExists(taTotalsSheetName))
            {
                taTotalsSheet = companyInvoice.GetExcelWorksheet(taTotalsSheetName);
            }
            else
            {
                taTotalsSheet = (_Worksheet)companyInvoice.Workbook.Sheets.Add(After: totalsSheet);
                taTotalsSheet.Name = "TA Totals";

                taTotalsSheet.Activate();
                taTotalsSheet.Application.ActiveWindow.SplitRow = 5;
                taTotalsSheet.Application.ActiveWindow.FreezePanes = true;
                taTotalsSheet.Application.ActiveWindow.DisplayGridlines = false;

                Range usedRange = taTotalsSheet.Range["A1", "F32"];
                Range entireSheet = taTotalsSheet.Cells;
                entireSheet.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(160, 160, 160));
                usedRange.Interior.Color = ColorTranslator.ToOle(Color.White);

                totalsSheet.Range["A1", "F32"].Copy();
                taTotalsSheet.Range["A1", "F32"].PasteSpecial();
                taTotalsSheet.Range["A1", "F32"].PasteSpecial(XlPasteType.xlPasteColumnWidths);
                taTotalsSheet.Range["A1", "F32"].PasteSpecial(XlPasteType.xlPasteFormats);

                totalsSheet.Range["G1", "K32"].Copy();
                taTotalsSheet.Range["G1", "K32"].PasteSpecial(XlPasteType.xlPasteValues);

                Shape picture = null;
                foreach (Shape shape in totalsSheet.Shapes)
                {
                    if (shape.Name.Equals("Picture 2", StringComparison.InvariantCultureIgnoreCase))
                    {
                        picture = shape;
                        break;
                    }
                }

                if (picture != null)
                {
                    picture.Copy();

                    taTotalsSheet.Paste();
                    Shape pastedPicture = taTotalsSheet.Shapes.Item(taTotalsSheet.Shapes.Count);

                    pastedPicture.Left = picture.Left;
                    pastedPicture.Top = picture.Top;
                }

                taTotalsSheet.Range["A1"].Select();
            }

            if (Settings.Default.UploadRemainingTransactions)
            {
                var remainingAccount = InvoicingEngine.LoadRemainingTransactionsFromPreviousInvoice(
                    bestBuyMergedName, bestBuyMergedName, taTotalsSheetName);
                taTotalsSheet.Range[$"E{Constants.PrepaidConstants.StartingRowRemainingTrans}"].Value2 = remainingAccount;
            }

            // Change current month and company
            InvoicingEngine.PrepareHeaderSheet(bestBuyMergedName, taTotalsSheet);

            // Change letter in address from general total to Text Analytics total
            if (string.IsNullOrEmpty(taColumnLetter))
            {
                taTotalsSheet.Range["C" + monthTotalSumRowInMainWorksheet].Value2 = 0;
                return;
            }

            var totalAddress = totalsSheet.Range["C" + monthTotalSumRowInMainWorksheet].Formula.ToString();
            var exclamationMarkIndex = totalAddress.IndexOf("!", StringComparison.Ordinal);
            var month = totalAddress.Substring(0, exclamationMarkIndex + 1);
            var cell = totalAddress.Substring(exclamationMarkIndex + 1);
            var digit = myStringUtils.GetDigits(cell);
            taTotalsSheet.Range["C" + monthTotalSumRowInMainWorksheet].Formula = $"{month}{taColumnLetter}{digit}";
        }

        /// <summary>
        /// Make aliases bold and add underscores after each section
        /// </summary>
        /// <param name="monthWorksheet"></param>
        /// <param name="startedRowIndexes"></param>
        public static void BringBeauty(_Worksheet monthWorksheet, Dictionary<string, int> startedRowIndexes)
        {
            foreach (var startedRowIndex in startedRowIndexes)
            {
                var i = startedRowIndex.Value + Constants.InvoiceConstants.StartingRowDescriptions + 2;
                monthWorksheet.Range["B" + i].Font.Bold = true;

                if (startedRowIndex.Value == 0)
                {
                    continue;
                }

                monthWorksheet.Range["B" + i, "C" + i].Borders[XlBordersIndex.xlEdgeTop].LineStyle = XlLineStyle.xlContinuous;
                monthWorksheet.Range["B" + i, "C" + i].Borders[XlBordersIndex.xlEdgeTop].Weight = XlBorderWeight.xlThick;
            }

            // Remove useless row with dummy text 'Project nr - title - creator'
            int lastRow = ((Range)monthWorksheet.Cells[monthWorksheet.Rows.Count, "B"]).End[XlDirection.xlUp].Row - 1;
            if (monthWorksheet.Range["B" + lastRow].Value.ToString() == "Project nr - title - creator")
            {
                ((Range)monthWorksheet.Rows[lastRow]).Delete(XlDeleteShiftDirection.xlShiftUp);
            }
        }

        public static void PasteData(_Worksheet monthWorksheet, object[,] mergedInvoicingData)
        {
            var rowRange = monthWorksheet.Range["B" + Constants.PrepaidConstants.StartingRowProjectsDescDetailWorksheet].EntireRow;
            var dataRange = rowRange.Resize[mergedInvoicingData.GetLength(0), mergedInvoicingData.GetLength(1) + 2];
            dataRange.Insert(XlInsertShiftDirection.xlShiftDown, true);

            var startCell = (Range)monthWorksheet.Cells[7, 2]; // 'B7'
            var endCell = (Range)monthWorksheet.Cells[6 + mergedInvoicingData.GetLength(0), 1 + mergedInvoicingData.GetLength(1)];
            var destinationRange = monthWorksheet.Range[startCell, endCell];
            destinationRange.Value = mergedInvoicingData;

            monthWorksheet.Range["B1"].EntireColumn.AutoFit();
        }

        public static void FillTransactionData(
            object[,] mergedInvoicingData,
            Dictionary<string, (string, DataTable)> mergedCompaniesData,
            List<string> activities,
            Dictionary<string, int> startedRowIndexes,
            _Worksheet monthWorkSheet,
            string companyName)
        {
            var dataColumnIndex = 2;

            foreach (var activity in activities)
            {
                foreach (var mergedCompanyName in mergedCompaniesData.Keys)
                {
                    int columnIndex = Constants.InvoiceConstants.StartingColumnActivityId - 1;
                    int rowIndex = Constants.InvoiceConstants.StartingRowDescriptions - 1;
                    var data = mergedCompaniesData[mergedCompanyName].Item2;

                    while (columnIndex < data.Rows[rowIndex].ItemArray.Length &&
                           data.Rows[rowIndex].ItemArray[columnIndex].ToString().ToLowerInvariant().Trim() != activity)
                    {
                        columnIndex++;
                    }

                    if (columnIndex >= data.Rows[rowIndex].ItemArray.Length)
                    {
                        continue;
                    }

                    var pricing = data.Rows[rowIndex - 2].ItemArray[columnIndex].ToString();
                    var unitCharge = data.Rows[rowIndex - 1].ItemArray[columnIndex].ToString();
                    SetActivityHeader(
                        monthWorkSheet,
                        dataColumnIndex + 2,
                        pricing,
                        unitCharge,
                        data.Rows[rowIndex].ItemArray[columnIndex].ToString(),
                        companyName);

                    rowIndex += 3;
                    var dataRowIndex = startedRowIndexes[mergedCompanyName] + 1;
                    while (data.Rows[rowIndex].ItemArray[1].ToString().ToUpperInvariant().Trim() != "TOTAL SUM")
                    {
                        mergedInvoicingData[dataRowIndex++, dataColumnIndex] = data.Rows[rowIndex++].ItemArray[columnIndex].ToString();
                    }
                }

                dataColumnIndex++;
            }

            monthWorkSheet.Range[$"A{Constants.InvoiceConstants.StartingRowDescriptions}"].EntireRow.AutoFit();
        }

        public static void SetActivityHeader(_Worksheet monthWorkSheet, int columnIndex, string pricing, string unitCharge, string activity, string companyName)
        {
            var activityColumnName = myStringUtils.GetExcelColumnName(columnIndex);
            if (monthWorkSheet.Range[activityColumnName + Constants.InvoiceConstants.StartingRowDescriptions].Value2 == null ||
                string.IsNullOrWhiteSpace(monthWorkSheet.Range[activityColumnName + Constants.InvoiceConstants.StartingRowDescriptions].Value2.ToString()))
            {
                monthWorkSheet.Range[activityColumnName + Constants.InvoiceConstants.StartingRowDescriptions].Value2 = activity;
                monthWorkSheet.Range[activityColumnName + (Constants.InvoiceConstants.StartingRowDescriptions - 1)].Value2 = unitCharge;
                monthWorkSheet.Range[activityColumnName + (Constants.InvoiceConstants.StartingRowDescriptions - 2)].Value2 = pricing;
                return;
            }

            if (monthWorkSheet.Range[activityColumnName + (Constants.InvoiceConstants.StartingRowDescriptions - 2)].Value2.ToString() != pricing)
            {
                Logger.Warn($"Merged company '{companyName}' has different applicable pricing in merged invoices for activity '{activity}': '{monthWorkSheet.Range[activityColumnName + (Constants.InvoiceConstants.StartingRowDescriptions - 2)].Value2}' and '{pricing}'");
            }

            if (monthWorkSheet.Range[activityColumnName + (Constants.InvoiceConstants.StartingRowDescriptions - 1)].Value2.ToString() != unitCharge)
            {
                Logger.Warn($"Merged company '{companyName}' has different unit charges in merged invoices for activity '{activity}': '{monthWorkSheet.Range[activityColumnName + (Constants.InvoiceConstants.StartingRowDescriptions - 1)].Value2}' and '{unitCharge}'");
            }
        }

        public static object[,] MakeMergedDataWithAllProjects(
            Dictionary<string, (string, DataTable)> mergedCompaniesData, int activitiesCount, out Dictionary<string, int> startedRowIndexes)
        {
            var projectDescriptions = new List<string>();
            startedRowIndexes = new Dictionary<string, int>();
            int globalRowNumber = 0;
            foreach (var mergedCompanyName in mergedCompaniesData.Keys)
            {
                startedRowIndexes.Add(mergedCompanyName, globalRowNumber);

                var alias = mergedCompaniesData[mergedCompanyName].Item1;
                var data = mergedCompaniesData[mergedCompanyName].Item2;

                projectDescriptions.Add(alias);
                globalRowNumber++;

                int rowNumber = Constants.InvoiceConstants.StartingRowDescriptions + 2;
                while (data.Rows[rowNumber].ItemArray[1].ToString().Trim().ToUpperInvariant() != "TOTAL SUM")
                {
                    globalRowNumber++;
                    projectDescriptions.Add(data.Rows[rowNumber++].ItemArray[1].ToString());
                }
            }

            var result = new object[projectDescriptions.Count, activitiesCount + 2];
            var i = 0;
            foreach (var project in projectDescriptions)
            {
                result[i++, 0] = project;
            }

            return result;
        }

        public static List<string> GetDifferentActivities(Dictionary<string, (string, DataTable)> mergedCompaniesData)
        {
            var activities = new HashSet<string>();
            var activityRow = Constants.InvoiceConstants.StartingRowDescriptions - 1;
            foreach (var companyName in mergedCompaniesData.Keys)
            {
                var activityColumnNumber = Constants.InvoiceConstants.StartingColumnActivityId - 1;
                var data = mergedCompaniesData[companyName].Item2;
                while (data.Rows[activityRow].ItemArray[activityColumnNumber].ToString().Trim().ToLowerInvariant() != "totalsum" &&
                       !string.IsNullOrWhiteSpace(data.Rows[activityRow].ItemArray[activityColumnNumber].ToString()))
                {
                    activities.Add(data.Rows[activityRow].ItemArray[activityColumnNumber].ToString().Trim().ToLowerInvariant());
                    activityColumnNumber++;
                }
            }

            return activities.ToList();
        }

        public static Dictionary<string, (string, DataTable)> ReadTransactionFilesToMerge(
            List<MergingCompanyInfo> mergingCompaniesInfo, string invoiceFolder, string actualMonth)
        {
            var fastExcelProvider = new FastExcelProvider();
            var mergedCompaniesData = new Dictionary<string, (string, DataTable)>();
            foreach (var mergingCompanyInfo in mergingCompaniesInfo)
            {
                var mergingCompanyName = mergingCompanyInfo.RealCompanyName;
                var mergingCompanyAlias = mergingCompanyInfo.Alias;
                var mergedInvoiceFolder = Path.Combine(invoiceFolder, mergingCompanyName);

                if (!Directory.Exists(mergedInvoiceFolder))
                {
                    Logger.Warn($"Transactions of company '{mergingCompanyName}' not found. Merge process for this company was skipped.");
                    continue;
                }

                var filesInMergedInvoiceFolder = Directory.GetFiles(mergedInvoiceFolder);
                if (filesInMergedInvoiceFolder.Length != 1)
                {
                    Logger.Warn($"Folder '{mergedInvoiceFolder}' must contain one file only but there are {filesInMergedInvoiceFolder.Length} files. " +
                                "Merge process for this company was skipped.");
                    continue;
                }

                var mergedInvoicePath = filesInMergedInvoiceFolder[0];
                var mergedCompanyData = fastExcelProvider.GetExcelData(mergedInvoicePath, actualMonth);
                mergedCompaniesData.Add(mergingCompanyName, (mergingCompanyAlias, mergedCompanyData));
            }

            return mergedCompaniesData;
        }
    }
}