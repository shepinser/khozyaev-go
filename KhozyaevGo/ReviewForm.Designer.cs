#nullable enable
namespace KhozyaevGo;
partial class ReviewForm {
    private System.ComponentModel.IContainer? components = null;
    private Label lblscore = null!;
    private TextBox score = null!;
    private Label lblnote = null!;
    private TextBox note = null!;
    private Button save = null!;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose();base.Dispose(disposing); }
    private void InitializeComponent() {
        lblscore = new Label();
        score = new TextBox();
        lblnote = new Label();
        note = new TextBox();
        save = new Button();
        SuspendLayout();
        lblscore.Name = "lblscore";
        lblscore.Location = new Point(14, 20);
        lblscore.Size = new Size(148, 24);
        lblscore.Text = "Оценка (1–5)";
        score.Name = "score";
        score.Location = new Point(164, 17);
        score.Size = new Size(288, 25);
        score.MaxLength = 1;
        lblnote.Name = "lblnote";
        lblnote.Location = new Point(14, 61);
        lblnote.Size = new Size(148, 24);
        lblnote.Text = "Комментарий";
        note.Name = "note";
        note.Location = new Point(164, 58);
        note.Size = new Size(288, 25);
        note.MaxLength = 200;
        save.Name = "save";
        save.Location = new Point(302, 99);
        save.Size = new Size(150, 32);
        save.Text = "Сохранить";
        save.Click += save_Click;
        Controls.Add(lblscore);
        Controls.Add(score);
        Controls.Add(lblnote);
        Controls.Add(note);
        Controls.Add(save);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(470, 149);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ХозяевGo 2.0 — Отзыв о поездке";
        Name = "ReviewForm";
        
        ResumeLayout(false);
        PerformLayout();
    }
}
