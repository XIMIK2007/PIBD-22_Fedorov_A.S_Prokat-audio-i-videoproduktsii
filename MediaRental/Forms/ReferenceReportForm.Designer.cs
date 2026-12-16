namespace MediaRental.Forms;

partial class ReferenceReportForm
{
    private CheckBox checkClients;
    private CheckBox checkConsultants;
    private CheckBox checkProducts;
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
        checkClients = new CheckBox { Name = "checkClients", Text = "Клиенты", Checked = true, AutoSize = true };
        checkConsultants = new CheckBox { Name = "checkConsultants", Text = "Продавцы-консультанты", Checked = true, AutoSize = true };
        checkProducts = new CheckBox { Name = "checkProducts", Text = "Продукция", Checked = true, AutoSize = true };
        layout.Controls.Add(checkClients);
        layout.Controls.Add(checkConsultants);
        layout.Controls.Add(checkProducts);
        buttonSave = new Button { Name = "buttonSave", Text = "Сохранить отчёт", AutoSize = true, Margin = new Padding(3, 18, 3, 3) };
        buttonSave.Click += ButtonSave_Click;
        layout.Controls.Add(buttonSave);
        Controls.Add(layout);
        Name = "ReferenceReportForm";
        Text = "Выбор справочников";
        ClientSize = new Size(440, 340);
        MinimumSize = new Size(440, 340);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
    }
}
