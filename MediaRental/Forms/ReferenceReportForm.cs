using MediaRental.Reports;
using MediaRental.Repositories;

namespace MediaRental.Forms;

public partial class ReferenceReportForm : Form
{
    private readonly ReferenceReport _report = null!;

    public ReferenceReportForm()
    {
        InitializeComponent();
    }

    public ReferenceReportForm(ReferenceReport report) : this()
    {
        _report = report ?? throw new ArgumentNullException(nameof(report));

    }

    private void ButtonSave_Click(object? sender, EventArgs e) => FormTools.Try(this, () =>
    {
        if (!checkClients.Checked && !checkConsultants.Checked && !checkProducts.Checked)
            throw new InvalidOperationException("Выберите хотя бы один справочник.");
        using var dialog = new SaveFileDialog
        {
            Filter = "Word (*.docx)|*.docx",
            DefaultExt = "docx",
            AddExtension = true,
            FileName = "ReferenceReport_" + DateTime.Today.ToString("yyyyMMdd") + ".docx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        _report.Save(dialog.FileName, checkClients.Checked, checkConsultants.Checked, checkProducts.Checked);
        MessageBox.Show(this, "Отчёт сохранён.", "Отчёты", MessageBoxButtons.OK, MessageBoxIcon.Information);
    });
}
