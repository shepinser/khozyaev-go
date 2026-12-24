#nullable enable
namespace KhozyaevGo;
partial class ReviewForm {
    private System.ComponentModel.IContainer? components = null;
    private Label lblwho = null!;
    private Label who = null!;
    private Label lblamount = null!;
    private Label amount = null!;
    private Label lblscore = null!;
    private TextBox score = null!;
    private Button save = null!;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose();base.Dispose(disposing); }
    private void InitializeComponent() {
        lblwho = new Label();
        who = new Label();
        lblamount = new Label();
        amount = new Label();
        lblscore = new Label();
        score = new TextBox();
        save = new Button();
        SuspendLayout();
        lblwho.Name = "lblwho";
        lblwho.Location = new Point(14, 20);
        lblwho.Size = new Size(148, 24);
        lblwho.Text = "Ваш водитель";
        who.Name = "who";
        who.Location = new Point(164, 17);
        who.Size = new Size(288, 26);
        lblamount.Name = "lblamount";
        lblamount.Location = new Point(14, 61);
        lblamount.Size = new Size(148, 24);
        lblamount.Text = "Стоимость";
        amount.Name = "amount";
        amount.Location = new Point(164, 58);
        amount.Size = new Size(288, 26);
        lblscore.Name = "lblscore";
        lblscore.Location = new Point(14, 102);
        lblscore.Size = new Size(148, 24);
        lblscore.Text = "Оценка (1–5)";
        score.Name = "score";
        score.Location = new Point(164, 99);
        score.Size = new Size(288, 25);
        score.MaxLength = 1;
        save.Name = "save";
        save.Location = new Point(302, 140);
        save.Size = new Size(150, 32);
        save.Text = "Сохранить";
        save.Click += save_Click;
        Controls.Add(lblwho);
        Controls.Add(who);
        Controls.Add(lblamount);
        Controls.Add(amount);
        Controls.Add(lblscore);
        Controls.Add(score);
        Controls.Add(save);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(470, 190);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ХозяевGo 1.0 — Поездка завершена";
        Name = "ReviewForm";
        Load += Opened;
        ResumeLayout(false);
        PerformLayout();
    }
}
