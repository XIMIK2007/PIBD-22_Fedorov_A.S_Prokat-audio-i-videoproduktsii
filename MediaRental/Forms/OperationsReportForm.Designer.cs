namespace MediaRental.Forms;

partial class OperationsReportForm
{
    private ComboBox comboConsultant;
    private DateTimePicker dateStart;
    private DateTimePicker dateEnd;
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
        comboConsultant = new ComboBox { Name = "comboConsultant", DropDownStyle = ComboBoxStyle.DropDownList, Width = 340, DisplayMember = "FullName", ValueMember = "Id" };
        dateStart = new DateTimePicker { Name = "dateStart", Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddDays(-30) };
        dateEnd = new DateTimePicker { Name = "dateEnd", Format = DateTimePickerFormat.Short, Value = DateTime.Today };
        layout.Controls.Add(new Label { Text = "Продавец-консультант", AutoSize = true });
        layout.Controls.Add(comboConsultant);
        layout.Controls.Add(new Label { Text = "Начало периода", AutoSize = true });
        layout.Controls.Add(dateStart);
        layout.Controls.Add(new Label { Text = "Окончание периода", AutoSize = true });
        layout.Controls.Add(dateEnd);
        buttonSave = new Button { Name = "buttonSave", Text = "Сохранить отчёт", AutoSize = true, Margin = new Padding(3, 18, 3, 3) };
        buttonSave.Click += ButtonSave_Click;
        layout.Controls.Add(buttonSave);
        Controls.Add(layout);
        Name = "OperationsReportForm";
        Text = "Операции консультанта";
        ClientSize = new Size(440, 340);
        MinimumSize = new Size(440, 340);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
    }
}
