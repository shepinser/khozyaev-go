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
            Exec("UPDATE Trips SET Stage='В пути',DueAt=DateAdd('s',5,DueAt) WHERE Stage='Назначен' AND ClientId IS NOT NULL AND DueAt<=?", DateTime.Now);
            Exec("UPDATE Trips SET Stage='Завершён' WHERE Stage='В пути' AND ClientId IS NOT NULL AND DueAt<=?", DateTime.Now);
            if (user != 0) Check($"{Scalar("SELECT Kind FROM Accounts WHERE Id=?", user)}" == Role, "Роль изменена. Войдите заново.");
            Dispatch(); var result = action(); Dispatch(); tx.Commit(); return result;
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
    public void Register(string nick, string pass, string name, string phone, string model = "", string plate = "", int k = 0)
    {
        Validate(name, phone);
        Check(Regex.IsMatch(nick, @"\A[\p{L}0-9_]{3,32}\z") && name.Length is >= 2 and <= 60 && !string.IsNullOrWhiteSpace(name), "Логин от 3 знаков (буквы, цифры, _), имя от 2.");
        Check(Regex.IsMatch(phone, @"\A(\+7|8)[0-9]{10}\z"), "Телефон в формате +79001234567 или 89001234567.");
        Check(pass.Trim().Length >= 8 && pass.Length <= 100, "Пароль от 8 до 100 знаков.");
        var salt = RandomNumberGenerator.GetBytes(16);
        string digest = Convert.ToBase64String(salt) + "." + Convert.ToBase64String(Hash(pass, salt));
        Run(() =>
        {
            Check(Scalar("SELECT Id FROM Accounts WHERE Nick=?", nick) == null, "Логин уже занят.");
            if (k == 0) return Exec("INSERT INTO Accounts(Nick,Digest,Person,Phone,Kind,ShiftFlag) VALUES(?,?,?,?,?,False)", nick, digest, name, phone, Client);
            SaveCar(0, model, plate, k, true);
            var vehicle = Scalar("SELECT @@IDENTITY");
            return Exec("INSERT INTO Accounts(Nick,Digest,Person,Phone,Kind,ShiftFlag,Vehicle) VALUES(?,?,?,?,?,False,?)", nick, digest, name, phone, Driver, vehicle!);
        });
    }
    const string Free = " FROM Accounts AS a INNER JOIN Cars AS c ON a.Vehicle=c.Id WHERE a.Kind='Водитель' AND a.ShiftFlag=True AND c.ReadyFlag=True AND NOT EXISTS (SELECT * FROM Trips AS t WHERE t.Stage IN ('Назначен','В пути') AND (t.DriverId=a.Id OR t.CarId=c.Id))";
    public DataTable Rates() => Run(() => { return Query("SELECT Id,Title AS [Тариф],Fee AS [Подача],PerKm AS [За км] FROM Rates ORDER BY Id"); });
    public static decimal Price(decimal fee, decimal rate, decimal km) => Math.Round(fee + rate * km, 2, MidpointRounding.AwayFromZero);
    static void Validate(string name, string phone)
    {
        Check(name.Length <= 60 && Regex.IsMatch(name, @"\A[\p{L}-]+( [\p{L}-]+)+\z"), "Введите имя и фамилию через пробел.");
        Check(Regex.IsMatch(phone, @"\A(\+7|8)[0-9]{10}\z"), "Введите телефон в формате +79001234567.");
    }
    // У заказа со смены нет привязки к личному кабинету клиента.
    // Для него DueAt задаёт первый допустимый момент прибытия.
    public sealed record Offer(int Car, int ClassId, string Tariff, string From, string To, int Km, decimal Amount);
    private Offer? pending;
    private string? lastPickup;

    public Offer? OfferRide() => pending = Run<Offer?>(() =>
    {
        Require(Driver);
        var cars = Query("SELECT c.Id,c.ClassId" + Free + " AND a.Id=?", user);
        if (cars.Rows.Count == 0) return null;
        var car = cars.Rows[0];
        var rate = Query("SELECT Fee,PerKm,Title FROM Rates WHERE Id=?", car[1]).Rows[0];
        string[] places = { "ул. Ленина, 8", "ул. Пушкинская, 42", "ул. Кирова, 14",
            "ул. Молодёжная, 25", "Центральная площадь", "Железнодорожный вокзал",
            "ул. Советская, 10", "ул. Удмуртская, 77", "ул. Лесная, 16", "ул. Мира, 3" };
        int start = Random.Shared.Next(places.Length);
        if (places[start] == lastPickup) start = (start + 1) % places.Length;
        lastPickup = places[start];
        int end = (start + Random.Shared.Next(1, places.Length)) % places.Length;
        int km = Random.Shared.Next(1, 41);
        decimal price = Price((decimal)rate[0], (decimal)rate[1], km);
        return new Offer((int)car[0], (int)car[1], (string)rate[2], places[start], places[end], km, price);
    });

    public void SkipRide() => pending = null;

    public void AcceptRide(Offer offer)
    {
        Run(() =>
        {
            Require(Driver);
            Check(ReferenceEquals(pending, offer), "Предложение уже недоступно.");
            var cars = Query("SELECT c.Id,c.ClassId" + Free + " AND a.Id=?", user);
            Check(cars.Rows.Count == 1 && (int)cars.Rows[0][0] == offer.Car
                && (int)cars.Rows[0][1] == offer.ClassId, "Машина или смена недоступна.");
            var rate = Query("SELECT Fee,PerKm FROM Rates WHERE Id=?", offer.ClassId).Rows[0];
            Check(Price((decimal)rate[0], (decimal)rate[1], offer.Km) == offer.Amount,
                "Тариф изменился. Дождитесь следующего заказа.");
            var now = DateTime.Now;
            return Exec("INSERT INTO Trips(DriverId,CarId,ClassId,Pickup,Dest,Km,Amount,Stage,CreatedAt,DueAt) " +
                "VALUES(?,?,?,?,?,?,?,'Назначен',?,?)", user, offer.Car, offer.ClassId, offer.From, offer.To,
                offer.Km, offer.Amount, now, now.AddSeconds(5));
        });
        pending = null;
    }

    public (int Id, string Stage, DateTime Due, decimal Amount, string Route)? CurrentRide() =>
        Run<(int, string, DateTime, decimal, string)?>(() =>
        {
            Require(Driver);
            var rows = Query("SELECT Id,Stage,DueAt,Amount,Pickup,Dest FROM Trips WHERE DriverId=? " +
                "AND ClientId IS NULL AND Stage IN ('Назначен','В пути')", user).Rows;
            if (rows.Count == 0) return null;
            var r = rows[0];
            return ((int)r[0], (string)r[1], (DateTime)r[2], (decimal)r[3], r[4] + " → " + r[5]);
        });

    public void Arrive(int id) => Run(() =>
    {
        Require(Driver);
        int count = Exec("UPDATE Trips SET Stage='В пути' WHERE Id=? AND DriverId=? " +
            "AND ClientId IS NULL AND Stage='Назначен' AND DueAt<=?", id, user, DateTime.Now);
        Check(count == 1, "Дождитесь подачи машины или обновите список.");
        return count;
    });

    public decimal Finish(int id) => Run(() =>
    {
        Require(Driver);
        int count = Exec("UPDATE Trips SET Stage='Завершён',DueAt=NULL WHERE Id=? AND DriverId=? " +
            "AND ClientId IS NULL AND Stage='В пути'", id, user);
        Check(count == 1, "Эту поездку уже завершили или она ещё не началась.");
        return (decimal)Scalar("SELECT Amount FROM Trips WHERE Id=?", id)!;
    });


    void Dispatch()
    {
        foreach (DataRow row in Query("SELECT Id,ClassId FROM Trips WHERE Stage='Ожидает' ORDER BY Id").Rows)
        {
            var pairs = Query("SELECT a.Id,c.Id AS AutoId" + Free + " AND c.ClassId=?", row[1]);
            if (pairs.Rows.Count == 0) continue;
            var pair = pairs.Rows[Random.Shared.Next(pairs.Rows.Count)];
            Exec("UPDATE Trips SET DriverId=?,CarId=?,Stage='Назначен',DueAt=? WHERE Id=? AND Stage='Ожидает'", pair[0], pair[1], DateTime.Now.AddSeconds(5), row[0]);
        }
    }
    public void Order(string from, string to, int k, int km, decimal expected) => Run(() =>
    {
        Require(Client);
        Check(!string.IsNullOrWhiteSpace(from) && !string.IsNullOrWhiteSpace(to) && from.Length <= 100 && to.Length <= 100 && !from.Trim().Equals(to.Trim(), StringComparison.OrdinalIgnoreCase), "Введите два разных адреса.");
        Check(km >= 1 && km <= 40, "Неверная длина маршрута.");
        Check(Scalar("SELECT Id FROM Trips WHERE ClientId=? AND Stage IN ('Ожидает','Назначен','В пути')", user) == null, "У вас уже есть активный заказ.");
        var r = Query("SELECT Fee,PerKm FROM Rates WHERE Id=?", k).Rows[0];
        var total = Price((decimal)r[0], (decimal)r[1], km);
        Check(total == expected, "Цена изменилась. Откройте заказ заново.");
        return Exec("INSERT INTO Trips(ClientId,ClassId,Pickup,Dest,Km,Amount,Stage,CreatedAt) VALUES(?,?,?,?,?,?,'Ожидает',?)", user, k, from, to, km, total, DateTime.Now);
    });
    public DataTable Trips() => Run(() =>
    {
        Check(user > 0, "Войдите.");
        string where = Role == Admin ? "" : Role == Client ? " WHERE t.ClientId=" + user : " WHERE t.DriverId=" + user;
        var data = Query("SELECT t.Id,t.CreatedAt AS [Дата],t.Pickup AS [Откуда],t.Dest AS [Куда],r.Title AS [Тариф],t.Km AS [Км],t.Amount AS [Сумма],t.Stage AS [Статус],a.Person AS [Водитель],c.Model AS [Автомобиль],c.Plate AS [Госномер],(SELECT Stars FROM Reviews WHERE TripId=t.Id) AS [Оценка], (SELECT Feedback FROM Reviews WHERE TripId=t.Id) AS [Отзыв], (SELECT Person FROM Accounts WHERE Id=t.ClientId) AS [Клиент] FROM ((Trips AS t INNER JOIN Rates AS r ON t.ClassId=r.Id) LEFT JOIN Accounts AS a ON t.DriverId=a.Id) LEFT JOIN Cars AS c ON t.CarId=c.Id" + where + " ORDER BY t.Id DESC");
        if (Role == Client) data.Columns.Remove("Клиент");
        else foreach (DataRow row in data.Rows)
            if (row["Клиент"] is DBNull) row["Клиент"] = "Пассажир";
        if (Role == Driver) data.Columns.Remove("Водитель");
        return data;
    });
    public void Cancel(int id) => Run(() =>
    {
        Require(Client);
        int n = Exec("UPDATE Trips SET Stage='Отменён' WHERE Id=? AND ClientId=? AND Stage IN ('Ожидает','Назначен')", id, user);
        Check(n == 1, "Поездка уже началась или заказ закрыт."); return n;
    });
    bool Busy(int id) => Scalar("SELECT Id FROM Trips WHERE DriverId=? AND Stage IN ('Назначен','В пути')", id) != null;
    public bool Shift() => Run(() => { Require(Driver); return Convert.ToBoolean(Scalar("SELECT ShiftFlag FROM Accounts WHERE Id=?", user)); });
    public void ChangeShift(bool value, int id = 0) => Run(() =>
    {
        if (id == 0) { Require(Driver); id = user; } else Require(Admin);
        Check(!Busy(id), "Дождитесь окончания поездки.");
        return Exec("UPDATE Accounts SET ShiftFlag=? WHERE Id=? AND Kind='Водитель'", value, id);
    });
    public DataTable Drivers() => Run(() =>
    {
        Check(user > 0, "Войдите.");
        var t = Query("SELECT a.Id,a.Person AS [Имя и фамилия],c.Model AS [Автомобиль],c.Plate AS [Госномер],r.Title AS [Тариф],a.ShiftFlag AS [На смене],a.Phone AS [Телефон],a.Vehicle AS CarKey FROM (Accounts AS a INNER JOIN Cars AS c ON a.Vehicle=c.Id) INNER JOIN Rates AS r ON c.ClassId=r.Id ORDER BY a.Person");
        if (Role != Admin) { t.Columns.Remove("Телефон"); t.Columns.Remove("CarKey"); t.Columns.Remove("На смене"); }
        t.Columns.Add("Рейтинг");
        foreach (DataRow row in t.Rows) row["Рейтинг"] = Average((int)row[0]);
        return t;
    });
    public DataTable Clients() => Run(() => { Require(Admin); return Query("SELECT Id,Person AS [Имя и фамилия],Phone AS [Телефон],Nick AS [Логин] FROM Accounts WHERE Kind='Клиент' ORDER BY Person"); });
    public void Edit(int id, string name, string phone) => Run(() =>
    {
        Require(Admin); Validate(name, phone);
        return Exec("UPDATE Accounts SET Person=?,Phone=? WHERE Id=? AND Kind<>'Администратор'", name, phone, id);
    });
    public DataTable Cars() => Run(() => { Require(Admin); return Query("SELECT c.Id,c.Model AS [Автомобиль],c.Plate AS [Госномер],r.Title AS [Тариф],IIf(c.ReadyFlag,'Исправен','В ремонте') AS [Состояние],a.Person AS [Водитель] FROM (Cars AS c INNER JOIN Rates AS r ON c.ClassId=r.Id) LEFT JOIN Accounts AS a ON c.Id=a.Vehicle ORDER BY c.Id"); });
    public string Summary() => Run(() =>
    {
        Check(Role == Admin || Role == Driver, "Недостаточно прав.");
        var row = Query("SELECT Count(*),Sum(Amount) FROM Trips WHERE Stage='Завершён'" + (Role == Driver ? " AND DriverId=" + user : "")).Rows[0];
        return $"Поездок: {row[0]}    " + (Role == Admin ? "Выручка" : "Заработок") + $": {(row[1] is DBNull ? 0 : row[1]):N2} ₽";
    });

    public void Review(int id, int stars, string comment) => Run(() =>
    {
        Require(Client);
        Check(stars >= 1 && stars <= 5 && comment.Length <= 200, "Оценка от 1 до 5, комментарий до 200 знаков.");
        Check(Scalar("SELECT Id FROM Trips WHERE Id=? AND ClientId=? AND Stage='Завершён'", id, user) != null, "Нужна своя завершённая поездка.");
        Check(Scalar("SELECT TripId FROM Reviews WHERE TripId=?", id) == null, "Оценка уже есть.");
        return Exec("INSERT INTO Reviews(TripId,Stars,Feedback) VALUES(?,?,?)", id, stars, comment);
    });
    public string Rating() => Run(() => { Require(Driver); return Average(user); });
    string Average(int driver)
    {
        var avg = Scalar("SELECT Avg(v.Stars) FROM Reviews AS v INNER JOIN Trips AS t ON v.TripId=t.Id WHERE t.DriverId=?", driver);
        return avg is null or DBNull ? "Нет оценок" : "Рейтинг: " + Convert.ToDouble(avg).ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
    }
    public void Car(int id, string model, string plate, int k, bool ready) => Run(() =>
    {
        Require(Admin); return SaveCar(id, model, plate, k, ready);
    });
    int SaveCar(int id, string model, string plate, int k, bool ready)
    {
        plate = Regex.Replace(plate.ToUpperInvariant(), @"\s+", "");
        const string latin = "ABEKMHOPCTYX";
        const string russian = "АВЕКМНОРСТУХ";
        for (int i = 0; i < latin.Length; i++) plate = plate.Replace(latin[i], russian[i]);
        Check(!string.IsNullOrWhiteSpace(model) && model.Length <= 60 && Regex.IsMatch(plate, @"\A[АВЕКМНОРСТУХ][0-9]{3}[АВЕКМНОРСТУХ]{2}[0-9]{2,3}\z"), "Укажите модель и номер вида А123АА18.");
        Check(Scalar("SELECT Id FROM Cars WHERE Plate=? AND Id<>?", plate, id) == null, "Номер уже существует.");
        Check(Scalar("SELECT Id FROM Trips WHERE CarId=? AND Stage IN ('Назначен','В пути')", id) == null, "Машина занята.");
        return id == 0 ? Exec("INSERT INTO Cars(Model,Plate,ClassId,ReadyFlag) VALUES(?,?,?,?)", model, plate, k, ready) : Exec("UPDATE Cars SET Model=?,Plate=?,ClassId=?,ReadyFlag=? WHERE Id=?", model, plate, k, ready, id);
    }
    public void Rate(int id, decimal fee, decimal per) => Run(() =>
    {
        Require(Admin);
        Check(fee >= 0 && per > 0 && fee <= 100000 && per <= 100000 && fee == decimal.Round(fee, 2) && per == decimal.Round(per, 2), "Проверьте цены. Цена за км должна быть положительной.");
        return Exec("UPDATE Rates SET Fee=?,PerKm=? WHERE Id=?", fee, per, id);
    });
}



