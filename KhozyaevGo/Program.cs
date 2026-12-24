using System.Data;
namespace KhozyaevGo;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => Error(e.Exception);
        Application.Run(new LoginForm(true));
    }
    public static void Error(Exception e)
    {
        try { File.AppendAllText(Path.Combine(Path.GetTempPath(), "KhozyaevGo.log"), DateTime.Now + " " + e + Environment.NewLine); } catch { }
        MessageBox.Show(e is InvalidOperationException ? e.Message : "Ошибка базы. Проверьте файл, права записи и установку ACE x64. Подробности в %TEMP%\\KhozyaevGo.log.", "ХозяевGo");
    }
    public static void ShowDialog(Form owner, Form f) { using (f) f.ShowDialog(owner); }
    public static void Fill(DataGridView grid, DataTable data)
    {
        grid.DataSource = data; grid.Columns[0].HeaderText = "Код";
        foreach (DataGridViewColumn c in grid.Columns)
        {
            c.MinimumWidth = 55; c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            if (c.Name == "Сумма" || c.Name == "Км") c.DefaultCellStyle.Format = "N2";
            if (c.Name == "Id" || c.Name == "Км") c.FillWeight = 50;
        }
    }
    public static DataRow Row(DataGridView grid) => (grid.CurrentRow?.DataBoundItem as DataRowView)?.Row ?? throw new InvalidOperationException("Выберите строку.");
    public static int Id(DataGridView grid) => (int)Row(grid)[0];
    public static void Options(ComboBox box, DataTable t)
    {
        box.DisplayMember = t.Columns[1].ColumnName; box.ValueMember = "Id"; box.DataSource = t;
    }
    public static int Pick(ComboBox box) => box.SelectedValue is int i ? i : throw new InvalidOperationException("Выберите значение.");
}