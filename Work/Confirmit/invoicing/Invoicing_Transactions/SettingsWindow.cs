using System;
using System.Windows.Forms;
using InvoicingTransactions.Code;
using InvoicingTransactions.Properties;

namespace InvoicingTransactions
{
    public partial class SettingsWindow : Form
    {
        private readonly Settings _settings;

        public SettingsWindow()
        {
            InitializeComponent();            

            _settings = Settings.Default;

            //Initialize the CheckBoxes
            chkMinTrans.Checked = _settings.MinimumTransactions;
            chkExcludeNULLs.Checked = _settings.ExcludeNULLs;

            //Initialize TextBoxes for FileLocations
            txtSourceFilesFolder.Text = _settings.SourceFilesFolder;
            txtPivotTablesFolder.Text = _settings.PivotTablesFolder;

            //Initialize Rule Tab Settings
            txtRuleFilesFolder.Text = _settings.RuleFilesFolder;

            //Initialize Invoice Tab Settings
            //Prepaid
            txtInvoiceFolder.Text = _settings.InvoicesFolder;
            txtTemplateFilePath.Text = _settings.InvoiceTemplateFilePath;

            //Initialize values
            minNumTrans.Value = _settings.MinimumNumberTransactions;

            // Emailing
            txtEmailAddress.Text = _settings.FromEmail;
            txtCompaniesFilePath.Text = _settings.CompaniesFilePath;

            // Mass upload
            txtMassUploadFilePath.Text = _settings.MassUploadFilePath;
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            SaveSettings();
            Close();
        }

        private void btCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btRestore_Click(object sender, EventArgs e)
        {
            chkExcludeNULLs.Checked = _settings.DefaultExcludeNulls;
            chkMinTrans.Checked = _settings.DefaultMinimumTrans;
            minNumTrans.Value = _settings.DefaultMinimumNumberTransactions;
        }

        private void btChangeSourceFilesFolder_Click(object sender, EventArgs e)
        {
            folderBrowserDialogSourceFileLocation.Description = Resources.SourceFileDescription;
            folderBrowserDialogSourceFileLocation.SelectedPath = txtSourceFilesFolder.Text;
            if (folderBrowserDialogSourceFileLocation.ShowDialog() == DialogResult.Cancel) return;
            txtSourceFilesFolder.Text = folderBrowserDialogSourceFileLocation.SelectedPath;
        }

        private void btnChangeRuleFilesFolder_Click(object sender, EventArgs e)
        {
            var dlg = new FolderBrowserDialog { SelectedPath = txtRuleFilesFolder.Text };
            if (dlg.ShowDialog() == DialogResult.Cancel) return;
            txtRuleFilesFolder.Text = dlg.SelectedPath;
        }

        private void btChangePivotTablesFolder_Click(object sender, EventArgs e)
        {
            folderBrowserDialogSourceFileLocation.SelectedPath = txtPivotTablesFolder.Text;
            if (folderBrowserDialogSourceFileLocation.ShowDialog() == DialogResult.Cancel) return;
            txtPivotTablesFolder.Text = folderBrowserDialogSourceFileLocation.SelectedPath;
        }

        private void btChangeTemplateFilePath_Click(object sender, EventArgs e)
        {
            openFileDialog_Templates.InitialDirectory = _settings.InvoiceTemplateFilePath;
            if (openFileDialog_Templates.ShowDialog() == DialogResult.Cancel) return;
            txtTemplateFilePath.Text = openFileDialog_Templates.FileName;
        }

        private void btChangeInvoicesFolder_Click(object sender, EventArgs e)
        {
            var dlg = new FolderBrowserDialog { Description = _settings.InvoicesFolder };
            if (dlg.ShowDialog() == DialogResult.Cancel) return;
            txtInvoiceFolder.Text = dlg.SelectedPath;
        }

        private void btChangeCompaniesFilePath_Click(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Excel Files | *.xls",
                CheckFileExists = true,
                InitialDirectory = txtCompaniesFilePath.Text
            };

            if (dlg.ShowDialog() == DialogResult.Cancel) return;

            txtCompaniesFilePath.Text = dlg.FileName;
        }
        private void SaveSettings()
        {
            Logger.Info("Saving settings...");

            _settings.SourceFilesFolder = txtSourceFilesFolder.Text;
            _settings.RuleFilesFolder = txtRuleFilesFolder.Text;
            _settings.PivotTablesFolder = txtPivotTablesFolder.Text;
            _settings.InvoiceTemplateFilePath = txtTemplateFilePath.Text;
            _settings.InvoicesFolder = txtInvoiceFolder.Text;

            _settings.ExcludeNULLs = chkExcludeNULLs.Checked;

            if (_settings.ExcludeNULLs)
                _settings.LookUpColumnNULLS = "companyname";

            _settings.MinimumTransactions = chkMinTrans.Checked;
            if (_settings.MinimumTransactions)
                _settings.MinimumNumberTransactions = Convert.ToInt32(minNumTrans.Value);

            _settings.FromEmail = txtEmailAddress.Text;
            _settings.CompaniesFilePath = txtCompaniesFilePath.Text;
            _settings.MassUploadFilePath = txtMassUploadFilePath.Text;

            Logger.LogSettings(_settings);

            _settings.Save();

            Logger.Info("Settings saved successfully.");
        }

        private void chkMinTrans_CheckedChanged(object sender, EventArgs e)
        {
            lblMinNumTrans.Enabled = minNumTrans.Enabled = chkMinTrans.Checked;
        }

        private void btnChangeMassUploadFilePath_Click(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "Excel Files | *.xlsx",
                CheckFileExists = true,
                InitialDirectory = txtMassUploadFilePath.Text
            };

            if (dlg.ShowDialog() == DialogResult.Cancel) return;

            txtMassUploadFilePath.Text = dlg.FileName;
        }
    }//end of class
}