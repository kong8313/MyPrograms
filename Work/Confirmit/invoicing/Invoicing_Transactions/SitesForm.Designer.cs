namespace InvoicingTransactions
{
    partial class SitesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SitesForm));
            this.btAddSite = new System.Windows.Forms.Button();
            this.btEditSite = new System.Windows.Forms.Button();
            this.btRemoveSite = new System.Windows.Forms.Button();
            this.SitesList = new System.Windows.Forms.DataGridView();
            this.ColumnSiteName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColumnSourceFileName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.SitesList)).BeginInit();
            this.SuspendLayout();
            // 
            // btAddSite
            // 
            this.btAddSite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btAddSite.Location = new System.Drawing.Point(273, 12);
            this.btAddSite.Name = "btAddSite";
            this.btAddSite.Size = new System.Drawing.Size(75, 23);
            this.btAddSite.TabIndex = 5;
            this.btAddSite.Text = "Add";
            this.btAddSite.UseVisualStyleBackColor = true;
            this.btAddSite.Click += new System.EventHandler(this.btAddSite_Click);
            // 
            // btEditSite
            // 
            this.btEditSite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btEditSite.Location = new System.Drawing.Point(273, 41);
            this.btEditSite.Name = "btEditSite";
            this.btEditSite.Size = new System.Drawing.Size(75, 23);
            this.btEditSite.TabIndex = 10;
            this.btEditSite.Text = "Edit";
            this.btEditSite.UseVisualStyleBackColor = true;
            this.btEditSite.Click += new System.EventHandler(this.btEditSite_Click);
            // 
            // btRemoveSite
            // 
            this.btRemoveSite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btRemoveSite.Location = new System.Drawing.Point(273, 70);
            this.btRemoveSite.Name = "btRemoveSite";
            this.btRemoveSite.Size = new System.Drawing.Size(75, 23);
            this.btRemoveSite.TabIndex = 15;
            this.btRemoveSite.Text = "Remove";
            this.btRemoveSite.UseVisualStyleBackColor = true;
            this.btRemoveSite.Click += new System.EventHandler(this.btRemoveSite_Click);
            // 
            // SitesList
            // 
            this.SitesList.AllowUserToAddRows = false;
            this.SitesList.AllowUserToDeleteRows = false;
            this.SitesList.AllowUserToResizeRows = false;
            this.SitesList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SitesList.BackgroundColor = System.Drawing.SystemColors.Window;
            this.SitesList.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.SitesList.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.SitesList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.SitesList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColumnSiteName,
            this.ColumnSourceFileName});
            this.SitesList.Location = new System.Drawing.Point(12, 12);
            this.SitesList.MultiSelect = false;
            this.SitesList.Name = "SitesList";
            this.SitesList.ReadOnly = true;
            this.SitesList.RowHeadersVisible = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.SitesList.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.SitesList.RowTemplate.Height = 17;
            this.SitesList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.SitesList.Size = new System.Drawing.Size(252, 233);
            this.SitesList.StandardTab = true;
            this.SitesList.TabIndex = 0;
            // 
            // ColumnSiteName
            // 
            this.ColumnSiteName.HeaderText = "Site name";
            this.ColumnSiteName.Name = "ColumnSiteName";
            this.ColumnSiteName.ReadOnly = true;
            this.ColumnSiteName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.ColumnSiteName.Width = 75;
            // 
            // ColumnSourceFileName
            // 
            this.ColumnSourceFileName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColumnSourceFileName.HeaderText = "Source file name";
            this.ColumnSourceFileName.Name = "ColumnSourceFileName";
            this.ColumnSourceFileName.ReadOnly = true;
            this.ColumnSourceFileName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // SitesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 257);
            this.Controls.Add(this.SitesList);
            this.Controls.Add(this.btRemoveSite);
            this.Controls.Add(this.btEditSite);
            this.Controls.Add(this.btAddSite);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SitesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit sites";
            this.Shown += new System.EventHandler(this.SitesForm_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.SitesList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btAddSite;
        private System.Windows.Forms.Button btEditSite;
        private System.Windows.Forms.Button btRemoveSite;
        public System.Windows.Forms.DataGridView SitesList;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnSiteName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnSourceFileName;
    }
}