using System.Data;
namespace KhozyaevGo;

public partial class RegisterForm : Form
{
    public RegisterForm() { InitializeComponent(); }
    private Store db = null!; internal RegisterForm(Store store) : this() { db = store; }
    private void save_Click(object? sender, EventArgs e) { try { db.Register(nick.Text.Trim(), pass.Text, person.Text.Trim(), phone.Text.Trim()); MessageBox.Show("Регистрация завершена. Войдите с новым логином."); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { Program.Error(ex); } }
}