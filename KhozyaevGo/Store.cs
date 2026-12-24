using System.Data;
using System.Data.OleDb;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
namespace KhozyaevGo;

internal sealed class Store
{
    private int user;
    public string Role { get; private set; } = "";
    public string Person { get; private set; } = "";
    private OleDbConnection connection = null!;
    private OleDbTransaction transaction = null!;
    public static string Database()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            string file = Path.Combine(dir.FullName, "БД", "khozyaev.accdb");
            if (File.Exists(file)) return file;
        }
        var local = Path.Combine(AppContext.BaseDirectory, "khozyaev.accdb");
        if (!File.Exists(local)) throw new InvalidOperationException("Не найдена БД\\khozyaev.accdb.");
        return local;
    }
    // Один процесс выполняет проверку и запись за раз, включая другие экземпляры программы.
    private T Run<T>(Func<T> action)
    {
        var db = Database();
        using var gate = new Mutex(false, @"Global\KhozyaevGo_" + Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(db.ToUpperInvariant()))));
        try { Check(gate.WaitOne(8000), "База занята. Повторите позже."); } catch (AbandonedMutexException) { }
        try
        {
            using var cn = new OleDbConnection(new OleDbConnectionStringBuilder { Provider = "Microsoft.ACE.OLEDB.12.0", DataSource = db }.ConnectionString);
            cn.Open(); connection = cn;
            using var tx = cn.BeginTransaction(); transaction = tx;
            Exec("UPDATE Trips SET Stage='Завершён' WHERE Stage='В пути' AND DueAt<=?", DateTime.Now);
            if (user != 0) Check($"{Scalar("SELECT Kind FROM Accounts WHERE Id=?", user)}" == Role, "Роль изменена. Войдите заново.");
            var result = action(); tx.Commit(); return result;
        }
        finally { gate.ReleaseMutex(); }
    }
    OleDbCommand Command(string sql, params object[] args)
    {
        var cmd = new OleDbCommand(sql, connection, transaction);
        foreach (var x in args)
        {
            var p = cmd.Parameters.AddWithValue("?", x);
            if (x is decimal) p.OleDbType = OleDbType.Currency;
            if (x is DateTime) p.OleDbType = OleDbType.Date;
        }
        return cmd;
    }
    object? Scalar(string sql, params object[] args) { using var cmd = Command(sql, args); return cmd.ExecuteScalar(); }
    int Exec(string sql, params object[] args) { using var cmd = Command(sql, args); return cmd.ExecuteNonQuery(); }
    DataTable Query(string sql, params object[] args)
    {
        using var cmd = Command(sql, args); using var adapter = new OleDbDataAdapter(cmd);
        var t = new DataTable(); adapter.Fill(t); return t;
    }
    static void Check(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    void Require(string role) => Check(user > 0 && Role == role, "Недостаточно прав.");
    const string Admin = "Администратор", Driver = "Водитель", Client = "Клиент";
    static byte[] Hash(string pass, byte[] salt) => Rfc2898DeriveBytes.Pbkdf2(pass, salt, 600000, HashAlgorithmName.SHA256, 32);
    public void Login(string nick, string pass)
    {
        var row = Run(() =>
        {
            var rows = Query("SELECT * FROM Accounts WHERE Nick=?", nick.Trim()).Rows;
            Check(rows.Count == 1, "Неверный логин или пароль."); return rows[0];
        });
        var parts = row["Digest"].ToString()!.Split('.');
        Check(CryptographicOperations.FixedTimeEquals(Hash(pass, Convert.FromBase64String(parts[0])), Convert.FromBase64String(parts[1])), "Неверный логин или пароль.");
        user = (int)row["Id"]; Role = (string)row["Kind"]; Person = (string)row["Person"];
    }
    public void Register(string nick, string pass, string name, string phone)
    {
        Check(Regex.IsMatch(nick, @"\A[\p{L}0-9_]{3,32}\z") && name.Length is >= 2 and <= 60 && !string.IsNullOrWhiteSpace(name), "Логин от 3 знаков (буквы, цифры, _), имя от 2.");
        Check(Regex.IsMatch(phone, @"\A(\+7|8)[0-9]{10}\z"), "Телефон в формате +79001234567 или 89001234567.");
        Check(pass.Trim().Length >= 8 && pass.Length <= 100, "Пароль от 8 до 100 знаков.");
        var salt = RandomNumberGenerator.GetBytes(16);
        string digest = Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Hash(pass, salt));
        Run(() =>
        {
            Check(Scalar("SELECT Id FROM Accounts WHERE Nick=?", nick) == null, "Логин уже занят.");
            return Exec("INSERT INTO Accounts(Nick,Digest,Person,Phone,Kind,ShiftFlag) VALUES(?,?,?,?,?,False)", nick, digest, name, phone, Client);
        });
    }
    const string Free = " FROM Accounts AS a INNER JOIN Cars AS c ON a.Vehicle=c.Id WHERE a.Kind='Водитель' AND a.ShiftFlag=True AND c.ReadyFlag=True AND NOT EXISTS (SELECT * FROM Trips AS t WHERE t.Stage IN ('Назначен','В пути') AND (t.DriverId=a.Id OR t.CarId=c.Id))";
    public DataTable Rates() => Run(() => { Check(user > 0, "Войдите."); return Query("SELECT Id,Title AS [Тариф],Fee AS [Подача],PerKm AS [За км] FROM Rates ORDER BY Id"); });
    public static decimal Price(decimal fee, decimal rate, decimal km) => Math.Round(fee + rate * km, 2, MidpointRounding.AwayFromZero);
    public string Order(string from, string to, int tariff, decimal km) => Run(() =>
    {
        Require(Client);
        Check(!string.IsNullOrWhiteSpace(from) && !string.IsNullOrWhiteSpace(to) && from.Length <= 100 && to.Length <= 100 && !from.Trim().Equals(to.Trim(), StringComparison.OrdinalIgnoreCase), "Введите два разных адреса.");
        Check(km > 0 && km <= 1000 && decimal.Round(km, 2) == km, "Расстояние от 0,01 до 1000 км, до двух знаков после запятой.");
        var rates = Query("SELECT * FROM Rates WHERE Id=?", tariff);
        Check(rates.Rows.Count == 1, "Выберите тариф.");
        var r = rates.Rows[0]; var total = Price((decimal)r["Fee"], (decimal)r["PerKm"], km);
        Exec("INSERT INTO Trips(ClientId,ClassId,Pickup,Dest,Km,Amount,Stage,CreatedAt) VALUES(?,?,?,?,?,?,'Ожидает',?)", user, tariff, from, to, km, total, DateTime.Now);
        return $"{total:N2} ₽. " + (Scalar("SELECT a.Id" + Free + " AND c.ClassId=?", tariff) == null ? "Свободных машин этого класса нет. Заказ ожидает." : "Заказ ожидает назначения.");
    });
    const string ListSql = "SELECT t.Id,t.CreatedAt AS [Дата],t.Pickup AS [Откуда],t.Dest AS [Куда],r.Title AS [Тариф],t.Km AS [Км],t.Amount AS [Сумма],t.Stage AS [Статус],a.Person AS [Водитель],c.Plate AS [Номер], (SELECT Stars FROM Reviews WHERE TripId=t.Id) AS [Оценка], (SELECT Feedback FROM Reviews WHERE TripId=t.Id) AS [Отзыв] FROM ((Trips AS t INNER JOIN Rates AS r ON t.ClassId=r.Id) LEFT JOIN Accounts AS a ON t.DriverId=a.Id) LEFT JOIN Cars AS c ON t.CarId=c.Id";
    public DataTable Trips() => Run(() =>
    {
        Check(user > 0, "Войдите.");
        string where = Role == Admin ? "" : Role == Client ? " WHERE t.ClientId=" + user : " WHERE t.DriverId=" + user;
        return Query(ListSql + where + " ORDER BY t.Id DESC");
    });
    public void Cancel(int id) => Run(() =>
    {
        Require(Client);
        int n = Exec("UPDATE Trips SET Stage='Отменён' WHERE Id=? AND ClientId=? AND Stage IN ('Ожидает','Назначен')", id, user);
        Check(n == 1, "Можно отменить только свой заказ до начала поездки."); return n;
    });
    bool Busy(int id) => Scalar("SELECT Id FROM Trips WHERE DriverId=? AND Stage IN ('Назначен','В пути')", id) != null;
    public bool Shift() => Run(() => { Require(Driver); return Convert.ToBoolean(Scalar("SELECT ShiftFlag FROM Accounts WHERE Id=?", user)); });
    public void Toggle() => Run(() =>
    {
        Require(Driver); Check(!Busy(user), "Сначала выполните заказ.");
        return Exec("UPDATE Accounts SET ShiftFlag=NOT ShiftFlag WHERE Id=?", user);
    });
    public DataTable Available() => Run(() =>
    {
        Require(Driver);
        var k = Scalar("SELECT c.ClassId" + Free + " AND a.Id=?", user);
        return Query(ListSql + " WHERE t.Stage='Ожидает' AND t.ClassId=? ORDER BY t.Id", k ?? 0);
    });
    public void Assign(int id) => Run(() =>
    {
        Require(Driver); int driver = user;
        var car = Scalar("SELECT c.Id" + Free + " AND a.Id=" + driver + " AND c.ClassId IN (SELECT ClassId FROM Trips WHERE Id=? AND Stage='Ожидает')", id);
        Check(car != null, "Проверьте смену, класс, исправность и доступность машины и заказа.");
        int n = Exec("UPDATE Trips SET DriverId=?,CarId=?,Stage='Назначен' WHERE Id=? AND Stage='Ожидает'", driver, car!, id);
        Check(n == 1, "Заказ уже недоступен."); return n;
    });
    public void Start(int id) => Run(() =>
    {
        Require(Driver);
        int n = Exec("UPDATE Trips SET Stage='В пути',DueAt=? WHERE Id=? AND DriverId=? AND Stage='Назначен'", DateTime.Now.AddSeconds(5), id, user);
        Check(n == 1, "Выберите назначенный вам заказ."); return n;
    });
    public void Review(int id, int stars, string comment) => Run(() =>
    {
        Require(Client);
        Check(stars >= 1 && stars <= 5 && comment.Length <= 200, "Оценка от 1 до 5, комментарий до 200 знаков.");
        Check(Scalar("SELECT Id FROM Trips WHERE Id=? AND ClientId=? AND Stage='Завершён'", id, user) != null, "Нужна своя завершённая поездка.");
        Check(Scalar("SELECT TripId FROM Reviews WHERE TripId=?", id) == null, "Оценка уже есть.");
        return Exec("INSERT INTO Reviews(TripId,Stars,Feedback) VALUES(?,?,?)", id, stars, comment);
    });
    public string Rating() => Run(() =>
    {
        Require(Driver);
        var avg = Scalar("SELECT Avg(v.Stars) FROM Reviews AS v INNER JOIN Trips AS t ON v.TripId=t.Id WHERE t.DriverId=?", user);
        return avg is null or DBNull ? "Нет оценок" : Convert.ToDouble(avg).ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
    });
    public DataTable Cars() => Run(() => { Require(Admin); return Query("SELECT Id,Model AS [Модель],Plate AS [Номер],ClassId AS [Класс],ReadyFlag AS [Исправна] FROM Cars ORDER BY Id"); });
    public DataTable People() => Run(() => { Require(Admin); return Query("SELECT Id,Nick AS [Логин],Person AS [Имя],Phone AS [Телефон],Kind AS [Роль],Vehicle AS [Авто],ShiftFlag AS [Смена] FROM Accounts ORDER BY Id"); });
    public void Bind(int id, int car) => Run(() =>
    {
        Require(Admin);
        Check(!Busy(id) && Scalar("SELECT Id FROM Accounts WHERE Id=? AND Kind<>'Администратор' AND ShiftFlag=False", id) != null, "Нужен клиент или свободный водитель вне смены.");
        if (car == 0) return Exec("UPDATE Accounts SET Vehicle=NULL,Kind='Клиент' WHERE Id=?", id);
        Check(Scalar("SELECT Id FROM Accounts WHERE Vehicle=? AND Id<>?", car, id) == null, "Машина уже закреплена.");
        return Exec("UPDATE Accounts SET Vehicle=?,Kind='Водитель' WHERE Id=?", car, id);
    });
    public void Car(int id, string model, string plate, int k, bool ready) => Run(() =>
    {
        Require(Admin);
        plate = plate.ToUpperInvariant();
        Check(!string.IsNullOrWhiteSpace(model) && model.Length <= 60 && Regex.IsMatch(plate, @"\A[АВЕКМНОРСТУХ][0-9]{3}[АВЕКМНОРСТУХ]{2}[0-9]{2,3}\z"), "Укажите модель и номер вида А123АА18.");
        Check(Scalar("SELECT Id FROM Cars WHERE Plate=? AND Id<>?", plate, id) == null, "Номер уже существует.");
        Check(Scalar("SELECT Id FROM Trips WHERE CarId=? AND Stage IN ('Назначен','В пути')", id) == null, "Машина занята.");
        return id == 0 ? Exec("INSERT INTO Cars(Model,Plate,ClassId,ReadyFlag) VALUES(?,?,?,?)", model, plate, k, ready) : Exec("UPDATE Cars SET Model=?,Plate=?,ClassId=?,ReadyFlag=? WHERE Id=?", model, plate, k, ready, id);
    });
    public void Rate(int id, decimal fee, decimal per) => Run(() =>
    {
        Require(Admin);
        Check(fee >= 0 && per > 0 && fee <= 100000 && per <= 100000 && fee == decimal.Round(fee, 2) && per == decimal.Round(per, 2), "Проверьте цены. Цена за км должна быть положительной.");
        return Exec("UPDATE Rates SET Fee=?,PerKm=? WHERE Id=?", fee, per, id);
    });
}



