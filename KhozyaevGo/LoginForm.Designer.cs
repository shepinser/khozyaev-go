#nullable enable
namespace KhozyaevGo;
partial class LoginForm {
    private System.ComponentModel.IContainer? components = null;
    private Label l = null!;
    private TextBox nick = null!;
    private Label p = null!;
    private TextBox pass = null!;
    private Button login = null!;
    private Button reg = null!;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose();base.Dispose(disposing); }
    private void InitializeComponent() {
        l = new Label();
        nick = new TextBox();
        p = new Label();
        pass = new TextBox();
        login = new Button();
        reg = new Button();
        SuspendLayout();
        l.Name = "l";
        l.Location = new Point(20, 24);
        l.Size = new Size(150, 24);
        l.Text = "Логин";
        nick.Name = "nick";
        nick.Location = new Point(110, 21);
        nick.Size = new Size(254, 25);
        nick.MaxLength = 32;
        p.Name = "p";
        p.Location = new Point(20, 66);
        p.Size = new Size(150, 24);
        p.Text = "Пароль";
        pass.Name = "pass";
        pass.Location = new Point(110, 62);
        pass.Size = new Size(254, 25);
        pass.UseSystemPasswordChar = true;
        pass.MaxLength = 100;
        login.Name = "login";
        login.Location = new Point(110, 112);
        login.Size = new Size(100, 32);
        login.Text = "Войти";
        login.Click += login_Click;
        reg.Name = "reg";
        reg.Location = new Point(220, 112);
        reg.Size = new Size(144, 32);
        reg.Text = "Регистрация";
        reg.Click += reg_Click;
        Controls.Add(l);
        Controls.Add(nick);
        Controls.Add(p);
        Controls.Add(pass);
        Controls.Add(login);
        Controls.Add(reg);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(390, 173);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ХозяевGo 1.0 — Вход";
        Name = "LoginForm";
        
        ResumeLayout(false);
        PerformLayout();
    }
}
