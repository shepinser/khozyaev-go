#nullable enable
namespace KhozyaevGo;
partial class RideForm {
    private System.ComponentModel.IContainer? components = null;
    private Label message = null!;
    private Label who = null!;
    private Label vehicle = null!;
    private Button ok = null!;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose();base.Dispose(disposing); }
    private void InitializeComponent() {
        message = new Label();
        who = new Label();
        vehicle = new Label();
        ok = new Button();
        SuspendLayout();
        message.Name = "message";
        message.Location = new Point(20, 20);
        message.Size = new Size(385, 24);
        message.Text = "Поездка началась";
        who.Name = "who";
        who.Location = new Point(20, 54);
        who.Size = new Size(386, 24);
        vehicle.Name = "vehicle";
        vehicle.Location = new Point(20, 86);
        vehicle.Size = new Size(385, 24);
        ok.Name = "ok";
        ok.Location = new Point(276, 122);
        ok.Size = new Size(130, 32);
        ok.Text = "Понятно";
        ok.Click += ok_Click;
        Controls.Add(message);
        Controls.Add(who);
        Controls.Add(vehicle);
        Controls.Add(ok);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(430, 176);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ХозяевGo 2.0 — Водитель подъехал";
        Name = "RideForm";
        Load += Opened;
        ResumeLayout(false);
        PerformLayout();
    }
}
