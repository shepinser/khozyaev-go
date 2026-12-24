using System.Data;
namespace KhozyaevGo;

public partial class ReviewForm : Form
{
    public ReviewForm() { InitializeComponent(); }
    private Store db = null!; private int id; internal ReviewForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Review(id, int.TryParse(score.Text, out var n) ? n : 0, note.Text.Trim()); DialogResult = DialogResult.OK; } catch (Exception ex) { Program.Error(ex); } }
}