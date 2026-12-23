using System.Data;
namespace KhozyaevGo;
public partial class TariffForm : Form {
    public TariffForm() { InitializeComponent(); }

    private int recordId;
    public TariffForm(int id):this(){recordId=id;}
    private void TariffForm_Load(object? s,EventArgs e){if(Ui.InDesigner)return;Ui.Run(this,()=>{if(recordId==0)return;var r=Store.GetTariff(recordId);title.Text=r["Title"].ToString();boarding.Value=(decimal)r["Boarding"];rate.Value=(decimal)r["PerKm"];active.Checked=(bool)r["IsActive"];});}
    private void save_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{Store.SaveTariff(recordId,title.Text,boarding.Value,rate.Value,active.Checked);DialogResult=DialogResult.OK;Close();});
    private void cancel_Click(object? s,EventArgs e)=>Close();

}
