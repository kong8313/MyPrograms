using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace InvoicingTransactions.Code
{
    public class myStringUtils
    {
        public static bool IsEmailIgnored(string email)
        {
            return email.Trim(' ').Equals("ignore", StringComparison.OrdinalIgnoreCase);
        }

        public static List<string> GetMonthNames(string sourcePath, string year)
        {
            var di = new DirectoryInfo(Path.Combine(sourcePath, year));
            if (di.Exists)
            {
                return di.EnumerateDirectories().Select(x => x.Name).ToList();
            }

            return new List<string>();
        }

        public static List<string> GetYears(string sourcePath)
        {
            if (!string.IsNullOrWhiteSpace(sourcePath))
            {
                var di = new DirectoryInfo(sourcePath);
                if (di.Exists)
                {
                    return di.EnumerateDirectories().Select(x => x.Name)
                        .Where(name => name.All(char.IsDigit)).ToList();

                }
            }

            return new List<string>();
        }

        private static readonly Dictionary<int, string> ExcelColumnsCache = new Dictionary<int, string>();

        public static string GetExcelColumnName(int count)
        {
            if (ExcelColumnsCache.ContainsKey(count) == false)
            {
                string colName = string.Empty;

                if (count <= 26)
                    colName += (char)('A' + (count - 1) % 26);
                else
                {
                    colName += (char)('A' + (count / 26 - 1));
                    colName += (char)('A' + (count - 1) % 26);
                }

                ExcelColumnsCache.Add(count, colName);
            }

            return ExcelColumnsCache[count];
        }

        public static string GetLetters(string cell)
        {
            return string.Join("", cell.Where(char.IsLetter).ToArray());
        }

        public static string GetDigits(string cell)
        {
            return string.Join("", cell.Where(char.IsDigit).ToArray());
        }

        /// <summary>
        /// Convert System.Array into string[]
        /// </summary>
        /// <param name="values">Values from range object</param>
        /// <returns>String[]</returns>
        public static string[] ConvertArrayInToStringArray(Array values)
        {
            if (values == null)
            {
                return Array.Empty<string>();
            }

            string[] valueString = new string[values.Length];
            int index = 0;

            for (int rowCounter = values.GetLowerBound(0); rowCounter <= values.GetUpperBound(0); rowCounter++)
            {
                for (int colCounter = values.GetLowerBound(1); colCounter <= values.GetUpperBound(1); colCounter++)
                {
                    //Write the next value into the string.
                    if (values.GetValue(rowCounter, colCounter) != null)
                    {
                        valueString[index] = values.GetValue(rowCounter, colCounter).ToString();
                    }
                    index++;
                }
            }

            return valueString;
        }

        /// <summary>
        /// Convert System.Array into string[,]
        /// </summary>
        /// <param name="values">Values from range object</param>
        /// <returns>String[]</returns>
        public static string[,] ConvertArrayInToArrayOfStrings(Array values)
        {
            string[,] result = new string[values.GetUpperBound(0) - values.GetLowerBound(0) + 1, values.GetUpperBound(1) - values.GetLowerBound(1) + 1];
            int rowIndex = 0;
            int columnIndex = 0;

            for (int rowCounter = values.GetLowerBound(0); rowCounter <= values.GetUpperBound(0); rowCounter++)
            {
                for (int colCounter = values.GetLowerBound(1); colCounter <= values.GetUpperBound(1); colCounter++)
                {
                    //Write the next value into the string.
                    if (values.GetValue(rowCounter, colCounter) != null)
                    {
                        result[rowIndex, columnIndex] = values.GetValue(rowCounter, colCounter).ToString();
                    }
                    columnIndex++;
                }
                rowIndex++;
                columnIndex = 0;
            }

            return result;
        }

        public static object[,] ConvertListWithArraysInTo2DArray(List<object[]> list)
        {
            int rows = list.Count;
            int cols = list[0].Length;

            var array2D = new object[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    array2D[i, j] = list[i][j];
                }
            }

            return array2D;
        }

        public static string RemoveExtraSymbolsFromMonth(string monthWithDigits)
        {
            var arr = monthWithDigits.Where(char.IsLetter).ToArray();
            return new string(arr);
        }

        /// <summary>
        /// Will transform the string value into Double.
        /// We use the Norwegian culture because Catherine sometimes enters the Unit Price with "," or with "."
        /// </summary>
        /// <param name="value">String value</param>
        /// <returns>Double value</returns>
        public static double TransformUnitCharge(string value)
        {
            const NumberStyles style = NumberStyles.Number | NumberStyles.AllowCurrencySymbol;
            CultureInfo culture = CultureInfo.CreateSpecificCulture("nb-NO");

            if (double.TryParse(value, style, culture, out var localUnitCharge))
                return localUnitCharge;

            if (double.TryParse(value.Replace(".", ","), style, culture, out localUnitCharge))
                return localUnitCharge;

            return 0;
        }
    }
}
