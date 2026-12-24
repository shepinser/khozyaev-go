#nullable enable
namespace KhozyaevGo;
partial class PersonForm {
    private System.ComponentModel.IContainer? components = null;
    private Label lblperson = null!;
    private TextBox person = null!;
    private Label lblphone = null!;
    private TextBox phone = null!;
    private Button save = null!;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose();base.Dispose(disposing); }
    private void InitializeComponent() {
        lblperson = new Label();
        person = new TextBox();
        lblphone = new Label();
        phone = new TextBox();
        save = new Button();
        SuspendLayout();
        lblperson.Name = "lblperson";
        lblperson.Location = new Point(14, 20);
        lblperson.Size = new Size(148, 24);
        lblperson.Text = "Имя и фамилия";
        person.Name = "person";
        person.Location = new Point(164, 17);
        person.Size = new Size(288, 25);
        person.MaxLength = 60;
        lblphone.Name = "lblphone";
        lblphone.Location = new Point(14, 61);
        lblphone.Size = new Size(148, 24);
        lblphone.Text = "Телефон";
        phone.Name = "phone";
        phone.Location = new Point(164, 58);
        phone.Size = new Size(288, 25);
        phone.MaxLength = 12;
        save.Name = "save";
        save.Location = new Point(302, 99);
        save.Size = new Size(150, 32);
        save.Text = "Сохранить";
        save.Click += save_Click;
        Controls.Add(lblperson);
        Controls.Add(person);
        Controls.Add(lblphone);
        Controls.Add(phone);
        Controls.Add(save);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(470, 149);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ХозяевGo 1.0 — Контактные данные";
        Name = "PersonForm";
        Load += Opened;
        ResumeLayout(false);
        PerformLayout();
    }
}
