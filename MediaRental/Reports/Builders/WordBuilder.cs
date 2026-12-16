using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace MediaRental.Reports.Builders;

public sealed class WordBuilder
{
    private readonly Body _body = new();

    public WordBuilder AddTitle(string text)
    {
        _body.Append(new Paragraph(new Run(new RunProperties(new Bold(), new FontSize { Val = "28" }), new Text(text))));
        return this;
    }

    public WordBuilder AddText(string text)
    {
        _body.Append(new Paragraph(new Run(new Text(text))));
        return this;
    }

    public WordBuilder AddTable(string[] headers, IEnumerable<string[]> rows, int[] widths)
    {
        if (headers.Length == 0 || widths.Length != headers.Length || widths.Any(x => x <= 0))
            throw new ArgumentException("Проверьте заголовки и ширины колонок.");
        var data = rows.ToList();
        if (data.Any(x => x.Length != headers.Length))
            throw new ArgumentException("Количество ячеек не совпадает с количеством колонок.");

        var table = new Table();
        table.Append(new TableProperties(
            new TableWidth { Type = TableWidthUnitValues.Dxa, Width = widths.Sum().ToString() },
            new TableBorders(
                new TopBorder { Val = BorderValues.Single, Size = 4 },
                new LeftBorder { Val = BorderValues.Single, Size = 4 },
                new BottomBorder { Val = BorderValues.Single, Size = 4 },
                new RightBorder { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 }),
            new TableLayout { Type = TableLayoutValues.Fixed }));
        table.Append(new TableGrid(widths.Select(x => new GridColumn { Width = x.ToString() })));
        var allRows = new[] { headers }.Concat(data).ToList();
        table.Append(CreateRow(allRows.First(), widths, true));
        foreach (var row in allRows.Skip(1))
            table.Append(CreateRow(row, widths, false));
        _body.Append(table, new Paragraph());
        return this;
    }

    private static TableRow CreateRow(string[] values, int[] widths, bool header)
    {
        var row = new TableRow();
        if (header)
            row.Append(new TableRowProperties(new TableHeader()));
        row.Append(values.Select((text, index) =>
        {
            var run = new Run(new RunProperties(new RunFonts { Ascii = "Arial", HighAnsi = "Arial" },
                new FontSize { Val = "20" }), new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            if (header)
                run.RunProperties!.Bold = new Bold();
            return new TableCell(
                new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = widths[index].ToString() }),
                new Paragraph(run));
        }));
        return row;
    }

    public void Save(string path)
    {
        using var document = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document);
        var main = document.AddMainDocumentPart();
        main.Document = new Document((Body)_body.CloneNode(true));
        main.Document.Body!.Append(new SectionProperties(
            new PageSize { Width = 11906, Height = 16838 },
            new PageMargin { Top = 1134, Bottom = 1134, Left = 1134, Right = 1134 }));
        main.Document.Save();
    }
}
