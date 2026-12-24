using System.Data;
namespace KhozyaevGo;

public partial class RideForm : Form
{
    public RideForm() { InitializeComponent(); }
    Store db = null!; DataRow row = null!;
    internal RideForm(Store store, DataRow trip) : this() { db = store; row = trip; }
    private void ok_Click(object? sender, EventArgs e) { try { Close(); } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; var person = db.Drivers().AsEnumerable().FirstOrDefault(r => r["Госномер"].Equals(row["Госномер"])); who.Text = row["Водитель"] + "    •    " + person?["Рейтинг"]; vehicle.Text = row["Автомобиль"] + "    " + row["Госномер"]; }
}