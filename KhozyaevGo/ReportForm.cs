using System.Data;
namespace KhozyaevGo;
public partial class ReportForm : Form {
    public ReportForm() { InitializeComponent(); }

    private void ReportForm_Load(object? s,EventArgs e){if(Ui.InDesigner)return;fromDate.Value=new DateTime(DateTime.Today.Year,DateTime.Today.Month,1);toDate.Value=DateTime.Today;Ui.Run(this,RefreshReport);}
    private void RefreshReport(){var t=Store.Report(fromDate.Value,toDate.Value);Ui.Bind(reportGrid,t);int count=0;decimal revenue=0;foreach(DataRow r in t.Rows){count+=Convert.ToInt32(r["Завершено поездок"]);revenue+=Convert.ToDecimal(r["Выручка"]);}totals.Text=$"Завершено поездок: {count}. Выручка: {revenue:N2} руб. Средний чек: {(count==0?0:revenue/count):N2} руб.\nОтчёт учитывает только завершённые поездки по дате завершения, включая обе выбранные даты.";}
    private void calculate_Click(object? s,EventArgs e)=>Ui.Run(this,RefreshReport);
    private void reportGrid_DoubleClick(object? s,DataGridViewCellEventArgs e){}
    private void close_Click(object? s,EventArgs e)=>Close();

}
