using System.Data;
namespace KhozyaevGo;

public partial class BindForm : Form
{
    public BindForm() { InitializeComponent(); }
    private Store db = null!; private int id; internal BindForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Bind(id, Program.Pick(car)); DialogResult = DialogResult.OK; } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; var row = db.People().Select("Id=" + id)[0]; who.Text = row[1] + " — " + row[2]; var t = new DataTable(); t.Columns.Add("Id", typeof(int)); t.Columns.Add("Title"); t.Rows.Add(0, "Клиент"); foreach (DataRow r in db.Cars().Rows) t.Rows.Add(r[0], "Водитель — " + r[1] + " " + r[2]); Program.Options(car, t); car.SelectedValue = row[5] is int i ? i : 0; }
}