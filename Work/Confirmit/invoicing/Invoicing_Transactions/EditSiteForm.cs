using System;
using System.Windows.Forms;

namespace InvoicingTransactions
{
    public partial class EditSiteForm : Form
    {
        private readonly SitesForm _sitesForm;

        public EditSiteForm(string siteName, string sourceFileName, SitesForm sitesForm)
        {
            InitializeComponent();

            base.Text = string.IsNullOrEmpty(siteName) ? "Add site" : "Edit site";

            _sitesForm = sitesForm;
            tbSiteName.Text = siteName;
            tbSourceFileName.Text = sourceFileName;
        }

        private void btOk_Click(object sender, EventArgs e)
        {
            _sitesForm.SiteName = tbSiteName.Text;
            _sitesForm.SourceFileName = tbSourceFileName.Text;
            Close();
        }

        private void tbSiteName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                btOk_Click(null, null);
            }
            else if (e.KeyChar == 27)
            {
                btnCancel_Click(null, null);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _sitesForm.SiteName = string.Empty;
            _sitesForm.SourceFileName = string.Empty;
            Close();
        }
    }
}
