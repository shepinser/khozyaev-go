using System.Data;
namespace KhozyaevGo;
public partial class NewOrderForm : Form {
    public NewOrderForm() { InitializeComponent(); }

    private bool ready;
    private void NewOrderForm_Load(object? s,EventArgs e){if(Ui.InDesigner)return;Ui.Run(this,()=>{Ui.Lookup(tariff,Store.ActiveTariffs(),"Title");tariff.SelectedValueChanged+=PriceChanged;distance.ValueChanged+=PriceChanged;ready=true;});}
    private void PriceChanged(object? s,EventArgs e)=>Ui.Run(this,()=>{if(!ready||tariff.SelectedValue is not int id)return;var r=Store.GetTariff(id);decimal boarding=(decimal)r["Boarding"],rate=(decimal)r["PerKm"];priceHint.Text=$"Подача {boarding:N2} руб. + {rate:N2} руб. × расстояние.";cost.Value=distance.Value>0?Math.Min(1000000,Store.Price(boarding,rate,distance.Value)):0;});
    private void save_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{Store.CreateTariffOrder(client.Text,phone.Text,pickup.Text,destination.Text,Ui.Choice(tariff,"тариф"),distance.Value);DialogResult=DialogResult.OK;Close();});
    private void cancel_Click(object? s,EventArgs e)=>Close();

}
