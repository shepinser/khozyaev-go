using System.Data;
namespace KhozyaevGo;

public partial class AssignForm : Form
{
    public AssignForm() { InitializeComponent(); }
    private Store db = null!; private int id; internal AssignForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Assign(id, Program.Pick(pair)); DialogResult = DialogResult.OK; } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; var t = db.Pairs(id); if (t.Rows.Count == 0) { MessageBox.Show("Нет подходящих свободных пар. Проверьте статус заказа и смены."); Close(); return; } Program.Options(pair, t); }
}