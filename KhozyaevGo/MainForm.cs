using System.Data;
namespace KhozyaevGo;
public partial class MainForm : Form {
    public MainForm() { InitializeComponent(); }

    private void MainForm_Load(object? sender,EventArgs e) {
        if(Ui.InDesigner)return;
        Ui.Run(this,()=>{  RefreshAll(); });
    }
    private void RefreshAll(){RefreshOrders();Ui.Bind(driverGrid,Store.Drivers());Ui.Bind(carGrid,Store.Cars());}
    private void RefreshOrders(){Ui.Bind(ordersGrid,Store.Orders());summary.Text="Заказов в списке: "+ordersGrid.Rows.Count+". Дважды щёлкните запись, чтобы открыть.";}
    private void newOrder_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{using var f=new NewOrderForm();if(f.ShowDialog(this)==DialogResult.OK)RefreshAll();});
    private void openOrder_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{using var f=new OrderDetailsForm(Ui.Selected(ordersGrid));f.ShowDialog(this);RefreshAll();});
    private void ordersGrid_DoubleClick(object? s,DataGridViewCellEventArgs e){if(e.RowIndex>=0)openOrder_Click(s,e);}
    private void refreshOrders_Click(object? s,EventArgs e)=>Ui.Run(this,RefreshAll);
    private void driverNew_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{using var f=new DriverForm(0);if(f.ShowDialog(this)==DialogResult.OK)RefreshAll();});
    private void driverEdit_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{using var f=new DriverForm(Ui.Selected(driverGrid));if(f.ShowDialog(this)==DialogResult.OK)RefreshAll();});
    private void driverRefresh_Click(object? s,EventArgs e)=>Ui.Run(this,RefreshAll);
    private void driverGrid_DoubleClick(object? s,DataGridViewCellEventArgs e){if(e.RowIndex>=0)driverEdit_Click(s,e);}
    private void carNew_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{using var f=new CarForm(0);if(f.ShowDialog(this)==DialogResult.OK)RefreshAll();});
    private void carEdit_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{using var f=new CarForm(Ui.Selected(carGrid));if(f.ShowDialog(this)==DialogResult.OK)RefreshAll();});
    private void carRefresh_Click(object? s,EventArgs e)=>Ui.Run(this,RefreshAll);
    private void carGrid_DoubleClick(object? s,DataGridViewCellEventArgs e){if(e.RowIndex>=0)carEdit_Click(s,e);}
    private void close_Click(object? s,EventArgs e)=>Close();

}
