using System;
using System.IO;
using System.Reflection;
using Microsoft.Office.Interop.Excel;

using Application = Microsoft.Office.Interop.Excel.Application;

namespace InvoicingTransactions.Code
{
    public class ExcelApplication : IDisposable
    {
        private const int LimitBlanksRows = 100;
        private const int LimitBlanksColumns = 10;

        private static readonly Missing Missing = Missing.Value;

        private Application _excelApp;
        private Sheets _excelSheets;

        public _Worksheet Worksheet { get; set; }

        public Workbook Workbook { get; private set; }

        public string FileName { get; private set; }

        public bool IsReadOnly { get; private set; }

        public ExcelApplication()
        {
            StartExcel();
        }

         private void StartExcel()
        {
            if (_excelApp != null)
            {
                throw new InvocingAppException("Internal error - excel application is already started");
            }

            _excelApp = new ApplicationClass();
            _excelApp.DisplayAlerts = false;
            //_excelApp.Visible = true; // For testing purposes
        }

        public void StopExcel()
        {
            if (_excelApp == null)
            {
                return;
            }

            _excelApp.Quit();

            _excelApp = null;
            Workbook = null;
            _excelSheets = null;
            Worksheet = null;
        }

        public void Dispose()
        {
            try
            {
                CloseFile();

                StopExcel();
            }
            catch(Exception e)
            {
                // Never throw from Dispose()...
                Logger.Exception(e);
            }
        }

        private static bool IsFileLocked(string filename)
        {
            try
            {
                new FileStream(filename, FileMode.Open, FileAccess.ReadWrite, FileShare.None).Close();
            }
            catch (IOException)
            {
                //the file is unavailable because it is:
                //still being written to
                //or being processed by another thread
                //or does not exist (has already been processed)
                return true;
            }

            //file is not locked
            return false;
        }

        /// <summary>
        /// The following function will take in a filename, and a password
        /// associated, if needed, to open the file. Return OK if has open successful the file
        /// </summary>
        public void OpenFile(string fileName, bool readOnly, string password = null)
        {
            try
            {
                Logger.Verb($"Opening '{fileName}' file...");

                if (!File.Exists(fileName))
                {
                    throw new FileNotFoundException($"File '{fileName}' does not exists");
                }

                if (IsFileLocked(fileName))
                {
                    throw new InvocingAppException(
                            $"File '{fileName}' exists but cannot be accessed as it is used/locked by another application.\r\n" +
                            "Try logging out and logging in to close all applications that might be using the file.");
                }

                // Open a workbook in Excel
                Workbook = _excelApp.Workbooks.Open(
                    fileName, 
                    0,
                    readOnly, 
                    1,
                    password,
                    Missing /*""*/,
                    true,
                    Missing,
                    Missing,
                    false,
                    false,
                    Missing,
                    false,
                    false,
                    false);

                // So, once filename is set we know file is opened
                FileName = fileName;
                IsReadOnly = readOnly;

                _excelSheets = Workbook.Worksheets;

                Logger.Verb($"File '{fileName}' opened successfully");
            }
            catch (Exception e)
            {
                throw new InvocingAppException(
                        $"Excel file '{fileName}' cannot be opened. Error: '{e.Message}'",
                        e);
            }
        }

        public void CreteNewWorkbook()
        {
            Workbook = _excelApp.Workbooks.Add();
            _excelSheets = Workbook.Worksheets;
        }

        public _Worksheet CreateNewWorksheet(string name, bool addToTheEnd = false)
        {
            var worksheet = addToTheEnd
                ? (_Worksheet)_excelSheets.Add(After: _excelSheets[_excelSheets.Count])
                : (_Worksheet)_excelSheets.Add();
            worksheet.Name = name;
            return worksheet;
        }

        /// <summary>
        /// The following function will close the file without closing excel process
        /// </summary>
        public void CloseFile()
        {
            if (Workbook != null)
            {
                if (FileName != null)
                {
                    Logger.Verb($"Closing file '{FileName}'...");

                    Workbook.Close(false, FileName, false);

                    Logger.Verb($"File '{FileName}' closed");
                }

                FileName = null;
                _excelSheets = null;
                Workbook = null;
                Worksheet = null;
            }
        }

        public static void CreateEmpty(string fileName)
        {
            Logger.Verb($"Creating empty Excel file '{fileName}'");
            using (var excelApp = new ExcelApplication())
            {
                excelApp.CreteNewWorkbook();

                excelApp.SaveAs(fileName);
            }
        }

        public void Save()
        {
            SaveAs(FileName);
        }

        public void SaveAs(string path, string password = null)
        {
            if (File.Exists(path) && FileName != path && IsFileLocked(path))
            {
                throw new InvocingAppException($"Cannot save file '{path}' as it is locked by another app. Make sure it is not opened in the Excel.");
            }

            Logger.Verb($"Saving excel workbook '{path}'...");

            var directory = Path.GetDirectoryName(path);

            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            password = password?.Trim();
            Workbook.SaveAs(
                path,
                XlFileFormat.xlWorkbookNormal,
                password,
                Missing,
                Missing,
                Missing,
                XlSaveAsAccessMode.xlNoChange,
                Missing,
                Missing,
                Missing,
                Missing,
                Missing);

            Logger.Verb($"Workbook '{path}' saved successfully");
        }

        /// <summary>
        /// Return Excel Worksheet passed as a parameter
        /// Search for ATP worksheet, if found return TRUE
        /// </summary>
        /// <returns>bool</returns>
        public _Worksheet GetExcelWorksheet(string worksheetName)
        {
            if (Workbook == null)
            {
                throw new InvocingAppException("Internal error - excel workbook is not opened yet");
            }

            // Step through the worksheet collection and see if ATP sheet is available. If found return true;
            for (int i = 1; i <= _excelSheets.Count; i++)
            {
                Worksheet = (_Worksheet)_excelSheets.Item[i];
                if (Worksheet.Name.Equals(worksheetName))
                    return Worksheet;
            }

            throw new InvocingAppException(
                    $"Internal error - worksheet '{worksheetName}' is not found");
        }

        public bool IsWorksheetExists(string worksheetName)
        {
            if (Workbook == null)
            {
                throw new InvocingAppException("Internal error - excel worksheets are not opened/set yet");
            }

            // Step through the worksheet collection and see if ATP sheet is available. If found return true;
            for (int i = 1; i <= _excelSheets.Count; i++)
            {
                Worksheet = (_Worksheet)_excelSheets.Item[i];
                if (Worksheet.Name.Equals(worksheetName))
                    return true;
            }

            return false;
        }

        //TODO: currently it works with only single letter cells A1 ...
        public string[] GetUsedRangeForColumn(string startingCell)
        {
            var row = Worksheet.Range[startingCell].End[XlDirection.xlDown].Row;
            var workingRangeCells = Worksheet.Range[startingCell, startingCell.Substring(0, 1) + row];
            var array = (Array)workingRangeCells.Cells.Value2;
            var arrayS = myStringUtils.ConvertArrayInToStringArray(array);

            return arrayS;
        }

        public static int FindColumnNumber(string nameColumn, int limitRows, _Worksheet localWorkSheet)
        {
            var rangeToLook = localWorkSheet.Range["A1", "Z" + limitRows];

            var result = rangeToLook.Find(
                nameColumn,
                Missing.Value,
                XlFindLookIn.xlValues, /* LookIn */
                Missing.Value,
                XlSearchOrder.xlByRows,
                XlSearchDirection.xlNext,
                true /* MatchCase */);

            if (result == null)
            {
                throw new ColumnNotFoundException(
                    string.Format(
                        "Text '{0}' is not found in the first {1} rows",
                        nameColumn,
                        limitRows));
            }

            return result.Column;
        }

        /// <summary>
        /// Get the data of a Column from specified cell
        /// Return content of range from the selected range into a string
        /// </summary>
        /// <param name="cellName">Example, GetEntireColumnDataFromSpecifiedCell("E3") returns all data from E column from row 3 to the end</param>
        public string[] GetEntireColumnDataFromSpecifiedCell(string cellName)
        {
            int lastUsedRow = Worksheet.Cells.SpecialCells(XlCellType.xlCellTypeLastCell, Missing).Row + 2;
            var columnCells = Worksheet.Range[cellName, cellName.Substring(0, 1) + lastUsedRow];
            
            var array = (Array)columnCells.Cells.Value2;
            var arrayS = myStringUtils.ConvertArrayInToStringArray(array);

            return arrayS;
        }

        /// <summary>
        /// Get the data of a Column
        /// Return content of range from the selected range into a string
        /// </summary>
        /// <param name="cellName">Example, GetEntireColumnData("E1")</param>
        public string[] GetEntireColumnData(string cellName)
        {
            var workingRangeCells = Worksheet.Range[cellName];
            var columnCells = workingRangeCells.EntireColumn;

            var array = (Array)columnCells.Cells.Value2;
            var arrayS = myStringUtils.ConvertArrayInToStringArray(array);

            return arrayS;
        }

        public void CopyDataToNewSheet(ExcelApplication destinationFile, string sheetName)
        {
            var objWorkSheet = destinationFile.CreateNewWorksheet(sheetName, true);
            Worksheet = (_Worksheet)_excelSheets.Item[1];

            Range sourceRange = Worksheet.UsedRange;
            Range destinationRange = objWorkSheet.Range["A1"].Resize[sourceRange.Rows.Count, sourceRange.Columns.Count];
            destinationRange.Value = sourceRange.Value;
        }

        public bool CheckIfBlankColumn(string columnOrigin)
        {
            //GET the values FROM ORIGIN Excel sheet
            string[] valueString = GetEntireColumnData($"{columnOrigin}1");

            for (int row = 0; row < LimitBlanksRows; row++)
            {
                if (!string.IsNullOrEmpty(valueString[row]))
                    return false;
            }

            return true;
        }

        public bool CheckIfBlankRow(int rowNum)
        {
            //Cell which contains the value to check if it is NULL
            var rangeNullValues = Worksheet.Range[$"A{rowNum}", $"J{rowNum}"];

            for (int column = 1; column < LimitBlanksColumns + 1; column++)
            {
                if (rangeNullValues != null && ((object[,])rangeNullValues.Value2)[1, column] != null && 
                    ((object[,])rangeNullValues.Value2)[1, column].ToString().Length != 0)
                    return false;
            }

            return true;
        }

        public int CalculateStartRow(_Worksheet objWorkSheet)
        {
            object[,] usedRange = (object[,])objWorkSheet.UsedRange.Value2;
            
            if (usedRange == null)
                return 1;

            var rowCount = usedRange.GetLength(0);
            var columnCount = usedRange.GetLength(1);
            int cnt = rowCount;
            var isRowContainValues = false;
            while (cnt > 0 && !isRowContainValues)
            {
                for (int i = 1; i <= columnCount; i++)
                {
                    if (usedRange[cnt, i] != null && usedRange[cnt, i].ToString() != "")
                    {
                        isRowContainValues = true;
                        break;
                    }
                }

                cnt--;
            }

            return cnt + 1;
        }
    }
}