using System.Data;
namespace KhozyaevGo;

public partial class ReviewForm : Form
{
    public ReviewForm() { InitializeComponent(); }
    private Store db = null!; private int id; internal ReviewForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Review(id, int.TryParse(score.Text, out var n) ? n : 0, note.Text.Trim()); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; var r = db.Trips().Select("Id=" + id)[0]; who.Text = r["Водитель"].ToString(); amount.Text = $"{r[6]:N2} ₽"; }
}