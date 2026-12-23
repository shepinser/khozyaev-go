using System.Data;
namespace KhozyaevGo;
public partial class OrderDetailsForm : Form {
    public OrderDetailsForm() { InitializeComponent(); }

    private int orderId;
    public OrderDetailsForm(int id):this(){orderId=id;}
    private void OrderDetailsForm_Load(object? s,EventArgs e){if(Ui.InDesigner||orderId==0)return;Ui.Run(this,RefreshOrder);}
    private void RefreshOrder(){
        var r=Store.GetOrder(orderId);string state=r["Status"].ToString()!;
        string assignedDriver=r.IsNull("DriverId")?"не назначен":Store.GetDriver((int)r["DriverId"])["FullName"].ToString()!;
        string assignedCar=r.IsNull("CarId")?"не назначен":Store.GetCar((int)r["CarId"])["Plate"].ToString()!;
        details.Text=$"Заказ № {orderId} • {state}\nСоздан: {r["CreatedAt"]:dd.MM.yyyy HH:mm}\nКлиент: {r["ClientName"]}, {r["Phone"]}\nОткуда: {r["Pickup"]}\nКуда: {r["Destination"]}\nСтоимость: {r["Cost"]:N2} руб.\nВодитель: {assignedDriver}\nАвтомобиль: {assignedCar}";
        bool fresh=state=="Новый";
        if(fresh){Ui.Lookup(driver,Store.FreeDrivers(),"FullName");Ui.Lookup(car,Store.FreeCars(),"Caption");}
        else {driver.DataSource=null;driver.Items.Clear();driver.Items.Add(assignedDriver);driver.SelectedIndex=0;car.DataSource=null;car.Items.Clear();car.Items.Add(assignedCar);car.SelectedIndex=0;}
        driver.Enabled=car.Enabled=assign.Enabled=fresh;start.Enabled=state=="Назначен";complete.Enabled=state=="Выполняется";cancelOrder.Enabled=state is "Новый" or "Назначен" or "Выполняется";
    }
    private void assign_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{Store.Assign(orderId,Ui.Choice(driver,"водителя"),Ui.Choice(car,"автомобиль"));RefreshOrder();});
    private void start_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{Store.Start(orderId);RefreshOrder();});
    private void complete_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{if(MessageBox.Show(this,"Завершить поездку?","ХозяевGo",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;Store.Close(orderId,false);RefreshOrder();});
    private void cancelOrder_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{if(MessageBox.Show(this,"Отменить заказ?","ХозяевGo",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;Store.Close(orderId,true);RefreshOrder();});
    private void refresh_Click(object? s,EventArgs e)=>Ui.Run(this,RefreshOrder);
    private void close_Click(object? s,EventArgs e)=>Close();

}
