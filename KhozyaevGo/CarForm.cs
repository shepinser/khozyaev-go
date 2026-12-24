using System.Data;
namespace KhozyaevGo;

public partial class CarForm : Form
{
    public CarForm() { InitializeComponent(); }
    private Store db = null!; private int id; internal CarForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Car(id, model.Text.Trim(), plate.Text.Trim(), Program.Pick(rate), ready.Checked); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; Program.Options(rate, db.Rates()); var r = db.Cars().Select("Id=" + id)[0]; model.Text = r[1].ToString(); plate.Text = r[2].ToString(); rate.Text = (string)r[3]; ready.Checked = (string)r[4] == "Исправен"; }
}