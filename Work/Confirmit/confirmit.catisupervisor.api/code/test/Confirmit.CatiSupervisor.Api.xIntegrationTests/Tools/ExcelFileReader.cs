using System.IO;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;

public static class ExcelFileReader
{
    public static string[][] Read(Stream fileStream, int sheetIndex = 0)
    {
        using var document = SpreadsheetDocument.Open(fileStream, false);
        var sheetData = document.WorkbookPart.WorksheetParts.ToArray()[sheetIndex].Worksheet.GetFirstChild<SheetData>();
        var sharedStringTable = document.WorkbookPart.GetPartsOfType<SharedStringTablePart>().First().SharedStringTable;
        var rows = sheetData.Descendants<Row>();

        return rows.Select(row => GetRowData(row, sharedStringTable)).ToArray();
    }

    private static string[] GetRowData(Row row, SharedStringTable sharedStringTable)
    {
        var cells = row.Descendants<Cell>();
        return cells.Select(cell => GetCellData(cell, sharedStringTable)).ToArray();
    }

    private static string GetCellData(Cell cell, SharedStringTable sharedStringTable)
    {
        if (cell.DataType != null && cell.DataType == CellValues.SharedString)
        {
            var ssid = int.Parse(cell.CellValue.Text);
            return sharedStringTable.ChildElements[ssid].InnerText;
        }

        return cell.CellValue?.Text;
    }
}