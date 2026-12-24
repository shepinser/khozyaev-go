#nullable enable
namespace KhozyaevGo;
partial class BindForm {
    private System.ComponentModel.IContainer? components = null;
    private Label lblwho = null!;
    private Label who = null!;
    private Label lblcar = null!;
    private ComboBox car = null!;
    private Button save = null!;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose();base.Dispose(disposing); }
    private void InitializeComponent() {
        lblwho = new Label();
        who = new Label();
        lblcar = new Label();
        car = new ComboBox();
        save = new Button();
        SuspendLayout();
        lblwho.Name = "lblwho";
        lblwho.Location = new Point(14, 20);
        lblwho.Size = new Size(148, 24);
        lblwho.Text = "Учётная запись";
        who.Name = "who";
        who.Location = new Point(164, 17);
        who.Size = new Size(288, 26);
        lblcar.Name = "lblcar";
        lblcar.Location = new Point(14, 61);
        lblcar.Size = new Size(148, 24);
        lblcar.Text = "Выбор роли";
        car.Name = "car";
        car.Location = new Point(164, 58);
        car.Size = new Size(288, 25);
        car.DropDownStyle = ComboBoxStyle.DropDownList;
        save.Name = "save";
        save.Location = new Point(302, 99);
        save.Size = new Size(150, 32);
        save.Text = "Сохранить";
        save.Click += save_Click;
        Controls.Add(lblwho);
        Controls.Add(who);
        Controls.Add(lblcar);
        Controls.Add(car);
        Controls.Add(save);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(470, 149);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ХозяевGo 2.0 — Роль и закрепление";
        Name = "BindForm";
        Load += Opened;
        ResumeLayout(false);
        PerformLayout();
    }
}
