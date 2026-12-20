using System;
using System.IO;
using System.Windows.Forms;
using RequestAccountingSystem.Search;

namespace RequestAccountingSystem
{
    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s,e) => { Fatal(e.Exception); Application.Exit(); };
            AppDomain.CurrentDomain.UnhandledException += (s,e) => Fatal((Exception)e.ExceptionObject);
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                if (args.Length == 0) Application.Run(new Form1());
                else RunScenario(args);
                return Environment.ExitCode;
            }
            catch (RequestException ex)
            {
                LabLog.Record("ERROR","RequestFile",ex.Context + " " + ex);
                MessageBox.Show(ex.Message, "Проверка заявок");
                return 2;
            }
            catch (Exception ex) { Fatal(ex); return 1; }
        }

        private static void Fatal(Exception ex)
        {
            Environment.ExitCode = 1;
            LabLog.Record("CRITICAL","Application",ex.ToString());
            MessageBox.Show("Произошла непредвиденная ошибка. Приложение будет закрыто.", "Система учёта заявок");
        }

        private static void RunScenario(string[] args)
        {
            var file = new RequestFile();
            switch (args[0])
            {
                case "missing": file.Load(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))); break;
                case "input": file.Find("demo.txt"," "); break;
                case "busy":
                    new RequestFile(p => { throw new IOException("Demo lock",32); },System.Threading.Thread.Sleep).Load("demo.txt");
                    break;
                case "zero": file.Percent(0,0); break;
                case "fatal": throw new InvalidOperationException("Controlled demonstration");
                case "find":
                    if (args.Length != 3) throw new InputError("args");
                    MessageBox.Show("Совпадений: " + file.Find(args[1],args[2]).Count, "Поиск в файле"); break;
                default: throw new InputError("mode");
            }
        }
    }
}
