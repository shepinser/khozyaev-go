using System.Data;
namespace KhozyaevGo;

public partial class ClientForm : Form
{
    public ClientForm() { InitializeComponent(); }
    private Store db = null!; internal ClientForm(Store store) : this() { db = store; }
    private void refresh_Click(object? sender, EventArgs e) { try { Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips0_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new NewOrderForm(db, 0)); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips1_Click(object? sender, EventArgs e) { try { db.Cancel(Program.Id(trips)); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips2_Click(object? sender, EventArgs e) { try { var r = Program.Row(trips); if ((string)r[7] != "Завершён" || r["Оценка"] is not DBNull) throw new InvalidOperationException("Выберите завершённую поездку без оценки."); notice?.Close(); Program.ShowDialog(this, new ReviewForm(db, (int)r[0])); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    private void trips3_Click(object? sender, EventArgs e) { try { Program.ShowDialog(this, new NewOrderForm(db, Program.Id(trips))); Reload(); } catch (Exception ex) { Program.Error(ex); } }
    void Reload() { status.Text = db.Person; Program.Fill(trips, db.Trips()); Program.Fill(drivers, db.Drivers()); if (Visible) Notify(); else BeginInvoke(new Action(Notify)); }
    private System.Windows.Forms.Timer? clock; private void Tick(object? s, EventArgs e)
    {
        if (!Enabled) return; try { var t = db.Trips(); if (trips.DataSource is DataTable old && !old.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)).SequenceEqual(t.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)))) Reload(); }
        catch (Exception ex) { clock?.Stop(); Program.Error(ex); Close(); }
    }
    Form? notice; string last = "";
    void Notify()
    {
        var data = (DataTable)trips.DataSource!;
        if (data.Rows.Count == 0) return;
        var row = data.Rows[0]; var stage = (string)row["Статус"];
        status.Text = db.Person + "    •    " + (stage == "Ожидает" ? "Свободных машин пока нет. Ищем водителя…" : stage);
        string key = row[0] + " " + stage;
        if (last == key) return;
        last = key; notice?.Close(); notice = null;
        if (stage == "Завершён" && row["Оценка"] is DBNull) notice = new ReviewForm(db, (int)row[0]);
        if (stage == "Назначен") notice = new ArrivalForm(db, row);
        if (stage == "В пути") notice = new RideForm(db, row);
        if (notice != null) { notice.StartPosition = FormStartPosition.CenterScreen; notice.Show(this); notice.Activate(); }
    }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; try { Reload(); } catch (Exception ex) { Program.Error(ex); Close(); return; } components ??= new System.ComponentModel.Container(); clock = new System.Windows.Forms.Timer(components) { Interval = 500 }; clock.Tick += Tick; clock.Start(); }
}