using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
namespace KhozyaevGo;
public static class Ui {
    public static bool InDesigner => LicenseManager.UsageMode==LicenseUsageMode.Designtime;
    public static void Run(IWin32Window owner,Action action) {
        try { action(); } catch(Exception ex) { Error(owner,ex); }
    }
    public static void Error(IWin32Window? owner,Exception ex) {
        string text=ex is OleDbException oe && oe.Errors.Cast<OleDbError>().Any(e=>e.NativeError==3022)
            ? "Такая запись уже существует. Проверьте номер удостоверения, госномер или название тарифа."
            : ex is OleDbException ? "Не удалось выполнить операцию с базой Access. Проверьте доступ к файлу и наличие Microsoft Access Database Engine x64." : ex.Message;
        try {string dir=Path.Combine(Path.GetTempPath(),"KhozyaevGo");Directory.CreateDirectory(dir);File.AppendAllText(Path.Combine(dir,"errors.log"),DateTime.Now+" "+ex+Environment.NewLine);}catch{}
        MessageBox.Show(owner,text,"ХозяевGo",MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    public static int Selected(DataGridView grid) {
        if(grid.CurrentRow?.DataBoundItem is not DataRowView row) throw new InvalidOperationException("Выберите запись в таблице.");
        return Convert.ToInt32(row["Id"]);
    }
    public static void Bind(DataGridView grid,DataTable data) {
        grid.DataSource=data;
        if(grid.Columns.Contains("Id"))grid.Columns["Id"]!.Visible=false;
        grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
        foreach(DataGridViewColumn col in grid.Columns) {
            if(col.Name is "Стоимость" or "Выручка" or "Средний чек" or "Подача" or "За км") col.DefaultCellStyle.Format="N2";
            if(col.ValueType==typeof(DateTime)) col.DefaultCellStyle.Format="dd.MM.yy HH:mm";
        }
    }
    public static void Lookup(ComboBox combo,DataTable table,string display) {
        combo.DisplayMember=display;combo.ValueMember="Id";combo.DataSource=table;combo.SelectedIndex=-1;
    }
    public static int Choice(ComboBox combo,string label) {
        if(combo.SelectedValue is not int id) throw new InvalidOperationException("Выберите "+label+"."); return id;
    }
}
