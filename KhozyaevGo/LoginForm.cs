using System.Data;
namespace KhozyaevGo;

public partial class LoginForm : Form
{
    public LoginForm() { InitializeComponent(); }
    internal LoginForm(bool live) : this() { AcceptButton = login; }
    private void join_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new JoinForm(new Store())); } catch (Exception ex) { Program.Error(ex); } }
    private void reg_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new RegisterForm(new Store())); } catch (Exception ex) { Program.Error(ex); } }
    private void login_Click(object? sender, EventArgs e)
    {
        try
        {
            var db = new Store(); db.Login(nick.Text, pass.Text); pass.Clear();
            using Form main = db.Role switch { "Клиент" => new ClientForm(db), "Водитель" => new DriverForm(db), _ => new AdminForm(db) };
            Hide(); try { main.ShowDialog(); } finally { Show(); Activate(); }
        }
        catch (Exception ex) { Program.Error(ex); }
    }
}