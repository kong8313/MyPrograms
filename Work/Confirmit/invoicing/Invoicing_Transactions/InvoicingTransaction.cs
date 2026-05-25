using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using FastExcelLibrary;
using InvoicingTransactions.Code;
using InvoicingTransactions.EMail;
using InvoicingTransactions.Helpers;
using InvoicingTransactions.InvoiceLogic;

namespace InvoicingTransactions
{
    public partial class InvoicingTransaction : Form
    {
        private readonly Settings _set = Settings.Default;

        public InvoicingTransaction()
        {
            var culture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;

            InitializeComponent();

            Logger.Initialize(rtbSummaryReport);
            Logger.Verb("\r\n\r\n\r\n\r\n");
            Logger.Info($"Application started, version {Assembly.GetExecutingAssembly().GetName().Version}");
            CloseRunningExcelProcesses();

            cmbSite.DataSource = _set.Sites.Select(x=>x.SiteName).ToList();

            SetYears();
            SetMergedAndEmailFields();
        }

        private void SetYears()
        {
            cmbYear.DataSource = myStringUtils.GetYears(_set.SourceFilesFolder);
            if (cmbYear.Items.Count > 0)
            {
                cmbYear.SelectedIndex = cmbYear.Items.Count - 1;
            }
            else
            {
                Logger.Warn($"Source folder '{_set.SourceFilesFolder}' does not contain any subfolders with years");
                cmbMonth.DataSource = new List<string>();
                cmbSite_SelectedIndexChanged(null, null);
            }
        }

        private void CloseRunningExcelProcesses()
        {
            var excelProcesses = Process.GetProcessesByName("excel");

            if (excelProcesses.Any())
            {
                Logger.Info("At least one running excel process detected");

                var result = MessageBox.Show(
                    this,
                    "There is at least one Excel processes running.\r\n" +
                    "Excell processes may be running even if they are not visible.\r\n"+
                    "Excel may be locking some excel files.\r\n" +
                    "Do you want to close all excel processes automatically before running the InvoicingTransactions application?\r\n" +
                    "NOTE all unsaved changes will be gone.\r\n" +
                    "Choose No to skip closing Excel processes automatically.",
                    "InvoicingTransactions",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    Logger.Info("Stopping excel processes...");

                    foreach (var excelProcess in excelProcesses)
                    {
                        try
                        {
                            excelProcess.Kill();
                            Logger.Info("Excel processes stopped");
                        }
                        catch (Exception e)
                        {
                            Logger.Exception(e, "Failed to kill excel process");
                        }
                    }

                    Logger.Info("Stopping excel processes finished successfully");
                }
            }
        }

        private void ExitApplication(object sender, FormClosingEventArgs e)
        {
            DialogResult key = MessageBox.Show("Are you sure you want to quit?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            e.Cancel = key == DialogResult.No;
        }

        private (string sourceFilePath, string sourceReportalFilePath) GetSourceFilesPath()
        {
            string sourceFolderPath = Path.Combine(_set.SourceFilesFolder, cmbYear.Text, cmbMonth.Text);
            string sourceFilePath = Path.Combine(sourceFolderPath, $"{lblSourceFileName.Text}.xlsx");
            string sourceReportalFilePath = Path.Combine(sourceFolderPath, $"{lblSourceFileName.Text}_Reportal.xlsx");

            if (!File.Exists(sourceFilePath))
            {
                throw new Exception($"Source file path '{lblSourceFileName.Text}.xlsx' is missing");
            }

            if (!File.Exists(sourceReportalFilePath))
            {
                throw new Exception($"Reportal source file path '{lblSourceFileName.Text}_Reportal.xlsx' is missing");
            }

            return (sourceFilePath, sourceReportalFilePath);
        }

        private void chkRemainingTrans_CheckedChanged(object sender, EventArgs e)
        {
            _set.UploadRemainingTransactions = chkRemainingTrans.Checked;
        }

        private void SetMergedAndEmailFields()
        {
            lblMergeInfoFilePath.Text = Path.Combine(_set.RuleFilesFolder, "MergeInfo.xlsx");
            lblFromEmail.Text = _set.FromEmail;
            lblMassUploadFile.Text = _set.MassUploadFilePath;
        }

        private void menuSetUpSettings_Click(object sender, EventArgs e)
        {
            var mySettings = new SettingsWindow();
            mySettings.ShowDialog();
            mySettings.Dispose();

            SetYears();
            SetMergedAndEmailFields();
        }

        private void menuHelp_About_Click(object sender, EventArgs e)
        {
            var myBox = new AboutBox();
            myBox.ShowDialog();
            myBox.Dispose();
        }

        private void menuFile_Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SetSourceFilesInfo()
        {
            string sourceFolderPath = Path.Combine(_set.SourceFilesFolder, cmbYear.Text, cmbMonth.Text);
            
            try
            {
                var di = new DirectoryInfo(sourceFolderPath);

                if (!di.Exists)
                {
                    throw new Exception($"'{sourceFolderPath}' directory does not exist");
                }

                GetSourceFilesPath();

                btnGenerateInvoices.Enabled = true;
                lblSourceFileInfo.ForeColor = Color.Black;
                lblSourceFileInfo.Text = "Both transaction files are found. You can run the generation";
            }
            catch (Exception ex)
            {
                btnGenerateInvoices.Enabled = false;
                lblSourceFileInfo.ForeColor = Color.Red;
                lblSourceFileInfo.Text = ex.Message;
            }
        }

        private void UpdateRulesAndSourcesCombobox()
        {
            SetSourceFilesInfo();
            cmbRuleFile.DataSource = _set.GetRuleFiles(cmbSite.Text);
        }

        private void cmbSite_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblSourceFileName.Text = _set.Sites.First(x => x.SiteName == cmbSite.Text).SourceFileName;
            UpdateRulesAndSourcesCombobox();
        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbMonth.DataSource = myStringUtils.GetMonthNames(_set.SourceFilesFolder, cmbYear.Text);
            if (cmbMonth.Items.Count > 0)
            {
                cmbMonth.SelectedIndex = cmbMonth.Items.Count - 1;
            }
        }

        private void cmbMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRulesAndSourcesCombobox();
            chkRemainingTrans.Checked = cmbMonth.Text.StartsWith("01");
        }

        private void buttonEditSites_Click(object sender, EventArgs e)
        {
            var selectedSite = cmbSite.Text;

            new SitesForm().ShowDialog();
            cmbSite.DataSource = _set.Sites.Select(x=>x.SiteName).ToList();

            cmbSite.Text = selectedSite;
        }

        private void lblSourceFileInfo_MouseEnter(object sender, EventArgs e)
        {
            if (lblSourceFileInfo.ForeColor == Color.Red)
            {
                toolTip.Show(Constants.SourceFileInfo, lblSourceFileInfo, -20, -85);
            }
        }

        private void lblSourceFileInfo_MouseLeave(object sender, EventArgs e)
        {
            toolTip.Hide(lblSourceFileInfo);
        }

        private async void SendEmails_Click(object sender, EventArgs e)
        {
            ctl_progress.Value = 0;

            CloseRunningExcelProcesses();

            Logger.Info("Sending emails...");

            if (string.IsNullOrEmpty(_set.CompaniesFilePath))
            {
                Logger.Error("Companies file is not set. Check settings.");
                return;
            }

            if (!File.Exists(_set.CompaniesFilePath))
            {
                Logger.Error("Companies file does not exist. Check settings.");
                return;
            }

            try
            {
                Logger.InitializeCopyScreenLogFilePath(_set.SendingMailLogsPath, cmbYear.Text, cmbMonth.Text);

                Logger.Info($"                 Year: '{cmbYear.Text}'");
                Logger.Info($"                Month: '{cmbMonth.Text}'");
                Logger.Info($"  Companies file path: '{_set.CompaniesFilePath}'");
                Logger.Info($"Transaction file path: '{_set.CompaniesFilePath}'");
                Logger.Info($"           From email: '{_set.FromEmail}'");
                Logger.Info("");

                var statusUpdater = new EmailStatusUpdater(new EmailLogProvider());

                try
                {
                    var emailProcessor = new EmailProcessor(
                        new CompaniesProviderFromExcelWithEmails(),
                        new CompaniesToSendInvoicesToProvider(),
                        new EmailClient(new SmtpClientProvider()),
                        myStringUtils.RemoveExtraSymbolsFromMonth(cmbMonth.Text),
                        cmbYear.Text,
                        statusUpdater);

                    var result = await emailProcessor.ProcessEmails(_set.FromEmail, ctl_progress);

                    if (result)
                    {
                        Logger.Info("Sending emails finished successfully");
                    }
                    else
                    {
                        Logger.Warn("Sending emails finished with errors");
                    }
                }
                finally
                {
                    statusUpdater.Close();
                }
            }
            catch (ConfigurationErrorsException ex)
            {
                Logger.Error(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.Error("Unexpected error during email sending");
                Logger.Exception(ex);
            }
            finally
            {
                // This will release all CCW and so will finally close opened excel processes
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Logger.CleanCopyScreenLogFilePath();
            }
        }

        private void btnGenerateInvoices_Click(object sender, EventArgs e)
        {
            try
            {
                ctl_progress.Value = 0;
                if (string.IsNullOrEmpty(cmbRuleFile.Text))
                {
                    throw new Exception("Specify rule file");
                }

                if (string.IsNullOrEmpty(lblMergeInfoFilePath.Text))
                {
                    throw new Exception("Specify merge info file path");
                }

                if (!File.Exists(lblMergeInfoFilePath.Text))
                {
                    Logger.Error("Merge info file does not exist. Check the path.");
                    return;
                }

                CloseRunningExcelProcesses();

                Logger.InitializeCopyScreenLogFilePath(_set.SummaryReportLogsPath, cmbYear.Text, cmbMonth.Text);
                Logger.Info("====================================== PROCESSING STARTED ======================================");
                var now = DateTime.Now;

                var site = cmbSite.Text;
                InvoicingLogic.SelectedYear = cmbYear.Text;
                InvoicingLogic.SelectedMonth = myStringUtils.RemoveExtraSymbolsFromMonth(cmbMonth.Text);

                var (sourceFilePath, sourceReportalFilePath) = GetSourceFilesPath();
                var rulesFilePath = cmbRuleFile.Text;
                var mergeInfoFilePath = lblMergeInfoFilePath.Text;

                var transactionsFilePath = _set.TransactionsFilePath;
                var pivotTableFilePath = Path.Combine(_set.PivotTablesFolder, $"PivotTable_{site}_{InvoicingLogic.SelectedMonth}_{InvoicingLogic.SelectedYear}.xls");

                Logger.Info($"                Year: '{InvoicingLogic.SelectedYear}'");
                Logger.Info($"               Month: '{InvoicingLogic.SelectedMonth}'");
                Logger.Info($"                Site: '{site}'");
                Logger.Info($"         Source File: '{sourceFilePath}'");
                Logger.Info($"Reportal Source File: '{sourceReportalFilePath}'");
                Logger.Info($"           Rule File: '{rulesFilePath}'");
                Logger.Info($"     Merge Info File: '{mergeInfoFilePath}'");
                Logger.Info("");
                Logger.LogSettings(_set);

                InvoicingLogic.PreparePivotTableAndGenerateInvoices(
                    transactionsFilePath, pivotTableFilePath, mergeInfoFilePath, sourceFilePath, sourceReportalFilePath, rulesFilePath, site, ctl_progress);

                Logger.Info("=============================== PROCESSING FINISHED SUCCESSFULLY ===============================");
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                Logger.Error("====================================== PROCESSING FAILED ======================================");
            }
            finally
            {
                // This will release all CCW and so will finally close opened excel processes
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Logger.CleanCopyScreenLogFilePath();
            }
        }

        private void btnMergeInvoices_Click(object sender, EventArgs e)
        {
            try
            {
                ctl_progress.Value = 0;
                if (string.IsNullOrEmpty(lblMergeInfoFilePath.Text))
                {
                    throw new Exception("Specify merge info file path");
                }

                if (!File.Exists(lblMergeInfoFilePath.Text))
                {
                    Logger.Error("Merge info file does not exist. Check the path.");
                    return;
                }

                CloseRunningExcelProcesses();

                Logger.InitializeCopyScreenLogFilePath(_set.SummaryReportLogsPath, cmbYear.Text, cmbMonth.Text);
                Logger.Info("==================================== MERGE PROCESSING STARTED ====================================");
                var now = DateTime.Now;

                InvoicingLogic.SelectedYear = cmbYear.Text;
                InvoicingLogic.SelectedMonth = myStringUtils.RemoveExtraSymbolsFromMonth(cmbMonth.Text);
                var mergeInfoFilePath = lblMergeInfoFilePath.Text;
                var transactionsFilePath = _set.TransactionsFilePath;
                const string site = "MERGE";

                Logger.Info($"           Year: '{InvoicingLogic.SelectedYear}'");
                Logger.Info($"          Month: '{InvoicingLogic.SelectedMonth}'");
                Logger.Info($"Merge Info File: '{mergeInfoFilePath}'");
                Logger.Info("");
                Logger.LogSettings(_set);

                InvoicingLogic.MergeInvoices(
                    mergeInfoFilePath,
                    transactionsFilePath,
                    site,
                    ctl_progress);

                Logger.Info("============================== MERGE PROCESSING FINISHED SUCCESSFULLY =============================");
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                Logger.Error("==================================== MERGE PROCESSING FAILED =====================================");
            }
            finally
            {
                // This will release all CCW and so will finally close opened excel processes
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Logger.CleanCopyScreenLogFilePath();
            }
        }

        private void btnMassUpload_Click(object sender, EventArgs e)
        {
            try
            {
                ctl_progress.Value = 0;
                if (string.IsNullOrEmpty(lblMassUploadFile.Text))
                {
                    throw new Exception("Specify mass upload file path");
                }

                if (!File.Exists(lblMassUploadFile.Text))
                {
                    Logger.Error("Mass upload file does not exist. Check the path.");
                    return;
                }

                CloseRunningExcelProcesses();

                Logger.InitializeCopyScreenLogFilePath(_set.SummaryReportLogsPath, cmbYear.Text, cmbMonth.Text);
                Logger.Info("================================= MASS UPLOAD PROCESSING STARTED =================================");
                var now = DateTime.Now;

                InvoicingLogic.SelectedYear = cmbYear.Text;
                InvoicingLogic.SelectedMonth = myStringUtils.RemoveExtraSymbolsFromMonth(cmbMonth.Text);

                var fastExcelProvider = new FastExcelProvider();

                Logger.Info($"            Year: '{InvoicingLogic.SelectedYear}'");
                Logger.Info($"           Month: '{InvoicingLogic.SelectedMonth}'");
                Logger.Info($"Mass Upload File: '{_set.MassUploadFilePath}'");
                Logger.Info("");

                var startTime = DateTime.Now;

                Logger.Info($"Loading all data from mass upload file");
                var massUploadData = fastExcelProvider.GetExcelData(_set.MassUploadFilePath, "MassUpload");

                InvoicingLogic.MassUpload(massUploadData, ctl_progress);

                Logger.Info("=========================== MASS UPLOAD PROCESSING FINISHED SUCCESSFULLY ==========================", startTime);
            }
            catch (InvocingAppException ex)
            {
                Logger.Error(ex.Message);
                Logger.Error("================================= MASS UPLOAD PROCESSING FAILED ==================================");
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                Logger.Error("================================= MASS UPLOAD PROCESSING FAILED ==================================");
            }
            finally
            {
                // This will release all CCW and so will finally close opened excel processes
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Logger.CleanCopyScreenLogFilePath();
            }
        }
    }
} 
