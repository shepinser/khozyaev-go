using System.Data;
namespace KhozyaevGo;
public partial class NewOrderForm : Form {
    public NewOrderForm() { InitializeComponent(); }

    private void save_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{Store.CreateOrder(client.Text,phone.Text,pickup.Text,destination.Text,cost.Value);DialogResult=DialogResult.OK;Close();});
    private void cancel_Click(object? s,EventArgs e)=>Close();

}
