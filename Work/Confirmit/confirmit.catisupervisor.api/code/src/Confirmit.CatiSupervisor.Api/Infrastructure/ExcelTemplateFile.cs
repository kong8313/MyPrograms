using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Confirmit.CatiSupervisor.Api.Infrastructure;

public class ExcelTemplateFile : IDisposable
{
    private const string TemplateFilesNamespace = "Confirmit.CatiSupervisor.Api.Resources";

    private MemoryStream _fileStream;
    private SpreadsheetDocument _document;
    private int _currentSheetIndex;
    private WorksheetPart _worksheetPart;
    private SheetData _sheetData;
    private Dictionary<string, Cell> _templateCells;
    private MergeCells _mergeCells;

    public async Task Init(string templateFileName)
    {
        await InitFileFromTemplate(templateFileName);

        _document = SpreadsheetDocument.Open(_fileStream, true);

        SetFirstSheet();
        InitTemplateCells();
    }
    

    public string AddSheet(string sheetName)
    {
        var defaultWorksheet = _document.WorkbookPart.WorksheetParts.First().Worksheet;
        var defaultChildElements = defaultWorksheet.ChildElements.Select(x => x.CloneNode(true));
        
        var newWorksheetPart = _document.WorkbookPart.AddNewPart<WorksheetPart>();
        newWorksheetPart.Worksheet = new Worksheet(defaultChildElements);
        var worksheetPartId = _document.WorkbookPart.GetIdOfPart(newWorksheetPart);
        
        var sheets = _document.WorkbookPart.Workbook.GetFirstChild<Sheets>();
        uint sheetId = sheets.Elements<Sheet>().Select(s => s.SheetId?.Value).Max().Value + 1;
        var newSheet = new Sheet() { Id = worksheetPartId, SheetId = sheetId, Name = sheetName };
        sheets.Append(newSheet);

        return worksheetPartId;
    }

    public void SetFirstSheet()
    {
        _currentSheetIndex = 0;
    }
    
    public void SetNexSheet()
    {
        _currentSheetIndex++;
    }

    public void DeleteFirstSheet()
    {
        Sheets sheets = _document.WorkbookPart.Workbook.GetFirstChild<Sheets>();
        var firstSheet = sheets.GetFirstChild<Sheet>();
        sheets.RemoveChild(firstSheet);
        
        var firstWorksheetPart = _document.WorkbookPart.WorksheetParts.First();
        _document.WorkbookPart.DeletePart(firstWorksheetPart);
    }

    public void SetTemplateValue(CellData cellData)
    {
        if (_templateCells.TryGetValue(cellData.Name, out var cell))
        {
            cell.CellValue = new CellValue(cellData.Value);
            cell.DataType = cellData.Type;
        }
    }

    public void SetColumnWidth(int columnIndex, int width)
    {
        var columns = _worksheetPart.Worksheet.GetFirstChild<Columns>();

        var column = new Column() {
            CustomWidth = true,
            Width = width,
            Min = new UInt32Value(Convert.ToUInt32(columnIndex)),
            Max = new UInt32Value(Convert.ToUInt32(columnIndex))
        };

        columns.Append(column);
    }

    public void AddTemplateRow(IEnumerable<CellData> data, int rowIndex)
    {
        var cells = new List<Cell>();
        foreach (var cellData in data)
        {
            if (_templateCells.TryGetValue(cellData.Name, out var cell))
            {
                cells.Add(new Cell() {
                    DataType = cellData.Type,
                    CellValue = new CellValue(cellData.Value),
                    StyleIndex = cell.StyleIndex,
                    CellReference = GetCellReferenceWithUpdatedRow(cell, rowIndex)
                });
            }
        }

        var row = new Row(cells.OrderBy(x => GetColumnIndexByReference(x.CellReference.Value)));
        _sheetData.InsertAt(row, rowIndex - 1);
    }

    public int? GetRowIndexOfTemplateCell(string cellName)
    {
        if (_templateCells.TryGetValue(cellName, out var cell))
        {
            var indexOfFirstDigit = cell.CellReference.Value.IndexOfAny("0123456789".ToCharArray());
            var rowIndex = cell.CellReference.Value.Substring(indexOfFirstDigit);

            return int.Parse(rowIndex);
        }

        return null;
    }

    public int? GetColumnIndexOfTemplateCell(string cellName)
    {
        if (_templateCells.TryGetValue(cellName, out var cell))
        {
            return GetColumnIndexByReference(cell.CellReference.Value);
        }

        return null;
    }

    public void SaveMergedCells()
    {
        if (_mergeCells.ChildElements.Count > 0)
            _worksheetPart.Worksheet.InsertAfter(_mergeCells, _sheetData);
    }

    public MemoryStream GetFileStream()
    {
        _document.Save();
        return _fileStream;
    }

    public void Dispose()
    {
        _document?.Dispose();
    }

    public void RemoveRow(int rowIndex)
    {
        var row = _sheetData.Descendants<Row>().ToArray()[rowIndex - 1];
        _sheetData.RemoveChild(row);
    }

    public void RemoveColumns(int deletionStartIndex)
    {
        foreach (var row in _sheetData.Descendants<Row>())
        {
            var cellsToRemove = row.Descendants<Cell>().ToArray().Skip(deletionStartIndex);
            foreach (var cell in cellsToRemove)
                cell.Remove();
        }
    }

    public void MergeCells(int rowIndex, int firstCellIndex, int lastCellIndex)
    {
        var firstCell = GetCellReferenceByIndexes(rowIndex, firstCellIndex);
        var lastCell = GetCellReferenceByIndexes(rowIndex, lastCellIndex);
        _mergeCells.Append(new MergeCell() { Reference = new StringValue($"{firstCell}:{lastCell}") });
    }

    public void InitTemplateCells()
    {
        _worksheetPart = _document.WorkbookPart.WorksheetParts.ToArray()[_currentSheetIndex];
        _sheetData = _worksheetPart.Worksheet.GetFirstChild<SheetData>();
        _mergeCells = new MergeCells();
        
        var sharedStringTable = _document.WorkbookPart.GetPartsOfType<SharedStringTablePart>().First().SharedStringTable;
        var cells = _sheetData.Descendants<Cell>();

        _templateCells = new Dictionary<string, Cell>();
        foreach (var cell in cells)
        {
            if (cell.DataType == null)
                continue;

            string value = "";
            if (cell.DataType == CellValues.SharedString)
            {
                var ssid = int.Parse(cell.CellValue.Text);
                value = sharedStringTable.ChildElements[ssid].InnerText;
            }
            else
            {
                value = cell.CellValue.Text;
            }

            if (value.StartsWith("<") && value.EndsWith(">"))
            {
                _templateCells[value] = cell;
            }
        }
    }
    
    private async Task InitFileFromTemplate(string templateFileName)
    {
        var resourceName = $"{TemplateFilesNamespace}.{templateFileName}";
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resourceName))
        {
            _fileStream = new MemoryStream();
            await stream.CopyToAsync(_fileStream);
        }
    }
    
    public void RecalculateRowIndexes()
    {
        var rows = _sheetData.Descendants<Row>().ToArray();
        for (var i = 0; i < rows.Length; i++)
        {
            rows[i].RowIndex = (uint)i + 1;
            var cells = rows[i].Descendants<Cell>();
            foreach (var cell in cells)
            {
                cell.CellReference = GetCellReferenceWithUpdatedRow(cell, i + 1);
            }
        }
    }

    private string GetCellReferenceWithUpdatedRow(Cell cell, int newRowId)
    {
        var indexOfFirstDigit = cell.CellReference.Value.IndexOfAny("0123456789".ToCharArray());
        return cell.CellReference.Value.Substring(0, indexOfFirstDigit) + newRowId.ToString();
    }

    private string GetCellReferenceByIndexes(int rowIndex, int columnIndex)
    {
        var columnName = GetColumnNameByIndex(columnIndex);
        return columnName + rowIndex;
    }

    private string GetColumnNameByIndex(int columnIndex)
    {
        var columnName = new StringBuilder();
        do
        {
            columnIndex--;
            var index = columnIndex % 26;
            columnIndex -= index;
            columnIndex /= 26;
            columnName.Append((char)('A' + index));
        } while (columnIndex != 0);

        return new string(columnName.ToString().Reverse().ToArray());
    }

    private int GetColumnIndexByReference(string cellReference)
    {
        var indexOfFirstDigit = cellReference.IndexOfAny("0123456789".ToCharArray());
        var columnName = cellReference.Substring(0, indexOfFirstDigit);

        return GetColumnIndexByName(columnName);
    }

    private int GetColumnIndexByName(string columnName)
    {
        var index = 0;
        var charArray = columnName.ToCharArray();
        for (int i = 0; i < charArray.Length; i++)
        {
            index *= 26;
            index += (charArray[i] - 'A' + 1);
        }

        return index;
    }
}

public class CellData
{
    public string Name { get; set; }
    public string Value { get; set; }
    public CellValues Type { get; set; }
}