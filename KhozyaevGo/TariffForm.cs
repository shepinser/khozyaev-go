using System.Data;
namespace KhozyaevGo;

public partial class TariffForm : Form
{
    public TariffForm() { InitializeComponent(); }
    private Store db = null!; private int id; decimal Money(string s) => decimal.TryParse(s.Replace(',', '.'), System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out var m) ? m : throw new InvalidOperationException("Введите цену числом."); internal TariffForm(Store store, int id) : this() { db = store; this.id = id; }
    private void save_Click(object? sender, EventArgs e) { try { db.Rate(id, Money(fee.Text), Money(per.Text)); DialogResult = DialogResult.OK; Close(); } catch (Exception ex) { Program.Error(ex); } }
    private void Opened(object? sender, EventArgs e) { if (db == null) return; var r = db.Rates().Select("Id=" + id)[0]; title.Text = r[1].ToString(); fee.Text = r[2].ToString(); per.Text = r[3].ToString(); }
}