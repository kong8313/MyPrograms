using InvoicingTransactions.Code;
using System;
using System.Threading;
using System.Windows.Forms;

namespace InvoicingTransactions
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void AppDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Logger.Error(
                "Unhanded exception: {0}\r\nIsTerminating: {1}\r\nSender: {2}",
                e.ExceptionObject,
                e.IsTerminating,
                sender);
        }

        static void ApplicationOnThreadException(object sender, ThreadExceptionEventArgs threadExceptionEventArgs)
        {
            Logger.Exception(threadExceptionEventArgs.Exception);
        }

        [STAThread]
        static void Main()
        {
            try
            {
                var temp = Settings.Default.RuleFilesFolder;
            }
            catch (NullReferenceException)
            {
                MessageBox.Show("Config file with settings 'InvoicingTransactions.exe.config' is missing.\r\nCopy the config file to the folder with application and run the application again.", "Critical error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.ThreadException += ApplicationOnThreadException;
            AppDomain.CurrentDomain.UnhandledException += AppDomainUnhandledException;
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InvoicingTransaction());
        }
    }
}