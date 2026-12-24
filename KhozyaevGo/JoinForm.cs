using System.Data;
namespace KhozyaevGo;

public partial class JoinForm : Form
{
    public JoinForm() { InitializeComponent(); }
    private Store db = null!; internal JoinForm(Store store) : this() { db = store; }
    private void save_Click(object? sender, EventArgs e) { try { db.Register(nick.Text.Trim(), pass.Text, person.Text.Trim(), phone.Text.Trim(), model.Text.Trim(), plate.Text.Trim(), Program.Pick(rate)); MessageBox.Show("Регистрация завершена. Войдите с новым логином."); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; Program.Options(rate, db.Rates()); }
}