using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using FastExcelLibrary;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace InvoicesGeneration.Test
{
    [TestClass]
    public class OldNewComparisonTest
    {
        //
        // INFORMATION FOR THIS TEST
        // This test is prepared to test that new version of app produces the same results as the previous one (usually results are Invoices and Pivot folders)
        // I suppose to run this test manually after big changes in code
        // Before you rut it you must prepare two folders with result of work of and old app and a new app
        // The test compares all data in all xml files from these folders
        // Comment 'Ignore' mark, change paths to these folders and run the test. Good luck! 
        // 

        private StringBuilder _errors;
        private FastExcelProvider _provider;

        [TestInitialize, Ignore]
        public void TestInitialize()
        {
            _errors = new StringBuilder();
            _provider = new FastExcelProvider();
        }

        private void AddError(string message)
        {
            _errors.AppendLine(message);
        }

        [TestMethod]
        [Ignore]
        public void NewAndOldResultsAreTheSame()
        {
            string pathToOldResults = @"c:\Dev\invoicing\Test_RealData\CompareTest\OldResults";
            string pathToNewResults = @"c:\Dev\invoicing\Test_RealData\CompareTest\NewResults";

            ProcessFolder(pathToOldResults, pathToNewResults);

            if (_errors.Length > 0)
            {
                Assert.Fail(_errors.ToString());
            }
        }

        private void ProcessFolder(string pathToOldResults, string pathToNewResults)
        {
            var oldDirInfo = new DirectoryInfo(pathToOldResults);
            var oldFileInfos = oldDirInfo.GetFiles();
            foreach (FileInfo oldFileInfo in oldFileInfos)
            {
                var newFilePath = Path.Combine(pathToNewResults, oldFileInfo.Name);
                if (!File.Exists(newFilePath))
                {
                    AddError($"Old results contain '{oldFileInfo.FullName}' file but new rusults doesn't contain '{newFilePath}' file");
                }
                else
                {
                    CompareXls(oldFileInfo.FullName, newFilePath);
                }
            }

            var newDirInfo = new DirectoryInfo(pathToNewResults);
            foreach (FileInfo newFileInfo in newDirInfo.GetFiles())
            {
                var oldFilePath = Path.Combine(pathToOldResults, newFileInfo.Name);
                if (oldFileInfos.All(x => x.FullName != oldFilePath))
                {
                    AddError($"New results contain '{newFileInfo.FullName}' file but old rusults doesn't contain '{oldFilePath}' file");
                }
            }
            
            foreach (DirectoryInfo subDirInfo in oldDirInfo.GetDirectories())
            {
                ProcessFolder(subDirInfo.FullName, Path.Combine(pathToNewResults, subDirInfo.Name));
            }
        }

        private void CompareXls(string oldXlsFilePath, string newXlsFilePath)
        {
            List<string> oldSheets = _provider.GetAllSheets(oldXlsFilePath);
            List<string> newSheets = _provider.GetAllSheets(newXlsFilePath);

            foreach (string oldSheetName in oldSheets)
            {
                if (newSheets.Contains(oldSheetName))
                {
                    DataTable oldData = _provider.GetExcelData(oldXlsFilePath, oldSheetName);
                    DataTable newData = _provider.GetExcelData(newXlsFilePath, oldSheetName);

                    CompareTables(oldData, newData, $"Data from '{oldSheetName}' sheet from '{oldXlsFilePath}' and '{newXlsFilePath}' files are different");
                }
                else
                {
                    AddError($"'{oldXlsFilePath}' file contains '{oldSheetName}' sheet but '{newXlsFilePath}' file doesn't");
                }
            }

            foreach (string newSheetName in newSheets)
            {
                if (!oldSheets.Contains(newSheetName))
                {
                    AddError($"'{newXlsFilePath}' file contains '{newSheetName}' sheet but '{oldXlsFilePath}' file doesn't");
                }
            }
        }

        private void CompareTables(DataTable oldData, DataTable newData, string errorMessage)
        {
            if (oldData.Rows.Count != newData.Rows.Count)
            {
                AddError(errorMessage);
                return;
            }

            for (int i = 0; i < oldData.Rows.Count; i++)
            {
                var oldRow = oldData.Rows[i];
                var newRow = newData.Rows[i];
                if (oldRow.ItemArray.Length != newRow.ItemArray.Length)
                {
                    AddError(errorMessage);
                    return;
                }

                for (int j = 0; j < oldRow.ItemArray.Length; j++)
                {
                    if (oldRow.ItemArray[j].ToString() != newRow.ItemArray[j].ToString())
                    {
                        AddError(errorMessage);
                        return;
                    }
                }
            }
        }
    }
}
