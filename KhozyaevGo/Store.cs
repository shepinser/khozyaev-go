using System.Data;
using System.Data.OleDb;
using System.Text.RegularExpressions;

namespace KhozyaevGo;

public static class Store
{
    public static string Required(string value, string name, int max=100) {
        value=value.Trim(); if (value.Length==0) throw new InvalidOperationException("Заполните поле «"+name+"».");
        if (value.Length>max) throw new InvalidOperationException("Поле «"+name+"»: не более "+max+" символов.");
        return value;
    }
    public static string Phone(string text) {
        text=Required(text,"Телефон",25);
        if (!Regex.IsMatch(text,@"^\+?[\d\s()\-]+$") || Regex.Replace(text,@"\D","").Length is <10 or >12)
            throw new InvalidOperationException("Укажите телефон из 10–12 цифр. Допустимы +, пробелы, скобки и дефисы.");
        return text;
    }
    public static DataTable Drivers() => Db.Read("SELECT Id, FullName AS [ФИО], Phone AS [Телефон], LicenseNumber AS [Удостоверение], IIF(IsActive, 'Допущен', 'Не допущен') AS [Допуск], IIF(IsBusy,'Занят','Свободен') AS [Занятость] FROM Drivers ORDER BY FullName");
    public static DataTable Cars() => Db.Read("SELECT Id, Model AS [Автомобиль], Plate AS [Госномер], IIF(IsActive,'Исправен','Не допускается') AS [Состояние], IIF(IsBusy,'Занят','Свободен') AS [Занятость] FROM Cars ORDER BY Model, Plate");
    public static DataTable FreeDrivers() => Db.Read("SELECT Id, FullName FROM Drivers WHERE IsActive=True AND IsBusy=False ORDER BY FullName");
    public static DataTable FreeCars() => Db.Read("SELECT Id, Model & ' · ' & Plate AS Caption FROM Cars WHERE IsActive=True AND IsBusy=False ORDER BY Model,Plate");
    public static DataRow GetDriver(int id) => One("SELECT * FROM Drivers WHERE Id=?",id);
    public static DataRow GetCar(int id) => One("SELECT * FROM Cars WHERE Id=?",id);
    public static DataRow GetOrder(int id) => One("SELECT * FROM Orders WHERE Id=?",id);
    public static DataRow One(string sql, params object?[] values) {
        var t=Db.Read(sql,values); if (t.Rows.Count==0) throw new InvalidOperationException("Запись больше не существует. Обновите список."); return t.Rows[0];
    }
    public static void SaveDriver(int id,string name,string phone,string license,bool active) {
        name=Required(name,"ФИО",100);phone=Phone(phone);license=Required(license,"Удостоверение",20).ToUpperInvariant();
        Db.Transaction((c,tx)=>{
            if (id==0) Db.Execute(c,tx,"INSERT INTO Drivers (FullName,Phone,LicenseNumber,IsActive,IsBusy) VALUES (?,?,?,?,False)",name,phone,license,active);
            else if (Db.Execute(c,tx,"UPDATE Drivers SET FullName=?,Phone=?,LicenseNumber=?,IsActive=? WHERE Id=? AND IsBusy=False",name,phone,license,active,id)!=1)
                throw new InvalidOperationException("Водитель занят поездкой. Редактирование доступно после её завершения или отмены.");
            return 0;
        });
    }
    public static void SaveCar(int id,string model,string plate,bool active) {
        model=Required(model,"Автомобиль",80);plate=Required(plate,"Госномер",12).ToUpperInvariant().Replace(" ","");
        if (!Regex.IsMatch(plate,@"^[АВЕКМНОРСТУХABEKMHOPCTYX]\d{3}[АВЕКМНОРСТУХABEKMHOPCTYX]{2}\d{2,3}$"))
            throw new InvalidOperationException("Госномер: например А123ВС77. Используйте допустимые буквы и 2–3 цифры региона.");
        plate=plate.Replace('A','А').Replace('B','В').Replace('E','Е').Replace('K','К').Replace('M','М').Replace('H','Н').Replace('O','О').Replace('P','Р').Replace('C','С').Replace('T','Т').Replace('Y','У').Replace('X','Х');
        Db.Transaction((c,tx)=>{
            if (id==0) Db.Execute(c,tx,"INSERT INTO Cars (Model,Plate,IsActive,IsBusy) VALUES (?,?,?,False)",model,plate,active);
            else if (Db.Execute(c,tx,"UPDATE Cars SET Model=?,Plate=?,IsActive=? WHERE Id=? AND IsBusy=False",model,plate,active,id)!=1)
                throw new InvalidOperationException("Автомобиль занят поездкой. Редактирование доступно после её завершения или отмены.");
            return 0;
        });
    }
    public static int CreateOrder(string client,string phone,string pickup,string destination,decimal cost) {
        client=Required(client,"Клиент",100);phone=Phone(phone);pickup=Required(pickup,"Откуда",200);destination=Required(destination,"Куда",200);
        if (pickup.Equals(destination,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Адреса отправления и назначения должны различаться.");
        if (cost<=0 || cost>1000000) throw new InvalidOperationException("Стоимость должна быть больше нуля и не превышать 1 000 000 рублей.");
        return Db.Transaction((c,tx)=>{
            Db.Execute(c,tx,"INSERT INTO Orders (CreatedAt,ClientName,Phone,Pickup,Destination,Cost,Status) VALUES (?,?,?,?,?,?,?)",DateTime.Now,client,phone,pickup,destination,cost,"Новый");
            return Db.NewId(c,tx);
        });
    }
    public static void Assign(int id,int driver,int car) {
        Db.Transaction((c,tx)=>{
            if (Db.Execute(c,tx,"UPDATE Drivers SET IsBusy=True WHERE Id=? AND IsActive=True AND IsBusy=False",driver)!=1)
                throw new InvalidOperationException("Водитель уже занят или не допущен к работе. Обновите заказ.");
            if (Db.Execute(c,tx,"UPDATE Cars SET IsBusy=True WHERE Id=? AND IsActive=True AND IsBusy=False",car)!=1)
                throw new InvalidOperationException("Автомобиль уже занят или недоступен. Обновите заказ.");
            if (Db.Execute(c,tx,"UPDATE Orders SET DriverId=?,CarId=?,Status='Назначен' WHERE Id=? AND Status='Новый'",driver,car,id)!=1)
                throw new InvalidOperationException("Заказ уже изменён. Обновите его состояние.");
            return 0;
        });
    }
    public static void Start(int id) {
        if (Db.Execute("UPDATE Orders SET Status='Выполняется' WHERE Id=? AND Status='Назначен'",id)!=1)
            throw new InvalidOperationException("Начать можно только назначенную поездку. Обновите заказ.");
    }
    public static void Close(int id,bool cancel) {
        Db.Transaction((c,tx)=>{
            int? driver=null,car=null;string state;
            using (var cmd=Db.Command(c,tx,"SELECT DriverId,CarId,Status FROM Orders WHERE Id=?",id)) {
                using var r=cmd.ExecuteReader();if(r==null||!r.Read()) throw new InvalidOperationException("Заказ не найден.");
                driver=r.IsDBNull(0)?null:r.GetInt32(0);car=r.IsDBNull(1)?null:r.GetInt32(1);state=r.GetString(2);
            }
            if (cancel ? state is "Завершён" or "Отменён" : state!="Выполняется")
                throw new InvalidOperationException(cancel?"Этот заказ уже закрыт.":"Завершить можно только выполняемую поездку.");
            if (Db.Execute(c,tx,"UPDATE Orders SET Status=?,ClosedAt=? WHERE Id=? AND Status=?",cancel?"Отменён":"Завершён",DateTime.Now,id,state)!=1)
                throw new InvalidOperationException("Состояние заказа изменилось. Обновите список.");
            if(driver!=null) Db.Execute(c,tx,"UPDATE Drivers SET IsBusy=False WHERE Id=?",driver.Value);
            if(car!=null) Db.Execute(c,tx,"UPDATE Cars SET IsBusy=False WHERE Id=?",car.Value);
            return 0;
        });
    }
    public static DataTable Orders() => Db.Read(@"SELECT o.Id, o.CreatedAt AS [Создан],o.ClientName AS [Клиент],o.Phone AS [Телефон],o.Pickup AS [Откуда],o.Destination AS [Куда],d.FullName AS [Водитель],c.Plate AS [Автомобиль],o.Cost AS [Стоимость],o.Status AS [Статус]
        FROM (Orders AS o LEFT JOIN Drivers AS d ON o.DriverId=d.Id) LEFT JOIN Cars AS c ON o.CarId=c.Id ORDER BY o.Id DESC");

    public static DataTable Tariffs() => Db.Read("SELECT Id, Title AS [Тариф], Boarding AS [Подача], PerKm AS [За км], IIF(IsActive,'Действует','Архив') AS [Состояние] FROM Tariffs ORDER BY Id");
    public static DataTable ActiveTariffs() => Db.Read("SELECT Id, Title FROM Tariffs WHERE IsActive=True ORDER BY Id");
    public static DataRow GetTariff(int id) => One("SELECT * FROM Tariffs WHERE Id=?",id);
    public static void SaveTariff(int id,string title,decimal boarding,decimal perKm,bool active) {
        title=Required(title,"Название тарифа",60);
        if (boarding<0||boarding>10000||perKm<=0||perKm>10000) throw new InvalidOperationException("Подача: 0–10 000 руб.; километр: больше 0 и не более 10 000 руб.");
        if(id==0) Db.Execute("INSERT INTO Tariffs (Title,Boarding,PerKm,IsActive) VALUES (?,?,?,?)",title,boarding,perKm,active);
        else Db.Execute("UPDATE Tariffs SET Title=?,Boarding=?,PerKm=?,IsActive=? WHERE Id=?",title,boarding,perKm,active,id);
    }
    public static decimal Price(decimal boarding,decimal perKm,decimal distance) {
        if(distance<=0||distance>1000) throw new InvalidOperationException("Расстояние должно быть больше нуля и не превышать 1 000 км.");
        return decimal.Round(boarding+perKm*distance,2,MidpointRounding.AwayFromZero);
    }
    public static int CreateTariffOrder(string client,string phone,string pickup,string destination,int tariff,decimal distance) {
        client=Required(client,"Клиент",100);phone=Phone(phone);pickup=Required(pickup,"Откуда",200);destination=Required(destination,"Куда",200);
        if(pickup.Equals(destination,StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Адреса отправления и назначения должны различаться.");
        return Db.Transaction((c,tx)=>{
            decimal boarding,rate;
            using(var cmd=Db.Command(c,tx,"SELECT Boarding,PerKm FROM Tariffs WHERE Id=? AND IsActive=True",tariff)) {
                using var r=cmd.ExecuteReader();if(r==null||!r.Read())throw new InvalidOperationException("Тариф больше не действует. Откройте создание заказа заново.");
                boarding=r.GetDecimal(0);rate=r.GetDecimal(1);
            }
            decimal cost=Price(boarding,rate,distance);
            if(cost>1000000) throw new InvalidOperationException("Стоимость превышает 1 000 000 рублей. Уточните тариф или расстояние.");
            Db.Execute(c,tx,"INSERT INTO Orders (CreatedAt,ClientName,Phone,Pickup,Destination,Cost,Status,TariffId,DistanceKm,BoardingSnapshot,RateSnapshot) VALUES (?,?,?,?,?,?,?,?,?,?,?)",DateTime.Now,client,phone,pickup,destination,cost,"Новый",tariff,distance,boarding,rate);
            return Db.NewId(c,tx);
        });
    }
    public static DataTable FindOrders(string text,string status) {
        text=text.Trim();string sql=@"SELECT o.Id,o.CreatedAt AS [Создан],o.ClientName AS [Клиент],o.Phone AS [Телефон],o.Pickup AS [Откуда],o.Destination AS [Куда],d.FullName AS [Водитель],c.Plate AS [Автомобиль],o.Cost AS [Стоимость],o.Status AS [Статус]
        FROM (Orders AS o LEFT JOIN Drivers AS d ON o.DriverId=d.Id) LEFT JOIN Cars AS c ON o.CarId=c.Id WHERE 1=1";
        var args=new List<object?>();
        if(text.Length>0){string term="%"+text.Replace("[","[[]").Replace("%","[%]").Replace("_","[_]")+"%";
            sql+=" AND (o.ClientName LIKE ? OR o.Phone LIKE ? OR o.Pickup LIKE ? OR o.Destination LIKE ?)";args.AddRange(new[]{term,term,term,term});}
        if(status!="Все"){sql+=" AND o.Status=?";args.Add(status);}
        return Db.Read(sql+" ORDER BY o.Id DESC",args.ToArray());
    }
    public static DataTable Report(DateTime from,DateTime to) {
        if(to.Date<from.Date) throw new InvalidOperationException("Дата окончания должна быть не раньше даты начала.");
        return Db.Read(@"SELECT d.FullName AS [Водитель],Count(o.Id) AS [Завершено поездок],Sum(o.Cost) AS [Выручка],Avg(o.Cost) AS [Средний чек]
            FROM Orders AS o INNER JOIN Drivers AS d ON o.DriverId=d.Id
            WHERE o.Status='Завершён' AND o.ClosedAt>=? AND o.ClosedAt<? GROUP BY d.FullName ORDER BY Sum(o.Cost) DESC",from.Date,to.Date.AddDays(1));
    }
}
