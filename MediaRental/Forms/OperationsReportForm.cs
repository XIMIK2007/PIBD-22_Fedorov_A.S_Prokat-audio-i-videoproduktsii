using MediaRental.Reports;
using MediaRental.Repositories;

namespace MediaRental.Forms;

public partial class OperationsReportForm : Form
{
    private readonly OperationsReport _report = null!;

    public OperationsReportForm()
    {
        InitializeComponent();
    }

    public OperationsReportForm(OperationsReport report, IConsultantRepository consultants) : this()
    {
        _report = report ?? throw new ArgumentNullException(nameof(report));
        comboConsultant.DataSource = consultants.ReadConsultants().ToList();
    }

    private void ButtonSave_Click(object? sender, EventArgs e) => FormTools.Try(this, () =>
    {
        if (comboConsultant.SelectedItem is not MediaRental.Entities.Consultant consultant)
            throw new InvalidOperationException("Выберите консультанта.");
        if (dateStart.Value.Date > dateEnd.Value.Date)
            throw new InvalidOperationException("Начало периода не может быть позже окончания.");
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            AddExtension = true,
            FileName = "OperationsReport_" + DateTime.Today.ToString("yyyyMMdd") + ".xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        _report.Save(dialog.FileName, consultant.Id, dateStart.Value.Date, dateEnd.Value.Date);
        MessageBox.Show(this, "Отчёт сохранён.", "Отчёты", MessageBoxButtons.OK, MessageBoxIcon.Information);
    });
}
