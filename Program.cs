using System;
    using System.Windows.Forms;

namespace OrmondBeachSurf
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Optional: centralize unhandled UI exception handling (helps diagnostics)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                MessageBox.Show($"Unhandled UI exception: {e.Exception.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                var ex = e.ExceptionObject as Exception;
                if (ex != null)
                    MessageBox.Show($"Fatal exception: {ex.Message}", "Fatal Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormOrmondBeachSurf());
        }
    }
}
