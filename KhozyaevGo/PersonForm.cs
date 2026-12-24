using System.Data;
namespace KhozyaevGo;

public partial class PersonForm : Form
{
    public PersonForm() { InitializeComponent(); }
    private Store db = null!; private int id; internal PersonForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Edit(id, person.Text.Trim(), phone.Text.Trim()); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; var r = db.Clients().Select("Id=" + id).Concat(db.Drivers().Select("Id=" + id)).Single(); person.Text = r[1].ToString(); phone.Text = r["Телефон"].ToString(); }
}