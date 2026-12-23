using System.Data;
namespace KhozyaevGo;
public partial class DriverForm : Form {
    public DriverForm() { InitializeComponent(); }

    private int recordId;
    public DriverForm(int id):this(){recordId=id;}
    private void DriverForm_Load(object? s,EventArgs e){if(Ui.InDesigner)return;Ui.Run(this,()=>{if(recordId==0)return;var r=Store.GetDriver(recordId);fullName.Text=r["FullName"].ToString();phone.Text=r["Phone"].ToString();license.Text=r["LicenseNumber"].ToString();active.Checked=(bool)r["IsActive"];if((bool)r["IsBusy"]){fullName.Enabled=phone.Enabled=license.Enabled=active.Enabled=save.Enabled=false;}});}
    private void save_Click(object? s,EventArgs e)=>Ui.Run(this,()=>{Store.SaveDriver(recordId,fullName.Text,phone.Text,license.Text,active.Checked);DialogResult=DialogResult.OK;Close();});
    private void cancel_Click(object? s,EventArgs e)=>Close();

}
