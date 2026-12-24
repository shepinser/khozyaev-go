using System.Data;
namespace KhozyaevGo;

public partial class DriverForm : Form
{
    public DriverForm() { InitializeComponent(); }
    private Store db = null!; internal DriverForm(Store store) : this() { db = store; }
    private void refresh_Click(object? sender, EventArgs e) { try { Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips0_Click(object? sender, EventArgs e) { try { db.Toggle(); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips1_Click(object? sender, EventArgs e) { try { db.Start(Program.Id(trips)); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void available0_Click(object? sender, EventArgs e) { try { db.Assign(Program.Id(available)); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    void Reload() { status.Text = db.Person; status.Text += db.Shift() ? "   •   На смене" : "   •   Вне смены"; status.Text += "   •   Рейтинг: " + db.Rating(); status.Text += "   •   Учебная поездка длится 5 секунд"; Program.Fill(trips, db.Trips()); Program.Fill(available, db.Available()); }
    private System.Windows.Forms.Timer? clock; private void Tick(object? s, EventArgs e)
    {
        if (!Enabled) return; try { var t = db.Trips(); if (trips.DataSource is DataTable old && !old.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)).SequenceEqual(t.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)))) Reload(); }
        catch (Exception ex) { clock?.Stop(); Program.Error(ex); Close(); }
    }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; try { Reload(); } catch (Exception ex) { Program.Error(ex); Close(); return; } components ??= new System.ComponentModel.Container(); clock = new System.Windows.Forms.Timer(components) { Interval = 500 }; clock.Tick += Tick; clock.Start(); }
}