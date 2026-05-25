using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using InvoicingTransactions.InvoiceLogic;
using InvoicingTransactions.Properties;
using Microsoft.Office.Interop.Excel;
using Constants = InvoicingTransactions.Helpers.Constants;

namespace InvoicingTransactions.Code
{
    public class GenerateInvoiceEngine
    {
        private const int LimitBlanksRows = 10;
        private const int LimitBlanksCells = 100;

        // Create the result row with the SUM for the company in the details Worksheet
        public static string CreateSumRowInvoicePrepaid(_Worksheet detailsWs, int activityCount, string companyName)
        {
            try
            {
                var firstColumnLetter = myStringUtils.GetExcelColumnName(Constants.InvoiceConstants.StartingColumnActivityId);
                var lastColumnLetter = myStringUtils.GetExcelColumnName(Constants.InvoiceConstants.StartingColumnActivityId + activityCount - 1);
                var totalSumColumnLetter = myStringUtils.GetExcelColumnName(Constants.InvoiceConstants.StartingColumnActivityId + activityCount);

                //Final formula :TOTAL SUM
                var totalSumCell = totalSumColumnLetter + Constants.PrepaidConstants.StartingRowProjectsDetailsWorksheet;

                var rowNumber = Constants.PrepaidConstants.StartingRowProjectsDetailsWorksheet;
                detailsWs.Range[totalSumCell].Value2 = $"=SUM({firstColumnLetter}{rowNumber}:{lastColumnLetter}{rowNumber})";

                return totalSumCell;
            }
            catch (Exception ex)
            {
                throw new Exception("Error trying to create total sum row for company : " + companyName, ex);
            }
        }

        // Clears all extra or add needed count of activity columns
        public static void PrepareActivityColumns(_Worksheet detailsWorkSheet, int activityListCount)
        {
            try
            {
                var totalSumColumn = ExcelApplication.FindColumnNumber("TotalSum", LimitBlanksRows, detailsWorkSheet);
                var newTotalSumColumn = activityListCount + Constants.InvoiceConstants.StartingColumnActivityId;
                var currentColumn = totalSumColumn;

                if (newTotalSumColumn < totalSumColumn)          // Clears all columns starting from the last activity and ending to the TotalSum column
                {
                    var newTotalSumColumnLetter = myStringUtils.GetExcelColumnName(newTotalSumColumn);
                    var totalSumColumnLetter = myStringUtils.GetExcelColumnName(totalSumColumn);

                    var clearRange = detailsWorkSheet.Range[newTotalSumColumnLetter + "1", totalSumColumnLetter + "9"];

                    clearRange.ClearFormats();
                    clearRange.ClearContents();
                    clearRange.ClearOutline();
                }
                else if (newTotalSumColumn > totalSumColumn)     // Add activity columns
                {
                    var columnLastActivityLetter = myStringUtils.GetExcelColumnName(totalSumColumn - 1);
                    var fromRange = detailsWorkSheet.Range[$"{columnLastActivityLetter}1", $"{columnLastActivityLetter}10"];

                    do
                    {
                        var columnNewActivityLetter = myStringUtils.GetExcelColumnName(currentColumn);

                        var toRange = detailsWorkSheet.Range[$"{columnNewActivityLetter}1", $"{columnNewActivityLetter}10"];

                        fromRange.Copy(toRange);

                        currentColumn++;
                    } while (currentColumn < newTotalSumColumn);
                }
            }
            catch (ColumnNotFoundException)
            {
                // Column is not found, so it is Ok on our case. It might not exist in the new template
            }
        }

        // Returns new TotalSum column letter
        public static void CreateNewTotalColumnAfterTheLastActivity(_Worksheet detailsWorkSheet, int activityCount)
        {
            var columnBeforeTotalSum = myStringUtils.GetExcelColumnName(activityCount + Constants.InvoiceConstants.StartingColumnActivityId - 1);
            var cellBeforeTotalSum = detailsWorkSheet.Range[columnBeforeTotalSum + Constants.InvoiceConstants.StartingRowDescriptions];

            var totalSumColumn = myStringUtils.GetExcelColumnName(activityCount + Constants.InvoiceConstants.StartingColumnActivityId);
            var totalSumCell = detailsWorkSheet.Range[totalSumColumn + Constants.InvoiceConstants.StartingRowDescriptions];

            totalSumCell.Value2 = "TotalSum";

            var totalSumRange = detailsWorkSheet.Range[totalSumColumn + Constants.InvoiceConstants.StartingRowDescriptions, totalSumColumn + (Constants.InvoiceConstants.StartingRowDescriptions + 3)];

            totalSumRange.Interior.Color = ColorTranslator.ToOle(Color.FromArgb(255, 213, 255, 255));
            totalSumRange.Font.Bold = true;
            totalSumRange.Font.Size = cellBeforeTotalSum.Font.Size;
            totalSumRange.Font.Name = cellBeforeTotalSum.Font.Name;
            totalSumRange.HorizontalAlignment = cellBeforeTotalSum.HorizontalAlignment;

            totalSumRange.Borders.LineStyle = XlLineStyle.xlContinuous;

            totalSumRange.Borders[XlBordersIndex.xlEdgeLeft].Weight = 3;
            totalSumRange.Borders[XlBordersIndex.xlEdgeLeft].LineStyle = XlLineStyle.xlContinuous;

            totalSumRange.Borders[XlBordersIndex.xlEdgeRight].Weight = 3;
            totalSumRange.Borders[XlBordersIndex.xlEdgeRight].LineStyle = XlLineStyle.xlContinuous;

            totalSumRange.Borders[XlBordersIndex.xlEdgeTop].Weight = 3;
            totalSumRange.Borders[XlBordersIndex.xlEdgeTop].LineStyle = XlLineStyle.xlContinuous;

            totalSumRange.Borders[XlBordersIndex.xlEdgeBottom].Weight = 3;
            totalSumRange.Borders[XlBordersIndex.xlEdgeBottom].LineStyle = XlLineStyle.xlContinuous;

            totalSumRange.Borders[XlBordersIndex.xlInsideHorizontal].Weight = 2;
            totalSumRange.Borders[XlBordersIndex.xlInsideHorizontal].LineStyle = XlLineStyle.xlContinuous;

            totalSumRange.Borders[XlBordersIndex.xlInsideVertical].Weight = 2;
            totalSumRange.Borders[XlBordersIndex.xlInsideVertical].LineStyle = XlLineStyle.xlContinuous;

            totalSumRange.EntireColumn.AutoFit();
        }

        //Create Header with the ActivitySetting for the company in the details Worksheet
        private static void CreateHeaderInvoice(_Worksheet detailsWorkSheet, _Worksheet mainWorkSheet, Company localCompany)
        {
            try
            {
                //Month
                detailsWorkSheet.Range[$"A{Constants.InvoiceConstants.StartingRowDescriptions + 1}"].Value2 = InvoicingLogic.SelectedMonth.ToUpper();
                detailsWorkSheet.Range[$"A{Constants.InvoiceConstants.StartingRowDescriptions + 1}"].EntireColumn.AutoFit();

                var activityData = new object[3, localCompany.ActivityList.Count];
                //Activities
                for (int i = 0; i < localCompany.ActivityList.Count; i++)
                {
                    ActivityType activity = localCompany.ActivityList[i];

                    activityData[0, i] = activity.ApplicablePricing;
                    activityData[1, i] = activity.UnitCharge;
                    activityData[2, i] = activity.Description;
                }

                var startingColumnActivityIdLetter = myStringUtils.GetExcelColumnName(Constants.InvoiceConstants.StartingColumnActivityId);
                var finishingColumnActivityIdLetter = myStringUtils.GetExcelColumnName(Constants.InvoiceConstants.StartingColumnActivityId + (localCompany.ActivityList.Count - 1));
                var activityRange = detailsWorkSheet.Range[startingColumnActivityIdLetter + 3, finishingColumnActivityIdLetter + 5];

                activityRange.Value2 = activityData;
                detailsWorkSheet.Range["A" + Constants.InvoiceConstants.StartingRowDescriptions].EntireRow.AutoFit();

                //Main WorkSheet Prepare the header (Prepaid)
                InvoicingEngine.PrepareHeaderSheet(localCompany.NameREAL, mainWorkSheet);
            }
            catch (Exception ex)
            {
                Logger.Verb($"Error trying to create header for company : {localCompany}.\r\nException: {ex}");
                throw new Exception($"Error trying to create header for company : {localCompany}.");
            }
        }

        private static void CopyProjectsFromPivotTableIntoMonthWs(
            Dictionary<string, List<PivotTableEntry>> projectDescription2ActivityList,
            _Worksheet destinyWs,
            string companyName,
            Company companyRules)
        {
            // Create 1 based 2 dims array to fill with activity data from pivot table  
            int rowsCount = projectDescription2ActivityList.Keys.Count;
            int columnsCount = Constants.InvoiceConstants.StartingColumnActivityId + companyRules.ActivityList.Count;

            var data = Array.CreateInstance(
                typeof(object),
                new [] { rowsCount, columnsCount },
                new [] { 1, 1 });

            // Initialize array with real activity data
            // Fill array from the end to begin just to produce same result/order as "old" code 
            // So we can compare result/invoice files produced by old and new versions
            int actualRow = 1;
            for (int i = projectDescription2ActivityList.Count - 1; i >= 0; i--)
            {
                var item = projectDescription2ActivityList.ElementAt(i);
                foreach (var activity in item.Value)
                {
                    var activityIndex = companyRules.ActivityList.FindIndex(x => x.ID == activity.ActivityType);
                    if (activityIndex > -1)
                    {
                        if (data.GetValue(actualRow, 2) == null)
                        {
                            data.SetValue(item.Key, actualRow, 2);
                        }

                        var currentValue = data.GetValue(actualRow,
                            activityIndex + Constants.InvoiceConstants.StartingColumnActivityId);
                        data.SetValue(Convert.ToInt32(currentValue) + activity.Transactions, actualRow,
                            activityIndex + Constants.InvoiceConstants.StartingColumnActivityId);
                    }
                }

                if (data.GetValue(actualRow, 2) != null)
                {
                    actualRow++;
                }
            }

            actualRow--;

            var rowRange = destinyWs.Range["A" + Constants.PrepaidConstants.StartingRowProjectsDescDetailWorksheet].EntireRow;
            var dataRange = rowRange.Resize[actualRow, columnsCount];
            dataRange.Insert(XlInsertShiftDirection.xlShiftDown, true);

            rowRange = destinyWs.Range["A" + Constants.PrepaidConstants.StartingRowProjectsDetailsWorksheet].EntireRow;
            dataRange = rowRange.Resize[actualRow, columnsCount];
            dataRange.Value2 = data;

            destinyWs.Range["B1"].EntireColumn.AutoFit();
        }

        private static bool ValidateRightFormatSourceFiles(ExcelApplication excelApplication, string[] rightStructure)
        {
            try
            {
                var excelSheets = excelApplication.Workbook.Worksheets;
                if (excelSheets.Count > 1)
                {
                    Logger.Error("Source file must contain only one sheet.");
                    return false;
                }

                // The select the worksheet FROM WHERE we will GET the data
                excelApplication.Worksheet = (_Worksheet)excelSheets.Item[1];

                // First we will check if the firsts columns or rows are blank.
                // If they are blanks then we will deleted until we get the first column with data
                string columnLetter = myStringUtils.GetExcelColumnName(1);
                while (excelApplication.CheckIfBlankColumn(columnLetter))
                {
                    excelApplication.Worksheet.Range[$"{columnLetter}1"].EntireColumn.Delete(Missing.Value);
                }

                while (excelApplication.CheckIfBlankRow(1))
                {
                    excelApplication.Worksheet.Range[$"{columnLetter}1"].EntireRow.Delete(Missing.Value);
                }

                // First Column with Data
                for (int iCount = 0; iCount < rightStructure.Length; iCount++)
                {
                    columnLetter = myStringUtils.GetExcelColumnName(iCount + 1);
                    var actualField = excelApplication.Worksheet.Range[$"{columnLetter}1"].Text.ToString();

                    if (string.Compare(actualField, rightStructure[iCount], StringComparison.OrdinalIgnoreCase) != 0)
                    {
                        Logger.Error($"Column header ({actualField}) is not expected ({rightStructure[iCount]}).");
                        return false;
                    }
                }

                // Find the last used row in column A
                int lastRow = ((Range)excelApplication.Worksheet.Cells[excelApplication.Worksheet.Rows.Count, "A"]).End[XlDirection.xlUp].Row;

                if (lastRow > 2)
                {
                    // Remove blank rows between the header and the first data row
                    while (excelApplication.CheckIfBlankRow(2))
                    {
                        excelApplication.Worksheet.Range[$"{columnLetter}2"].EntireRow.Delete(Missing.Value);
                    }
                }

                return true;
            }
            catch (Exception e)
            {
                Logger.Exception(e, $"Error validating source file '{excelApplication.FileName}' format");
                return false;
            }
        }

        public static bool ValidateRightFormatSourceReportalFile(ExcelApplication excelApplication)
        {
            string[] rightStructure =
            {
                Resources.HeaderSourceNumTransactions,
                Resources.HeaderSourceReportNumber,
                Resources.HeaderSourceActivityType,
                Resources.HeaderSourceProjectName,
                Resources.HeaderSourceReportCompany,
                Resources.HeaderSourceReportTable
            };

            // Structure should be: txns, Reportnumber, ActivitytypeID, Description, Companyname, Tables
            return ValidateRightFormatSourceFiles(excelApplication, rightStructure);
        }

        public static bool ValidateRightFormatSourceFile(ExcelApplication excelApplication)
        {
            string[] rightStructure =
                {
                    Resources.HeaderSourceNumTransactions,
                    Resources.HeaderSourceProjectNumber,
                    Resources.HeaderSourceActivityType,
                    Resources.HeaderSourceProjectName,
                    Resources.HeaderSourceCompanyName,
                    Resources.HeaderSourceCreator
                };

            // Structure should be: txns, ProjectID, ActivitytypeID, Description, Companyname, Creator
            return ValidateRightFormatSourceFiles(excelApplication, rightStructure);
        }

        private enum ColumnType
        {
            Integer = 1,
            Text
        }

        /// <summary>
        /// Convert the Excel class loaded into a NEW excel file with a PIVOT table:
        ///     + Deleting null values
        ///     + Deleting Transaction Type1 with less than numberTransaction chosen in Settings
        ///     + Merge the data from the Actual Excel class Worksheets into one worksheet in the new excel file
        /// </summary>
        /// <param name="sourceFile">Object with source file</param>
        /// <param name="pivotTable">Object with pivot table</param>
        public static void TransformIntoPivotTable(ExcelApplication sourceFile, ExcelApplication pivotTable)
        {
            var excelSheets = sourceFile.Workbook.Worksheets;
            pivotTable.CreteNewWorkbook();

            //From the new file, select the worksheet where we will SEND the data
            var pivotSheet = pivotTable.CreateNewWorksheet(
                Resources.PivotTable_WorksheetName_FullList);

            for (int i = 1; i <= excelSheets.Count; i++)
            {
                //Select the worksheet FROM WHERE we will GET the data
                sourceFile.Worksheet = (_Worksheet)excelSheets.Item[i];
                int destinyStartRow = sourceFile.CalculateStartRow(pivotSheet);

                //--------- 1st copy ----TRANSACTIONS-----------//
                CopyColumnDataIntoWorkSheet(sourceFile, pivotSheet, "A1", "A", destinyStartRow, ColumnType.Integer);

                //Only we will take this columns the first time 
                //(when we are processing the Projects not the Reports 2nd time - Avoid take Tables names)
                if (i < 2)
                {
                    //--------- 2nd copy --------REPORT NUMBER-------//
                    CopyColumnDataIntoWorkSheet(sourceFile, pivotSheet, "B1", "B", destinyStartRow, ColumnType.Text);
                }
                else
                {
                    //We will take the first part of the ProjectName when we are processing the reports
                    //PROJECT NAME (DESCRIPTION)  : Report(1234) - XXXXXXXXXXXXXXXXXXXXXXXXX  
                    //we will copy only in B1 the Report(1234)
                    CopyColumnReportProject(sourceFile, pivotSheet, "D1", "B", destinyStartRow);
                }

                //--------- 3rd copy --------ACTIVITY ID-------//
                CopyColumnDataIntoWorkSheet(sourceFile, pivotSheet, "C1", "C", destinyStartRow, ColumnType.Integer);

                if (i < 2)
                {
                    //--------- 4th copy ----- PROJECT NAME (DESCRIPTION)-------//
                    CopyColumnDataIntoWorkSheet(sourceFile, pivotSheet, "D1", "D", destinyStartRow, ColumnType.Text);
                }
                else
                {
                    //--------- 4th copy ----- PROJECT NAME (DESCRIPTION) WITHOUT REPORT NUMBER-------//
                    CopyColumnReportDescriptWithOutProjectNum(sourceFile, pivotSheet, "D1", "D", destinyStartRow);
                }


                //--------- 5th copy ---- COMPANY NAME --------//
                CopyColumnDataIntoWorkSheet(sourceFile, pivotSheet, "E1", "E", destinyStartRow, ColumnType.Text);

                //Only we will take this columns the first time 
                //(when we are processing the Projects not the Reports 2nd time - Avoid take Tables names)
                if (i < 2)
                {
                    //--------- 6th copy ------ CREATOR -----//
                    CopyColumnDataIntoWorkSheet(sourceFile, pivotSheet, "F1", "F", destinyStartRow, ColumnType.Text);
                }
            }

            //Clean Up - Deleted null values
            DeleteNullValuesAndMinNumberTrans(pivotSheet, Settings.Default.MinimumNumberTransactions, Settings.Default.LookUpColumnNULLS);

            //--------- copy FORMULA ---------------//                
            CopyFormulaIntoColumn(sourceFile, pivotSheet, "G", "=(B1) & \" - \" & (D1) & \" - \" & (F1) ");

            // ---------- insert HEADER and sort SHEET -------------//
            InsertHeaderSortSheet(pivotSheet);

            CreatePivotTable(sourceFile, pivotTable.Workbook);
        }

        private static void InsertHeaderSortSheet(_Worksheet pivotSheet)
        {
            string[] headersPivotTable =
                {
                    Resources.HeaderPivotTableNumTransactions,
                    Resources.HeaderPivotTablePorjectNumber,
                    Resources.HeaderPivotTableActivityType,
                    Resources.HeaderPivotTablePorjectName,
                    Resources.HeaderPivotTableCompanyName,
                    Resources.HeaderPivotTableCreator,
                    Resources.HeaderPivotTableFullName
                };

            //First we order all the rows
            Range objRange = pivotSheet.Range["A1", "G1"].EntireColumn;
            objRange.AutoFit();
            objRange.Sort(objRange.Columns[5, Missing.Value], XlSortOrder.xlAscending, objRange.Columns[2, Missing.Value], 
                Missing.Value, XlSortOrder.xlDescending, Missing.Value, XlSortOrder.xlDescending, XlYesNoGuess.xlYes, 
                Missing.Value, Missing.Value, XlSortOrientation.xlSortColumns);

            //Here we do the INSERT
            Range row = pivotSheet.Range["A1", "G1"];

            row.Insert(XlInsertShiftDirection.xlShiftDown, false);
            row.Value2 = headersPivotTable;
            row.Font.Bold = true;

            row = pivotSheet.Range["A1", "G1"];
            row.Delete(XlDeleteShiftDirection.xlShiftUp);
        }

        private static void CopyFormulaIntoColumn(ExcelApplication sourceFile, _Worksheet pivotSheet, string formulaColumn, string formula)
        {
            int lastRow = sourceFile.CalculateStartRow(pivotSheet);
            pivotSheet.Range[$"{formulaColumn}1", formulaColumn + lastRow].Formula = formula;
        }

        private static void DeleteNullValuesAndMinNumberTrans(_Worksheet pivotSheet, int iMinNumTrans, string nullColumn)
        {
            object[,] usedRange = (object[,])pivotSheet.UsedRange.Value2;
            int nullColumnIndex = FindColumnIndex(nullColumn, usedRange);

            object[,] newRange = new object[usedRange.GetLength(0), usedRange.GetLength(1)];
            int newRangeRowCount = 0;
            for (int i = 1; i <= usedRange.GetLength(0); i++)
            {
                if (usedRange[i, 1] == null || !int.TryParse(usedRange[i, 1].ToString(), out int currentNumTrans))
                    currentNumTrans = -1;
                if (usedRange[i, 3] == null || !int.TryParse(usedRange[i, 3].ToString(), out int currentTypeTrans))
                    currentTypeTrans = -1;

                if ((currentTypeTrans == 1 && currentNumTrans <= iMinNumTrans) || usedRange[i, nullColumnIndex] == null )
                {
                    continue;
                }

                for (int j = 1; j <= usedRange.GetLength(1); j++)
                {
                    if (usedRange[i, j] != null && usedRange[i, j].ToString().StartsWith("="))
                    {
                        newRange[newRangeRowCount, j - 1] = usedRange[i, j].ToString().TrimStart('=');
                    }
                    else
                    {
                        newRange[newRangeRowCount, j - 1] = usedRange[i, j];
                    }
                }

                newRangeRowCount++;
            }

            pivotSheet.UsedRange.Value2 = newRange;
        }

        private static int FindColumnIndex(string nameColumn, object[,] usedRange)
        {
            int rowIndex = 1, colIndex = 1;

            while (string.Compare(usedRange[rowIndex, colIndex].ToString(), nameColumn, StringComparison.OrdinalIgnoreCase) != 0)
            {
                colIndex++;
                if (colIndex >= 7)
                {
                    rowIndex++;
                    colIndex = 1;
                }
            }

            return colIndex;
        }

        private static void CopyColumnDataIntoWorkSheet(
            ExcelApplication sourceFile, _Worksheet pivotSheet, string columnOrigin, string columnDestiny, int destinyStartRow, ColumnType type)
        {
            try
            {
                //GET the values FROM ORIGIN Excel sheet
                string[] valueString = sourceFile.GetEntireColumnData(columnOrigin);

                int lastRow = 1, blankCells = 0;
                if (type == ColumnType.Integer)
                {
                    // Convert String into INT array bidimensional to COPY
                    var value2 = new int[valueString.Length, 1];

                    for (int iCont = 1; iCont < valueString.Length && blankCells <= LimitBlanksCells; iCont++)
                    {
                        if (valueString[iCont] == null || !int.TryParse(valueString[iCont], out int currentNumTrans))
                            value2[iCont - 1, 0] = 1;
                        else
                            value2[iCont - 1, 0] = currentNumTrans;

                        if (string.IsNullOrEmpty(valueString[iCont]))
                            blankCells++;
                        else
                        {
                            lastRow = iCont + 1;
                            blankCells = 0;
                        }
                    }

                    string limit = columnDestiny + (destinyStartRow + lastRow);
                    pivotSheet.Range[$"{columnDestiny}1"].Value2 = valueString[0];
                    pivotSheet.Range[columnDestiny + (destinyStartRow + 1), limit].Value2 = value2;
                }
                else
                {
                    // Convert String into array bidimensional to COPY
                    string[,] value2 = new string[valueString.Length, 1];

                    for (int iCont = 0; iCont < valueString.Length && blankCells <= LimitBlanksCells; iCont++)
                    {
                        value2[iCont, 0] = valueString[iCont];

                        if (string.IsNullOrEmpty(valueString[iCont]))
                            blankCells++;
                        else
                        {
                            lastRow = iCont + 1;
                            blankCells = 0;
                        }
                    }

                    string limit = columnDestiny + (destinyStartRow + lastRow);
                    pivotSheet.Range[columnDestiny + destinyStartRow, limit].Value2 = value2;
                }
            }
            catch (Exception e)
            {
                throw new InvocingAppException(
                    $"Error trying to copy column: {columnOrigin}",
                    e);
            }
        }

        private static void CopyColumnReportProject(
            ExcelApplication sourceFile, _Worksheet localWorkSheet, string columnOrigin, string columnDestiny, int destinyStartRow)
        {
            try
            {
                //GET the values FROM ORIGIN Excel sheet
                string[] valueString = sourceFile.GetEntireColumnData(columnOrigin);

                int lastRow = 1, blankCells = 0;
                // Convert String into array bidimensional to COPY
                var value2 = new string[valueString.Length, 1];

                for (int iCont = 0; iCont < valueString.Length && blankCells <= LimitBlanksCells; iCont++)
                {
                    if (valueString[iCont] != null && valueString[iCont].IndexOf(":", StringComparison.Ordinal) > -1)
                        value2[iCont, 0] = valueString[iCont].Substring(0, valueString[iCont].IndexOf(":", StringComparison.Ordinal));
                    else
                        value2[iCont, 0] = valueString[iCont];

                    if (string.IsNullOrEmpty(valueString[iCont]))
                        blankCells++;
                    else
                    {
                        lastRow = iCont + 1;
                        blankCells = 0;
                    }
                }

                string limit = columnDestiny + (destinyStartRow + lastRow);
                localWorkSheet.Range[columnDestiny + destinyStartRow, limit].Value2 = value2;
            }
            catch (Exception e)
            {
                throw new InvocingAppException($"Error trying to copy column: {columnOrigin}", e);
            }
        }

        private static void CopyColumnReportDescriptWithOutProjectNum(
            ExcelApplication sourceFile, _Worksheet localWorkSheet, string columnOrigin, string columnDestiny, int destinyStartRow)
        {
            try
            {
                //GET the values FROM ORIGIN Excel sheet
                string[] valueString = sourceFile.GetEntireColumnData(columnOrigin);

                int lastRow = 1, blankCells = 0;
                // Convert String into array bidimensional to COPY
                var value2 = new string[valueString.Length, 1];

                for (int iCont = 0; iCont < valueString.Length && blankCells <= LimitBlanksCells; iCont++)
                {
                    value2[iCont, 0] = valueString[iCont] != null && valueString[iCont].IndexOf(":", StringComparison.Ordinal) > -1
                                           ? valueString[iCont].Substring(valueString[iCont].IndexOf(":", StringComparison.Ordinal) + 2)
                                           : valueString[iCont];

                    if (string.IsNullOrEmpty(valueString[iCont]))
                        blankCells++;
                    else
                    {
                        lastRow = iCont + 1;
                        blankCells = 0;
                    }
                }
                string limit = columnDestiny + (destinyStartRow + lastRow);
                localWorkSheet.Range[columnDestiny + destinyStartRow, limit].Value2 = value2;
            }
            catch (Exception e)
            {
                throw new InvocingAppException($"Error trying to copy column: {columnOrigin}", e);
            }
        }

        private static void CreatePivotTable(ExcelApplication sourceFile, _Workbook localWorkBook)
        {
            //SELECT THE COLUMNS THAT WE WILL USE IN THE PIVOT TABLE AS A ROWS
            string[] rowFields = { Resources.HeaderPivotTableCompanyName, Resources.HeaderPivotTableFullName };

            //SELECT THE COLUMNS THAT WE WILL USE IN THE PIVOT TABLE AS A COLUMNS
            string[] columnFields = { Resources.HeaderPivotTableActivityType };

            //From the new file, select the worksheet FROM WHERE we COPY the data
            var localWorkSheet = (_Worksheet)localWorkBook.Sheets.Item[2];
            localWorkSheet.Name = Resources.PivotTable_WorkSheetName_PivotTable;

            PivotCaches cache = localWorkBook.PivotCaches();

            int lastRow = sourceFile.CalculateStartRow((_Worksheet)localWorkBook.Sheets.Item[1]);

            var pivotCache = cache.Add(
                XlPivotTableSourceType.xlDatabase,
                $"{Resources.PivotTable_WorksheetName_FullList}!R1C1:R{lastRow}C7");

            pivotCache.CreatePivotTable(
                localWorkSheet.Range["B2"],
                "PivotTable1",
                Missing.Value,
                XlPivotTableVersionList.xlPivotTableVersion10);

            if (localWorkSheet.PivotTables("PivotTable1") is PivotTable pivotTable)
            {
                pivotTable.AddFields(rowFields, columnFields, Missing.Value, Missing.Value);

                var pivotField = (PivotField)pivotTable.PivotFields(Resources.HeaderInvoiceNumTransactions);
                pivotField.Orientation = XlPivotFieldOrientation.xlDataField;

                // Adjusts the properties of the new PivotTable to format information the desired way.
                pivotTable.ErrorString = " -- ";
                pivotTable.DisplayErrorString = true;
                pivotTable.NullString = " -- ";
            }
            else
                throw new Exception("Pivot table could not be found.");
        }

        public static void GenerateInvoices(
            List<MergeCompanyInfo> mergeInfo,
            Dictionary<string, Dictionary<string, List<PivotTableEntry>>> pivotTableData,
            Dictionary<string, Company> companiesFromRuleFile,
            ExcelApplication transactions,
            string site,
            ProgressBar ctlProgress,
            string selectedMonth,
            string selectedYear)
        {
            var set = Settings.Default;
            
            var transactionsWorksheet = InvoicingEngine.MakeTitleForTransactionFile(transactions.GetExcelWorksheet(site));
            var transactionsData = new object[pivotTableData.Keys.Count, 3];

            var counter = 0;

            string actualMonth = selectedMonth.ToUpper();

            using (var companyInvoice = new ExcelApplication())
            {
                ctlProgress.Maximum = pivotTableData.Keys.Count;

                foreach (string companyNameFromPivotTable in pivotTableData.Keys)
                {
                    Logger.Verb($"Processing '{companyNameFromPivotTable}' company...");

                    try
                    {
                        companiesFromRuleFile.TryGetValue(companyNameFromPivotTable, out Company companyRules);

                        if (companyRules == null)
                        {
                            Logger.Warn($"Pivot table contains '{companyNameFromPivotTable}' company which was not found in rules file. Invoice generation for this company was skipped");
                            InvoicingEngine.IncrementProgressBar(ctlProgress);
                            continue;
                        }

                        var invoiceFileName = $"Transactions_{companyRules.NameFIRM}_{selectedYear}";
                        var invoicePath = Path.Combine(set.InvoicesFolder, $"{selectedYear}\\{companyRules.NameREAL}", $"{invoiceFileName}.xls");

                        // Don't spend the time on closing the excel, just close the file and open in the same excel process
                        companyInvoice.CloseFile();

                        if (!File.Exists(invoicePath))
                        {
                            //Read template
                            Logger.Verb($"Invoice file '{invoicePath}' is not found, using template '{set.InvoiceTemplateFilePath}'");
                            companyInvoice.OpenFile(set.InvoiceTemplateFilePath, false);
                        }
                        else
                        {
                            companyInvoice.OpenFile(invoicePath, false, companyRules.Password);
                        }

                        var monthWorksheet = companyInvoice.GetExcelWorksheet(actualMonth);
                        var monthInFile = monthWorksheet.Range[$"A{Constants.InvoiceConstants.StartingRowDescriptions + 1}"].Text.ToString();

                        if (actualMonth != monthInFile)
                        {
                            var mainWorksheet = companyInvoice.GetExcelWorksheet(Resources.Invoice_WorkSheetName_Main);

                            // Row in the main worksheet that corresponding to the month being processed
                            var monthBeingProcessed = DateTime.ParseExact(actualMonth, "MMMM", new CultureInfo("en-US")).Month;
                            var monthTotalSumRowInMainWorksheet = Constants.PrepaidConstants.StartingRowPurchasedMainWorksheet + monthBeingProcessed * 2;

                            // Old, already generated invoices has Total column in the prefixed column
                            // Now, because count of activities grows, we don't want to have total in the prefixed column
                            // Now, we will put total column right after the last activity column
                            // So, Total position will be dynamic now and will depend on the amount of activities
                            PrepareActivityColumns(monthWorksheet, companyRules.ActivityList.Count);

                            // Create Header with the ActivitySetting for the company                
                            CreateHeaderInvoice(monthWorksheet, mainWorksheet, companyRules);

                            // Creates new Total column and puts corresponding formula
                            CreateNewTotalColumnAfterTheLastActivity(monthWorksheet, companyRules.ActivityList.Count);

                            // Create Sum Row with formula(companyInvoice.GetExcelWorksheet(Resources.Invoice_WorkSheetName_Main),companyRules)
                            var totalColumnCell = CreateSumRowInvoicePrepaid(monthWorksheet, companyRules.ActivityList.Count, companyRules.NameFIRM);

                            // Upper we have changed total column in the details ws, so, we have to update corresponding cell in the totals aka main ws
                            mainWorksheet.Range["C" + monthTotalSumRowInMainWorksheet].Value2 = $"={actualMonth}!{totalColumnCell}";

                            // Copy projects from pivot table file into Details Sheet Invoice file                            
                            CopyProjectsFromPivotTableIntoMonthWs(
                                pivotTableData[companyNameFromPivotTable],
                                monthWorksheet,
                                companyNameFromPivotTable,
                                companyRules);

                            // Copy number of transaction purchased if have been purchase in the same year
                            if (selectedYear == companyRules.DatePurchased.Year.ToString())
                            {
                                int rowPurchased = Constants.PrepaidConstants.StartingRowPurchasedMainWorksheet + (companyRules.DatePurchased.Month * 2);
                                mainWorksheet.Range[$"F{rowPurchased}"].Value2 = companyRules.NumTrans;
                            }

                            // Add remaining Transactions into Invoice if it has been selected
                            if (Settings.Default.UploadRemainingTransactions && Math.Abs(companyRules.RemainingTrans) > 0)
                                mainWorksheet.Range[$"E{Constants.PrepaidConstants.StartingRowRemainingTrans}"].Value2 = companyRules.RemainingTrans;

                            // Get the totalSum and save into CompanyProperty
                            var totalRowValue = mainWorksheet.Range["C" + monthTotalSumRowInMainWorksheet].Text.ToString();
                            companyRules.TotalCharge = myStringUtils.TransformUnitCharge(totalRowValue);

                            companyInvoice.SaveAs(invoicePath, companyRules.Password);

                            Logger.Success("TRANSACTIONS CREATED: \t " + companyNameFromPivotTable + " \t TOTAL CHARGE: " + companyRules.TotalCharge);
                        } // if (actualMonth != monthInFile)
                        else
                        {
                            Logger.Warn($"Transactions of company '{companyNameFromPivotTable}' for month '{actualMonth}' already exist. Generation was skipped.");
                        }

                        transactionsData[counter, 0] = companyNameFromPivotTable;
                        transactionsData[counter, 1] = companyRules.TotalCharge;
                        transactionsData[counter, 2] = InvoicingEngine.GetMarkForEmailSending(mergeInfo, companyRules.NameREAL);
                        counter++;

                        Logger.Verb($"Processing '{companyNameFromPivotTable}' company finished successfully");
                    } // try, process invoice per company
                    catch (Exception e)
                    {
                        Logger.Exception(e, $"Processing '{companyNameFromPivotTable}' company failed");
                    }

                    InvoicingEngine.IncrementProgressBar(ctlProgress);
                } // foreach (string companyNameFromPivotTable in companiesListFromPivotTable)

                counter++;
                transactionsWorksheet.Range[$"A2", "C" + counter].Value2 = transactionsData;
            } // using (var companyInvoice = new ExcelApplication())
        }

        /// <summary>
        /// Groups activity data by company first and the by project description within a single company
        /// TODO: Try GroupBy & ToDictionary LINQ, might be simpler
        /// </summary>
        public static Dictionary<string, Dictionary<string, List<PivotTableEntry>>> ReadPivotTable(ExcelApplication pivotTable)
        {
            var ws = pivotTable.GetExcelWorksheet(Resources.PivotTable_WorksheetName_FullList);

            var company2Description2ActivityList = new Dictionary<string, Dictionary<string, List<PivotTableEntry>>>();

            var excelData = (Array)ws.UsedRange.Value2;
            var rowsCount = excelData.GetLength(0);

            // Start from second row, skip header
            for (int i = 2; i <= rowsCount; ++i)
            {
                if (excelData.GetValue(i, 1) == null || excelData.GetValue(i, 3) == null ||
                    excelData.GetValue(i, 5) == null || excelData.GetValue(i, 7) == null)
                {
                    continue;
                }

                var entry = new PivotTableEntry
                {
                    Transactions = Convert.ToInt32(excelData.GetValue(i, 1)),       // A column
                    ActivityType = Convert.ToInt32(excelData.GetValue(i, 3)),       // C column
                    Company = excelData.GetValue(i, 5).ToString().Trim(),           // E column
                    Description = excelData.GetValue(i, 7).ToString()               // G column
                };

                company2Description2ActivityList.TryGetValue(entry.Company, out var description2ActivityList);

                if (description2ActivityList == null)
                {
                    // Seems we have started processing new company, lets add new grouping for it
                    description2ActivityList = new Dictionary<string, List<PivotTableEntry>>
                    {
                        {
                            entry.Description, new List<PivotTableEntry> { entry }
                        }
                    };

                    company2Description2ActivityList.Add(entry.Company, description2ActivityList);
                }
                else
                {
                    // Per company grouping found, lest search for the per project description grouping
                    description2ActivityList.TryGetValue(entry.Description, out var activityList);

                    if (activityList == null)
                    {
                        // Create new per project description grouping
                        description2ActivityList.Add(entry.Description, new List<PivotTableEntry> { entry });
                    }
                    else
                    {
                        activityList.Add(entry);
                    }
                }
            }

            return company2Description2ActivityList;
        }
    }
}