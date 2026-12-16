namespace MediaRental.Forms;

partial class RentalChartReportForm
{
    private DateTimePicker dateReport;
    private Button buttonSave;
    private FlowLayoutPanel layout;

    private void InitializeComponent()
    {
        layout = new FlowLayoutPanel
        {
            Name = "layout",
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(20),
            AutoScroll = true
        };
        dateReport = new DateTimePicker { Name = "dateReport", Format = DateTimePickerFormat.Short };
        layout.Controls.Add(new Label { Text = "Дата выдачи", AutoSize = true });
        layout.Controls.Add(dateReport);
        buttonSave = new Button { Name = "buttonSave", Text = "Сохранить отчёт", AutoSize = true, Margin = new Padding(3, 18, 3, 3) };
        buttonSave.Click += ButtonSave_Click;
        layout.Controls.Add(buttonSave);
        Controls.Add(layout);
        Name = "RentalChartReportForm";
        Text = "Диаграмма выдачи дисков";
        ClientSize = new Size(440, 340);
        MinimumSize = new Size(440, 340);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
    }
}
