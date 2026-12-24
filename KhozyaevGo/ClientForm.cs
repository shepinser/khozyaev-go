using System.Data;
namespace KhozyaevGo;

public partial class ClientForm : Form
{
    public ClientForm() { InitializeComponent(); }
    private Store db = null!; internal ClientForm(Store store) : this() { db = store; }
    private void refresh_Click(object? sender, EventArgs e) { try { Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new NewOrderForm(db)); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips1_Click(object? sender, EventArgs e) { try { db.Cancel(Program.Id(trips)); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips2_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new ReviewForm(db, Program.Id(trips))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    void Reload() { status.Text = db.Person; Program.Fill(trips, db.Trips()); }
    private System.Windows.Forms.Timer? clock; private void Tick(object? s, EventArgs e)
    {
        if (!Enabled) return; try { var t = db.Trips(); if (trips.DataSource is DataTable old && !old.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)).SequenceEqual(t.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)))) Reload(); }
        catch (Exception ex) { clock?.Stop(); Program.Error(ex); Close(); }
    }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; try { Reload(); } catch (Exception ex) { Program.Error(ex); Close(); return; } components ??= new System.ComponentModel.Container(); clock = new System.Windows.Forms.Timer(components) { Interval = 500 }; clock.Tick += Tick; clock.Start(); }
}