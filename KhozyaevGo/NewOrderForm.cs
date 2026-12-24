using System.Data;
namespace KhozyaevGo;

public partial class NewOrderForm : Form
{
    public NewOrderForm() { InitializeComponent(); }
    private Store db = null!; private int id; private int km = Random.Shared.Next(1, 41);
    decimal Price() { var r = ((DataRowView)rate.SelectedItem!).Row; return Store.Price((decimal)r[2], (decimal)r[3], km); }
    void Estimate() { total.Text = $"{Price():N2} ₽"; }
    internal NewOrderForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Order(pickup.Text.Trim(), dest.Text.Trim(), Program.Pick(rate), km, Price()); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; Program.Options(rate, db.Rates()); distance.Text = km + " км (учебный маршрут)"; if (id > 0) { var r = db.Trips().Select("Id=" + id)[0]; pickup.Text = (string)r[2]; dest.Text = (string)r[3]; rate.Text = (string)r[4]; } rate.SelectedIndexChanged += (_, _) => Estimate(); Estimate(); }
}