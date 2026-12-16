using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace MediaRental.Reports.Builders;

public sealed class ExcelBuilder
{
    private readonly SheetData _data = new();
    private int _columns = 1;

    public ExcelBuilder AddTitle(string text)
    {
        _data.Append(new Row(CreateCell(text, 1)));
        return this;
    }

    public ExcelBuilder AddText(string text)
    {
        _data.Append(new Row(CreateCell(text, 0)));
        return this;
    }

    public ExcelBuilder AddTable(string[] headers, IEnumerable<object?[]> rows, object?[] totals)
    {
        var values = rows.ToList();
        if (headers.Length == 0 || headers.Length > 26 || totals.Length != headers.Length ||
            values.Any(row => row.Length != headers.Length))
            throw new ArgumentException("Количество ячеек должно совпадать с количеством колонок.");
        _columns = headers.Length;
        _data.Append(new Row(headers.Select(x => CreateCell(x, 2))));
        foreach (var row in values)
            _data.Append(new Row(row.Select(x => CreateCell(x, 3))));
        _data.Append(new Row(totals.Select(x => CreateCell(x, 2))));
        return this;
    }

    private static Cell CreateCell(object? value, uint style)
    {
        var cell = new Cell { StyleIndex = style };
        if (value is DateTime date)
        {
            cell.CellValue = new CellValue(date.ToOADate().ToString(CultureInfo.InvariantCulture));
            cell.StyleIndex = 4;
        }
        else if (value is int or long or decimal or double)
        {
            cell.CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture)!);
            if (value is decimal && style == 3)
                cell.StyleIndex = 5;
        }
        else
        {
            cell.DataType = CellValues.InlineString;
            cell.InlineString = new InlineString(new Text(value?.ToString() ?? "") { Space = SpaceProcessingModeValues.Preserve });
        }
        return cell;
    }

    public void Save(string path)
    {
        using var document = SpreadsheetDocument.Create(path, SpreadsheetDocumentType.Workbook);
        var workbook = document.AddWorkbookPart();
        workbook.Workbook = new Workbook();
        var styles = workbook.AddNewPart<WorkbookStylesPart>();
        styles.Stylesheet = new Stylesheet(
            new Fonts(
                new Font(new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
                new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Arial" })),
            new Fills(new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 })),
            new Borders(new Border(), new Border(
                new LeftBorder { Style = BorderStyleValues.Thin }, new RightBorder { Style = BorderStyleValues.Thin },
                new TopBorder { Style = BorderStyleValues.Thin }, new BottomBorder { Style = BorderStyleValues.Thin }, new DiagonalBorder())),
            new CellStyleFormats(new CellFormat()),
            new CellFormats(
                new CellFormat(),
                new CellFormat { FontId = 1, ApplyFont = true },
                new CellFormat(new Alignment { WrapText = true, Vertical = VerticalAlignmentValues.Center }) { FontId = 1, BorderId = 1, ApplyFont = true, ApplyBorder = true, ApplyAlignment = true },
                new CellFormat(new Alignment { WrapText = true, Vertical = VerticalAlignmentValues.Center }) { BorderId = 1, ApplyBorder = true, ApplyAlignment = true },
                new CellFormat { NumberFormatId = 14, BorderId = 1, ApplyNumberFormat = true, ApplyBorder = true },
                new CellFormat { NumberFormatId = 4, BorderId = 1, ApplyNumberFormat = true, ApplyBorder = true }));
        var sheet = workbook.AddNewPart<WorksheetPart>();
        var columns = new Columns(Enumerable.Range(1, _columns).Select(i =>
            new Column { Min = (uint)i, Max = (uint)i, Width = i == 3 ? 32 : 20, CustomWidth = true }));
        sheet.Worksheet = new Worksheet(columns, (SheetData)_data.CloneNode(true));
        workbook.Workbook.Append(new Sheets(new Sheet { Id = workbook.GetIdOfPart(sheet), SheetId = 1, Name = "Операции" }));
        workbook.Workbook.Save();
    }
}
