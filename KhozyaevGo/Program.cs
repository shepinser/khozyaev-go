namespace KhozyaevGo;
internal static class Program {
    [STAThread] static void Main() {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_,e)=>Ui.Error(null,e.Exception);
        try { Application.Run(new MainForm()); } catch(Exception ex){Ui.Error(null,ex);}
    }
}
