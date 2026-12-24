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
        grid.DataSource = data; grid.Columns[0].Visible = false; grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        foreach (DataGridViewColumn c in grid.Columns)
        {
            c.MinimumWidth = 55;
            c.FillWeight = c.Name switch { "Км" => 44, "Оценка" => 66, "Дата" => 108, "Телефон" => 115, "На смене" => 80, "Имя и фамилия" => 160, "Отзыв" => 120, _ => 100 };
            c.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            if (c.Name == "Сумма") c.DefaultCellStyle.Format = "N2"; if (c.Name == "Км") c.DefaultCellStyle.Format = "N0";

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