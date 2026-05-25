using InvoicingTransactions.Code;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace InvoicingTransactions
{
    public enum MessageType
    {
        Verbose,
        Information,
        Success,
        Warning,
        Error
    }

    public class Logger
    {
        private const string LogFileName = "InvoicingTransactionsLog.txt";
        private static string _logFilePath;
        private static RichTextBox _logControl;
        private static string _copyScreenLogFilePath;

        public static void Initialize(RichTextBox logControl)
        {
            _logControl = logControl;
            _logFilePath = GetLogFilePath();
            CleanCopyScreenLogFilePath();
        }

        public static void InitializeCopyScreenLogFilePath(string logPath, string year, string month)
        {
            string copyScreenLogFileFolder = Path.Combine(logPath, year);
            if (!Directory.Exists(copyScreenLogFileFolder))
            {
                Directory.CreateDirectory(copyScreenLogFileFolder);
            }

            _copyScreenLogFilePath = Path.Combine(copyScreenLogFileFolder, $"{month} {year}.txt");
        }

        public static void CleanCopyScreenLogFilePath()
        {
            _copyScreenLogFilePath = null;
        }

        public static void Verb(string format, params object[] parameters)
        {
            LogMessage(MessageType.Verbose, format, parameters);
        }

        public static void Info(string format, params object[] parameters)
        {
            LogMessage(MessageType.Information, format, parameters);
        }
        public static void Info(string format, DateTime startTime, params object[] parameters)
        {
            LogMessage(MessageType.Information, format, parameters);
            LogDuration(startTime);
        }

        public static void Success(string format, params object[] parameters)
        {
            LogMessage(MessageType.Success, format, parameters);
        }

        public static void Warn(string format, params object[] parameters)
        {
            LogMessage(MessageType.Warning, format, parameters);
        }

        public static void Error(string format, params object[] parameters)
        {
            LogMessage(MessageType.Error, format, parameters);
        }

        public static void Exception(Exception e, string format, params object[] parameters)
        {
            LogMessage(MessageType.Error, e, format, parameters);
        }

        public static void Exception(Exception e)
        {
            LogMessage(MessageType.Error, e.ToString());
        }

        public static void LogMessage(MessageType messageType, string format, params object[] parameters)
        {
            var message = BuildMessage(messageType, format, parameters);

            SaveAppendTextIntoFile(_logFilePath, message + "\r\n");

            string formatMessage = parameters.Length > 0 ? string.Format(format, parameters) : format;
            Log2RichText(messageType, formatMessage);
        }

        public static void LogMessage(MessageType messageType, Exception e, string format, params object[] parameters)
        {
            var message = BuildMessage(messageType, format, parameters);
            message = message + "\r\nException: " + e.Message + "\r\n" + e + "\r\n\r\n";

            SaveAppendTextIntoFile(_logFilePath, message);

            Log2RichText(messageType, string.Format(format, parameters) + "\r\nException: " + e.Message);
        }

        private static void SaveAppendTextIntoFile(string filePath, string text)
        {
            try
            {
                File.AppendAllText(filePath, text);
            }
            catch
            {
                MessageBox.Show($@"Could not write '{text}' to file '{filePath}'.");
            }
        }

        private static string BuildMessage(MessageType messageType, string format, params object[] parameters)
        {
            var now = DateTime.Now;
            string formatMessage = parameters.Length > 0 ? string.Format(format, parameters) : format;
            
            return $"{now:s};{messageType};{formatMessage}";
        }

        private static string GetLogFilePath()
        {
            var currentPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location) ?? string.Empty;
            return Path.Combine(currentPath, LogFileName);
        }

        private static void Log2RichText(MessageType messageType, string message)
        {
            if (messageType == MessageType.Verbose)
            {
                return;
            }

            if (_logControl == null)
            {
                return;
            }

            var color = Color.Black;

            switch (messageType)
            {
                case MessageType.Information:
                    color = Color.DarkBlue;
                    break;
                case MessageType.Success:
                    color = Color.DarkGreen;
                    break;
                case MessageType.Warning:
                    color = Color.DarkOrange;
                    break;
                case MessageType.Error:
                    color = Color.Red;
                    break;
            }

            _logControl.SelectionColor = color;
            _logControl.AppendText(message);

            _logControl.SelectionColor = Color.Black;
            _logControl.AppendText(Environment.NewLine);
            _logControl.Focus();

            if (!string.IsNullOrEmpty(_copyScreenLogFilePath))
            {
                File.AppendAllText(_copyScreenLogFilePath, message + "\r\n");
            }
        }

        public static void LogSettings(Settings set)
        {
            Info("Settings:");
            Info("          Source Files Folder: '{0}'", set.SourceFilesFolder);
            Info("            Rule Files Folder: '{0}'", set.RuleFilesFolder);
            Info("   Invoice Template File Path: '{0}'", set.InvoiceTemplateFilePath);
            Info("              Invoices Folder: '{0}'", set.InvoicesFolder);
            Info("                 Pivot Folder: '{0}'", set.PivotTablesFolder);
            Info("                Exclude NULLs: '{0}'", set.ExcludeNULLs);
            Info("   Exclude Small Transactions: '{0}'", set.MinimumTransactions);
            Info("  Minimum Number Transactions: '{0}'", set.MinimumNumberTransactions);
            Info("                   From Email: '{0}'", set.FromEmail);
            Info("               Companies File: '{0}'", set.CompaniesFilePath);
            Info("     Summary Report Logs Path: '{0}'", set.SummaryReportLogsPath);
            Info("       Sending Mail Logs Path: '{0}'", set.SendingMailLogsPath);
            Info("Upload Remaining Transactions: '{0}'", set.UploadRemainingTransactions);
        }

        public static void LogDuration(DateTime startTime)
        {
            DateTime finishTime = DateTime.Now;
            TimeSpan duration = finishTime - startTime;
            Info("Elapsed time : " + duration, Color.Black);
        }
    }
}
