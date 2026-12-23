using System.Data;
namespace KhozyaevGo;
public partial class CarForm : Form {
    public CarForm() { InitializeComponent(); }

    private int recordId;
    public CarForm(int id):this(){recordId=id;}
    private void CarForm_Load(object? s,EventArgs e){if(Ui.InDesigner)return;Ui.Run(this,()=>{if(recordId==0)return;var r=Store.GetCar(recordId);model.Text=r["Model"].ToString();plate.Text=r["Plate"].ToString();active.Checked=(bool)r["IsActive"];if((bool)r["IsBusy"]){model.Enabled=plate.Enabled=active.Enabled=save.Enabled=false;}});}
    private void save_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{Store.SaveCar(recordId,model.Text,plate.Text,active.Checked);DialogResult=DialogResult.OK;Close();});
    private void cancel_Click(object? s,EventArgs e)=>Close();

}
