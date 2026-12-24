using System.Data;
namespace KhozyaevGo;

public partial class DriverForm : Form
{
    public DriverForm() { InitializeComponent(); }
    private Store db = null!; internal DriverForm(Store store) : this() { db = store; }
    private void refresh_Click(object? sender, EventArgs e) { try { Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips0_Click(object? sender, EventArgs e) { try { db.ChangeShift(!db.Shift()); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    void Reload() { status.Text = db.Person; Program.Fill(trips, db.Trips()); bool active = db.Shift(); trips0.Text = active ? "Закончить смену" : "Начать смену"; status.Text += (active ? "   •   На смене" : "   •   Вне смены") + "   •   " + db.Rating() + "   •   " + db.Summary(); }
    private System.Windows.Forms.Timer? clock; private void Tick(object? s, EventArgs e)
    {
        if (!Enabled) return; try { var t = db.Trips(); if (db.Shift() != (trips0.Text == "Закончить смену")) { Reload(); return; } if (trips.DataSource is DataTable old && !old.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)).SequenceEqual(t.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)))) Reload(); }
        catch (Exception ex) { clock?.Stop(); Program.Error(ex); Close(); }
    }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; try { Reload(); } catch (Exception ex) { Program.Error(ex); Close(); return; } components ??= new System.ComponentModel.Container(); clock = new System.Windows.Forms.Timer(components) { Interval = 500 }; clock.Tick += Tick; clock.Start(); }
}