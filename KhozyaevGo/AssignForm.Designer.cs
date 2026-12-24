#nullable enable
namespace KhozyaevGo;
partial class AssignForm {
    private System.ComponentModel.IContainer? components = null;
    private Label lblpair = null!;
    private ComboBox pair = null!;
    private Button save = null!;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose();base.Dispose(disposing); }
    private void InitializeComponent() {
        lblpair = new Label();
        pair = new ComboBox();
        save = new Button();
        SuspendLayout();
        lblpair.Name = "lblpair";
        lblpair.Location = new Point(14, 20);
        lblpair.Size = new Size(148, 24);
        lblpair.Text = "Водитель и авто";
        pair.Name = "pair";
        pair.Location = new Point(164, 17);
        pair.Size = new Size(288, 25);
        pair.DropDownStyle = ComboBoxStyle.DropDownList;
        save.Name = "save";
        save.Location = new Point(302, 58);
        save.Size = new Size(150, 32);
        save.Text = "Сохранить";
        save.Click += save_Click;
        Controls.Add(lblpair);
        Controls.Add(pair);
        Controls.Add(save);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(470, 108);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ХозяевGo 1.0 — Назначение заказа";
        Name = "AssignForm";
        Load += Opened;
        ResumeLayout(false);
        PerformLayout();
    }
}
