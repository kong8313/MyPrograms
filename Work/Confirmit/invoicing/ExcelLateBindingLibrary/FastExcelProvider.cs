using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace FastExcelLibrary
{
    public class FastExcelProvider
    {
        private const string FastExcelUsageErrorTemplate = "Can't load data from '{0}' file. Probably '{1}' sheet does not exist or AccessDatabaseEngine is not installed. You can find it in Prereqs folder or download it from https://www.microsoft.com/en-gb/download/confirmation.aspx?id=13255. Use x86 version if you have x86 Office installed or x64 version in other case.";

        private OleDbConnection ReturnConnection(string filePath)
        {
            return new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePath + "; Jet OLEDB:Engine Type=5;Extended Properties=\"Excel 12.0;HDR=NO;IMEX=1;\"");
        }

        public DataTable GetExcelData(string filePath, string sheetName)
        {
            if (!sheetName.EndsWith("$"))
            {
                sheetName += "$";
            }

            DataTable sheetData = new DataTable();
            try
            {
                using (OleDbConnection conn = ReturnConnection(filePath))
                {
                    conn.Open();

                    OleDbDataAdapter sheetAdapter = new OleDbDataAdapter($"select * from [{sheetName}]", conn);
                    sheetAdapter.Fill(sheetData);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(string.Format(FastExcelUsageErrorTemplate, filePath, sheetName.TrimEnd('$')), ex);
            }

            return sheetData;
        }

        public List<string> GetAllSheets(string filePath)
        {
            var result = new List<string>();
            using (OleDbConnection conn = ReturnConnection(filePath))
            {
                conn.Open();

                var dataTable = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                
                foreach (DataRow row in dataTable.Rows)
                {
                    result.Add(row["TABLE_NAME"].ToString());
                }
            }

            return result;
        }     
    }
}
