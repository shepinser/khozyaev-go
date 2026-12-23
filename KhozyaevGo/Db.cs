using System.Data;
using System.Data.OleDb;

namespace KhozyaevGo;

public static class Db
{
    public static string? OverridePath { get; set; }
    public static string DatabasePath {
        get {
            if (OverridePath != null) return OverridePath;
            for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent) {
                string path = Path.Combine(dir.FullName,"БД","khozyaev.accdb");
                if (File.Exists(path)) return path;
            }
            string beside = Path.Combine(AppContext.BaseDirectory,"khozyaev.accdb");
            if (File.Exists(beside)) return beside;
            throw new InvalidOperationException("Не найдена база БД\\khozyaev.accdb. Перенесите полную папку программы вместе с базой.");
        }
    }
    public static OleDbConnection Open() {
        var c = new OleDbConnection(new OleDbConnectionStringBuilder { Provider="Microsoft.ACE.OLEDB.12.0", DataSource=DatabasePath }.ConnectionString);
        try { c.Open(); return c; } catch { c.Dispose(); throw; }
    }
    public static OleDbCommand Command(OleDbConnection c, OleDbTransaction? tx, string sql, params object?[] values) {
        var cmd = new OleDbCommand(sql,c,tx);
        foreach (var value in values) {
            var p = new OleDbParameter { Value=value??DBNull.Value, OleDbType=value switch {
                int => OleDbType.Integer, decimal => OleDbType.Currency, DateTime => OleDbType.Date,
                bool => OleDbType.Boolean, null => OleDbType.Integer, _ => OleDbType.VarWChar
            }};
            cmd.Parameters.Add(p);
        }
        return cmd;
    }
    public static DataTable Read(string sql, params object?[] values) {
        using var c=Open(); using var cmd=Command(c,null,sql,values); using var adapter=new OleDbDataAdapter(cmd);
        var t=new DataTable(); adapter.Fill(t); return t;
    }
    public static int Execute(OleDbConnection c, OleDbTransaction tx, string sql, params object?[] values) {
        using var cmd=Command(c,tx,sql,values); return cmd.ExecuteNonQuery();
    }
    public static int Execute(string sql, params object?[] values) {
        using var c=Open(); using var cmd=Command(c,null,sql,values); return cmd.ExecuteNonQuery();
    }
    public static T Transaction<T>(Func<OleDbConnection,OleDbTransaction,T> action) {
        using var c=Open(); using var tx=c.BeginTransaction();
        try { T result=action(c,tx);tx.Commit();return result; } catch { tx.Rollback();throw; }
    }
    public static int NewId(OleDbConnection c, OleDbTransaction tx) {
        using var cmd=Command(c,tx,"SELECT @@IDENTITY");return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
