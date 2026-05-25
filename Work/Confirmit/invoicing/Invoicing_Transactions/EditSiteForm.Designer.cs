namespace InvoicingTransactions
{
    partial class EditSiteForm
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
            this.tbSiteName = new System.Windows.Forms.TextBox();
            this.btOk = new System.Windows.Forms.Button();
            this.tbSourceFileName = new System.Windows.Forms.TextBox();
            this.lblSiteName = new System.Windows.Forms.Label();
            this.lblSourceFileName = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tbSiteName
            // 
            this.tbSiteName.Location = new System.Drawing.Point(118, 12);
            this.tbSiteName.Name = "tbSiteName";
            this.tbSiteName.Size = new System.Drawing.Size(129, 20);
            this.tbSiteName.TabIndex = 0;
            this.tbSiteName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tbSiteName_KeyPress);
            // 
            // btOk
            // 
            this.btOk.Location = new System.Drawing.Point(160, 73);
            this.btOk.Name = "btOk";
            this.btOk.Size = new System.Drawing.Size(53, 21);
            this.btOk.TabIndex = 10;
            this.btOk.Text = "OK";
            this.btOk.UseVisualStyleBackColor = true;
            this.btOk.Click += new System.EventHandler(this.btOk_Click);
            // 
            // tbSourceFileName
            // 
            this.tbSourceFileName.Location = new System.Drawing.Point(118, 38);
            this.tbSourceFileName.Name = "tbSourceFileName";
            this.tbSourceFileName.Size = new System.Drawing.Size(129, 20);
            this.tbSourceFileName.TabIndex = 2;
            // 
            // lblSiteName
            // 
            this.lblSiteName.AutoSize = true;
            this.lblSiteName.Location = new System.Drawing.Point(12, 15);
            this.lblSiteName.Name = "lblSiteName";
            this.lblSiteName.Size = new System.Drawing.Size(54, 13);
            this.lblSiteName.TabIndex = 3;
            this.lblSiteName.Text = "Site name";
            // 
            // lblSourceFileName
            // 
            this.lblSourceFileName.AutoSize = true;
            this.lblSourceFileName.Location = new System.Drawing.Point(12, 41);
            this.lblSourceFileName.Name = "lblSourceFileName";
            this.lblSourceFileName.Size = new System.Drawing.Size(86, 13);
            this.lblSourceFileName.TabIndex = 4;
            this.lblSourceFileName.Text = "Source file name";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(27, 73);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(53, 21);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // EditSiteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(259, 109);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.lblSourceFileName);
            this.Controls.Add(this.lblSiteName);
            this.Controls.Add(this.tbSourceFileName);
            this.Controls.Add(this.btOk);
            this.Controls.Add(this.tbSiteName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EditSiteForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EditSiteForm";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbSiteName;
        private System.Windows.Forms.Button btOk;
        private System.Windows.Forms.TextBox tbSourceFileName;
        private System.Windows.Forms.Label lblSiteName;
        private System.Windows.Forms.Label lblSourceFileName;
        private System.Windows.Forms.Button btnCancel;
    }
}