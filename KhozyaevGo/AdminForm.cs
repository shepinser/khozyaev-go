using System.Data;
namespace KhozyaevGo;

public partial class AdminForm : Form
{
    public AdminForm() { InitializeComponent(); }
    private Store db = null!; internal AdminForm(Store store) : this() { db = store; }
    private void refresh_Click(object? sender, EventArgs e) { try { Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new AssignForm(db, Program.Id(trips))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void people0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new BindForm(db, Program.Id(people))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void cars0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new CarForm(db, 0)); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void cars1_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new CarForm(db, Program.Id(cars))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void rates0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new TariffForm(db, Program.Id(rates))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    void Reload() { status.Text = db.Person; Program.Fill(trips, db.Trips()); Program.Fill(people, db.People()); Program.Fill(cars, db.Cars()); Program.Fill(rates, db.Rates()); }
    private System.Windows.Forms.Timer? clock; private void Tick(object? s, EventArgs e)
    {
        if (!Enabled) return; try { var t = db.Trips(); if (trips.DataSource is DataTable old && !old.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)).SequenceEqual(t.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)))) Reload(); }
        catch (Exception ex) { clock?.Stop(); Program.Error(ex); Close(); }
    }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; try { Reload(); } catch (Exception ex) { Program.Error(ex); Close(); return; } components ??= new System.ComponentModel.Container(); clock = new System.Windows.Forms.Timer(components) { Interval = 500 }; clock.Tick += Tick; clock.Start(); }
}