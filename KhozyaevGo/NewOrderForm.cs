using System.Data;
namespace KhozyaevGo;

public partial class NewOrderForm : Form
{
    public NewOrderForm() { InitializeComponent(); }
    private Store db = null!; bool Read(out decimal n) => decimal.TryParse(km.Text.Replace(',', '.'), System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out n) && n > 0 && n <= 1000 && decimal.Round(n, 2) == n;
    void Calculate(object? sender, EventArgs e) { var r = ((DataRowView)rate.SelectedItem!).Row; total.Text = Read(out var n) ? Store.Price((decimal)r[2], (decimal)r[3], n).ToString("N2") + " ₽" : "Проверьте расстояние"; }
    internal NewOrderForm(Store store) : this() { db = store; }
    private void save_Click(object? sender, EventArgs e) { try { if (!Read(out var distance)) throw new InvalidOperationException("Введите расстояние в км от 0,01 до 1000."); MessageBox.Show(db.Order(pickup.Text.Trim(), dest.Text.Trim(), Program.Pick(rate), distance)); DialogResult = DialogResult.OK; } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; Program.Options(rate, db.Rates()); km.TextChanged += Calculate; rate.SelectedIndexChanged += Calculate; }
}