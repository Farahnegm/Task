using WinForm_Task.Repository;
using WinForm_Task.Services;

namespace WinForm_Task
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IProcessService processService = new ProcessService();
            IProcessRepository repository = new FileRepository();

            
        }
    }
}