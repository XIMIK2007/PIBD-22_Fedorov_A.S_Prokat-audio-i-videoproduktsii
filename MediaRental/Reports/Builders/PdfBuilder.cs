using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace MediaRental.Reports.Builders;

public sealed class PdfBuilder
{
    private readonly Document _document = new();
    private readonly Section _section;

    public PdfBuilder()
    {
        _document.Styles["Normal"]!.Font.Name = "Arial";
        _document.Styles["Normal"]!.Font.Size = 11;
        _section = _document.AddSection();
    }

    public PdfBuilder AddTitle(string text)
    {
        var paragraph = _section.AddParagraph(text);
        paragraph.Format.Font.Bold = true;
        paragraph.Format.Font.Size = 16;
        paragraph.Format.SpaceAfter = 12;
        return this;
    }

    public PdfBuilder AddText(string text)
    {
        _section.AddParagraph(text).Format.SpaceAfter = 8;
        return this;
    }

    public PdfBuilder AddPieChart(string[] labels, double[] values)
    {
        if (labels.Length != values.Length || values.Any(x => !double.IsFinite(x) || x < 0))
            throw new ArgumentException("Проверьте данные диаграммы.");
        if (values.Length == 0 || values.Sum() == 0)
            return AddText("За выбранную дату выдач нет.");
        var chart = _section.AddChart(ChartType.Pie2D);
        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(11);
        chart.BottomArea.AddLegend();
        chart.XValues.AddXSeries().Add(labels);
        chart.SeriesCollection.AddSeries().Add(values);
        return this;
    }

    public void Save(string path)
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(path);
    }
}
