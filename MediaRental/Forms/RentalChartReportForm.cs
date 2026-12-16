using MediaRental.Reports;
using MediaRental.Repositories;

namespace MediaRental.Forms;

public partial class RentalChartReportForm : Form
{
    private readonly RentalChartReport _report = null!;

    public RentalChartReportForm()
    {
        InitializeComponent();
    }

    public RentalChartReportForm(RentalChartReport report) : this()
    {
        _report = report ?? throw new ArgumentNullException(nameof(report));

    }

    private void ButtonSave_Click(object? sender, EventArgs e) => FormTools.Try(this, () =>
    {

        using var dialog = new SaveFileDialog
        {
            Filter = "PDF (*.pdf)|*.pdf",
            DefaultExt = "pdf",
            AddExtension = true,
            FileName = "RentalChartReport_" + DateTime.Today.ToString("yyyyMMdd") + ".pdf"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        _report.Save(dialog.FileName, dateReport.Value.Date);
        MessageBox.Show(this, "Отчёт сохранён.", "Отчёты", MessageBoxButtons.OK, MessageBoxIcon.Information);
    });
}
