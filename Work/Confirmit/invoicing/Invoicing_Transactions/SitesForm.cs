using InvoicingTransactions.Code;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace InvoicingTransactions
{
    public partial class SitesForm : Form
    {
        private readonly Settings _set = Settings.Default;

        public string SiteName { get; set; }
        public string SourceFileName { get; set; }


        public SitesForm()
        {
            InitializeComponent();
        }

        private void SitesForm_Shown(object sender, EventArgs e)
        {
            SitesList.Rows.Clear();
            foreach (var siteInfo in _set.Sites)
            {
                SitesList.Rows.Add(siteInfo.SiteName, siteInfo.SourceFileName);
            }

            SitesList.CurrentCell = SitesList.Rows[0].Cells[0];
        }

        private void btAddSite_Click(object sender, EventArgs e)
        {
            var editSiteForm = new EditSiteForm(string.Empty, string.Empty, this);
            editSiteForm.ShowDialog();

            if (string.IsNullOrEmpty(SiteName))
                return;

            if (string.IsNullOrEmpty(SourceFileName))
                SourceFileName = SiteName;

            SitesList.Rows.Add(SiteName, SourceFileName);
            SaveSites();
        }

        private void btEditSite_Click(object sender, EventArgs e)
        {
            int currentNumber = SitesList.CurrentCellAddress.Y;
            if (currentNumber < 0)
            {
                MessageBox.Show("Select site first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var editSiteForm = new EditSiteForm(_set.Sites[currentNumber].SiteName, _set.Sites[currentNumber].SourceFileName, this);
            editSiteForm.ShowDialog();

            if (string.IsNullOrEmpty(SiteName))
                return;

            if (string.IsNullOrEmpty(SourceFileName))
                SourceFileName = SiteName;

            SitesList.Rows[currentNumber].Cells[0].Value = SiteName;
            SitesList.Rows[currentNumber].Cells[1].Value = SourceFileName;
            SaveSites();
        }

        private void btRemoveSite_Click(object sender, EventArgs e)
        {
            int currentNumber = SitesList.CurrentCellAddress.Y;
            if (currentNumber < 0)
            {
                MessageBox.Show("Select site first", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Are you sure that you want to remove site '{SitesList.Rows[currentNumber].Cells[0].Value}'?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            SitesList.Rows.RemoveAt(currentNumber);
            SaveSites();            
        }

        private void SaveSites()
        {
            var sites = new List<SiteInfo>();
            foreach (DataGridViewRow row in SitesList.Rows)
            {
                sites.Add(new SiteInfo { SiteName = row.Cells[0].Value.ToString(), SourceFileName = row.Cells[1].Value.ToString() });
            }

            _set.Sites = sites;
        }
    }
}
