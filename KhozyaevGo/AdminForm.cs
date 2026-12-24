using System.Data;
namespace KhozyaevGo;

public partial class AdminForm : Form
{
    public AdminForm() { InitializeComponent(); }
    private Store db = null!; internal AdminForm(Store store) : this() { db = store; }
    private void refresh_Click(object? sender, EventArgs e) { try { Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void drivers0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new PersonForm(db, Program.Id(drivers))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void drivers1_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new CarForm(db, (int)Program.Row(drivers)["CarKey"])); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void clients0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new PersonForm(db, Program.Id(clients))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void cars0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new CarForm(db, Program.Id(cars))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void rates0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new TariffForm(db, Program.Id(rates))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    void Reload() { status.Text = db.Person; Program.Fill(trips, db.Trips()); Program.Fill(drivers, db.Drivers()); Program.Fill(clients, db.Clients()); Program.Fill(cars, db.Cars()); Program.Fill(rates, db.Rates()); status.Text += "    •    " + db.Summary(); drivers.Columns["CarKey"]!.Visible = false; }
    private System.Windows.Forms.Timer? clock; private void Tick(object? s, EventArgs e)
    {
        if (!Enabled) return; try { var t = db.Trips(); if (trips.DataSource is DataTable old && !old.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)).SequenceEqual(t.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)))) Reload(); }
        catch (Exception ex) { clock?.Stop(); Program.Error(ex); Close(); }
    }
    void ShiftClicked(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || drivers.Columns[e.ColumnIndex].Name != "На смене") return;
        var row = ((DataRowView)drivers.Rows[e.RowIndex].DataBoundItem!).Row;
        try { db.ChangeShift(!(bool)row["На смене"], (int)row[0]); row["На смене"] = !(bool)row["На смене"]; drivers.InvalidateRow(e.RowIndex); } catch (Exception ex) { Program.Error(ex); }
    }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; drivers.CellClick += ShiftClicked; try { Reload(); } catch (Exception ex) { Program.Error(ex); Close(); return; } components ??= new System.ComponentModel.Container(); clock = new System.Windows.Forms.Timer(components) { Interval = 500 }; clock.Tick += Tick; clock.Start(); }
}