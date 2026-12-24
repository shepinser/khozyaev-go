using System.Data;
namespace KhozyaevGo;

public partial class DriverForm : Form
{
    private Store db = null!;
    private System.Windows.Forms.Timer? clock;
    private DateTime? next;
    private DateTime due;
    private int current;
    private Store.Offer? offer;
    private bool onShift;
    private string snapshot = "";
    private string receipt = "";

    public DriverForm() { InitializeComponent(); }
    internal DriverForm(Store store) : this() { db = store; }

    private void Opened(object? sender, EventArgs e)
    {
        if (db == null) return;
        try
        {
            RefreshTrips(true);
            components ??= new System.ComponentModel.Container();
            clock = new System.Windows.Forms.Timer(components) { Interval = 400 };
            clock.Tick += Tick;
            clock.Start();
        }
        catch (Exception ex) { Program.Error(ex); Close(); }
    }

    private void Tick(object? sender, EventArgs e)
    {
        if (!Enabled) return;
        try
        {
            if (next.HasValue && DateTime.Now >= next.Value)
            {
                next = null;
                offer = db.OfferRide();
                if (offer == null) receipt = "Нет доступной машины. Проверьте смену и состояние автомобиля.";
                RefreshTrips(true);
            }
            else RefreshTrips(false);
        }
        catch (Exception ex) { clock?.Stop(); Program.Error(ex); Close(); }
    }

    private void RefreshTrips(bool force)
    {
        var table = db.Trips();
        bool active = db.Shift();
        string state = string.Join("\n", table.Rows.Cast<DataRow>().Select(r => string.Join("|", r.ItemArray)));
        if (force || state != snapshot || active != onShift)
        {
            if (active != onShift) receipt = "";
            snapshot = state;
            onShift = active;
            Program.Fill(trips, table);
            trips0.Text = active ? "Закончить смену" : "Начать смену";
            status.Text = db.Person + (active ? "   •   На смене" : "   •   Вне смены")
                + "   •   " + db.Rating() + "   •   " + db.Summary();
            var ride = db.CurrentRide();
            bool busy = table.Select("Статус='Назначен' OR Статус='В пути'").Length > 0;
            trips0.Enabled = !busy;
            current = ride?.Id ?? 0;
            arrive.Visible = ride?.Stage == "Назначен";
            finish.Visible = ride?.Stage == "В пути";
            if (busy || !active) { offer = null; db.SkipRide(); }
            if (offer is { } proposal)
            {
                next = null;
                arrive.Visible = finish.Visible = true;
                arrive.Enabled = true;
                arrive.Text = "Взять";
                finish.Text = "Пропустить";
                route.Text = $"{proposal.From} → {proposal.To}     •     {proposal.Tariff}     •     {proposal.Km} км     •     {proposal.Amount:N2} ₽";
                hint.Text = "Новый заказ";
            }
            else if (ride is { } job)
            {
                next = null;
                receipt = "";
                due = job.Due;
                finish.Text = "Завершить заказ";
                route.Text = job.Route + $"     •     {job.Amount:N2} ₽";
                hint.Text = job.Stage == "Назначен" ? "Заказ принят" : "Поездка началась";
            }
            else
            {
                route.Text = "";
                if (!active || busy) next = null;
                else next ??= DateTime.Now.AddSeconds(Random.Shared.Next(6, 11));
                hint.Text = !active ? "Смена завершена" : busy ? "Заказ клиента выполняется автоматически"
                    : receipt.Length > 0 ? receipt : "Ищем заказ…";
            }
        }
        if (current != 0)
        {
            int seconds = Math.Max(0, (int)Math.Ceiling((due - DateTime.Now).TotalSeconds));
            arrive.Enabled = seconds == 0;
            arrive.Text = seconds == 0 ? "Подъехал" : $"Подъехал (через {seconds} с)";
        }
    }

    private void RunAction(Action action)
    {
        clock?.Stop();
        try { action(); RefreshTrips(true); }
        catch (Exception ex) { Program.Error(ex); }
        finally { clock?.Start(); }
    }
    private void refresh_Click(object? sender, EventArgs e) => RunAction(() => { receipt = ""; });
    private void trips0_Click(object? sender, EventArgs e) => RunAction(() => db.ChangeShift(!onShift));
    private void arrive_Click(object? sender, EventArgs e) => RunAction(() =>
    {
        if (offer is not { } proposal) { db.Arrive(current); return; }
        offer = null;
        try { db.AcceptRide(proposal); }
        catch (InvalidOperationException ex) { db.SkipRide(); receipt = ex.Message; }
    });
    private void finish_Click(object? sender, EventArgs e) => RunAction(() =>
    {
        if (offer != null)
        {
            db.SkipRide();
            offer = null;
            receipt = "Заказ пропущен. Ищем следующий…";
            return;
        }
        decimal amount = db.Finish(current);
        receipt = $"Начислено {amount:N2} ₽. Ищем следующий заказ…";
    });
}
