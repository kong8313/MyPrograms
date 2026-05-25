namespace InvoicingTransactions
{
    partial class InvoicingTransaction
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InvoicingTransaction));
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.menuMain = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuFile_Exit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSetUpSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp_About = new System.Windows.Forms.ToolStripMenuItem();
            this.grpBoxInvoices = new System.Windows.Forms.GroupBox();
            this.lblSourceFileName = new System.Windows.Forms.Label();
            this.lblSourceFileNameInfo = new System.Windows.Forms.Label();
            this.lblSourceFileInfo = new System.Windows.Forms.Label();
            this.btnGenerateInvoices = new System.Windows.Forms.Button();
            this.buttonEditSites = new System.Windows.Forms.Button();
            this.cmbSite = new System.Windows.Forms.ComboBox();
            this.lbSourceFile = new System.Windows.Forms.Label();
            this.lbSite = new System.Windows.Forms.Label();
            this.lbRuleFile = new System.Windows.Forms.Label();
            this.cmbRuleFile = new System.Windows.Forms.ComboBox();
            this.chkRemainingTrans = new System.Windows.Forms.CheckBox();
            this.ctl_progress = new System.Windows.Forms.ProgressBar();
            this.rtbSummaryReport = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbMonth = new System.Windows.Forms.ComboBox();
            this.lblMonth = new System.Windows.Forms.Label();
            this.lblYear = new System.Windows.Forms.Label();
            this.cmbYear = new System.Windows.Forms.ComboBox();
            this.openFileBatchMode = new System.Windows.Forms.OpenFileDialog();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.groupBoxMerge = new System.Windows.Forms.GroupBox();
            this.lblMergeInfoFilePath = new System.Windows.Forms.Label();
            this.btnMergeInvoices = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBoxMails = new System.Windows.Forms.GroupBox();
            this.lblFromEmail = new System.Windows.Forms.Label();
            this.btnSendMails = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBoxMassUpload = new System.Windows.Forms.GroupBox();
            this.lblMassUploadFile = new System.Windows.Forms.Label();
            this.btnMassUpload = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.menuMain.SuspendLayout();
            this.grpBoxInvoices.SuspendLayout();
            this.groupBoxMerge.SuspendLayout();
            this.groupBoxMails.SuspendLayout();
            this.groupBoxMassUpload.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuMain
            // 
            this.menuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile,
            this.menuSettings,
            this.menuHelp});
            this.menuMain.Location = new System.Drawing.Point(0, 0);
            this.menuMain.Name = "menuMain";
            this.menuMain.Size = new System.Drawing.Size(1056, 24);
            this.menuMain.TabIndex = 3;
            this.menuMain.Text = "menuStrip1";
            // 
            // menuFile
            // 
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSeparator1,
            this.menuFile_Exit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Size = new System.Drawing.Size(37, 20);
            this.menuFile.Text = "&File";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(89, 6);
            // 
            // menuFile_Exit
            // 
            this.menuFile_Exit.Name = "menuFile_Exit";
            this.menuFile_Exit.Size = new System.Drawing.Size(92, 22);
            this.menuFile_Exit.Text = "E&xit";
            this.menuFile_Exit.Click += new System.EventHandler(this.menuFile_Exit_Click);
            // 
            // menuSettings
            // 
            this.menuSettings.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSetUpSettings});
            this.menuSettings.Name = "menuSettings";
            this.menuSettings.Size = new System.Drawing.Size(61, 20);
            this.menuSettings.Text = "&Settings";
            // 
            // menuSetUpSettings
            // 
            this.menuSetUpSettings.Name = "menuSetUpSettings";
            this.menuSetUpSettings.Size = new System.Drawing.Size(150, 22);
            this.menuSetUpSettings.Text = "&SetUp Settings";
            this.menuSetUpSettings.Click += new System.EventHandler(this.menuSetUpSettings_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHelp_About});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(44, 20);
            this.menuHelp.Text = "&Help";
            // 
            // menuHelp_About
            // 
            this.menuHelp_About.Name = "menuHelp_About";
            this.menuHelp_About.Size = new System.Drawing.Size(107, 22);
            this.menuHelp_About.Text = "&About";
            this.menuHelp_About.Click += new System.EventHandler(this.menuHelp_About_Click);
            // 
            // grpBoxInvoices
            // 
            this.grpBoxInvoices.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBoxInvoices.Controls.Add(this.lblSourceFileName);
            this.grpBoxInvoices.Controls.Add(this.lblSourceFileNameInfo);
            this.grpBoxInvoices.Controls.Add(this.lblSourceFileInfo);
            this.grpBoxInvoices.Controls.Add(this.btnGenerateInvoices);
            this.grpBoxInvoices.Controls.Add(this.buttonEditSites);
            this.grpBoxInvoices.Controls.Add(this.cmbSite);
            this.grpBoxInvoices.Controls.Add(this.lbSourceFile);
            this.grpBoxInvoices.Controls.Add(this.lbSite);
            this.grpBoxInvoices.Controls.Add(this.lbRuleFile);
            this.grpBoxInvoices.Controls.Add(this.cmbRuleFile);
            this.grpBoxInvoices.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpBoxInvoices.Location = new System.Drawing.Point(12, 54);
            this.grpBoxInvoices.Name = "grpBoxInvoices";
            this.grpBoxInvoices.Size = new System.Drawing.Size(1031, 113);
            this.grpBoxInvoices.TabIndex = 10;
            this.grpBoxInvoices.TabStop = false;
            this.grpBoxInvoices.Text = "Invoices generation";
            // 
            // lblSourceFileName
            // 
            this.lblSourceFileName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSourceFileName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSourceFileName.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceFileName.Location = new System.Drawing.Point(576, 26);
            this.lblSourceFileName.Name = "lblSourceFileName";
            this.lblSourceFileName.Size = new System.Drawing.Size(282, 20);
            this.lblSourceFileName.TabIndex = 43;
            // 
            // lblSourceFileNameInfo
            // 
            this.lblSourceFileNameInfo.AutoSize = true;
            this.lblSourceFileNameInfo.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceFileNameInfo.Location = new System.Drawing.Point(461, 28);
            this.lblSourceFileNameInfo.Name = "lblSourceFileNameInfo";
            this.lblSourceFileNameInfo.Size = new System.Drawing.Size(109, 14);
            this.lblSourceFileNameInfo.TabIndex = 42;
            this.lblSourceFileNameInfo.Text = "Source File Name";
            // 
            // lblSourceFileInfo
            // 
            this.lblSourceFileInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSourceFileInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSourceFileInfo.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSourceFileInfo.Location = new System.Drawing.Point(119, 55);
            this.lblSourceFileInfo.Name = "lblSourceFileInfo";
            this.lblSourceFileInfo.Size = new System.Drawing.Size(738, 20);
            this.lblSourceFileInfo.TabIndex = 10;
            this.lblSourceFileInfo.MouseEnter += new System.EventHandler(this.lblSourceFileInfo_MouseEnter);
            this.lblSourceFileInfo.MouseLeave += new System.EventHandler(this.lblSourceFileInfo_MouseLeave);
            // 
            // btnGenerateInvoices
            // 
            this.btnGenerateInvoices.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerateInvoices.Enabled = false;
            this.btnGenerateInvoices.Location = new System.Drawing.Point(881, 81);
            this.btnGenerateInvoices.Name = "btnGenerateInvoices";
            this.btnGenerateInvoices.Size = new System.Drawing.Size(135, 23);
            this.btnGenerateInvoices.TabIndex = 40;
            this.btnGenerateInvoices.Text = "Generate";
            this.btnGenerateInvoices.UseVisualStyleBackColor = true;
            this.btnGenerateInvoices.Click += new System.EventHandler(this.btnGenerateInvoices_Click);
            // 
            // buttonEditSites
            // 
            this.buttonEditSites.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonEditSites.Location = new System.Drawing.Point(272, 24);
            this.buttonEditSites.Name = "buttonEditSites";
            this.buttonEditSites.Size = new System.Drawing.Size(41, 23);
            this.buttonEditSites.TabIndex = 1;
            this.buttonEditSites.Text = "Edit";
            this.buttonEditSites.UseVisualStyleBackColor = true;
            this.buttonEditSites.Click += new System.EventHandler(this.buttonEditSites_Click);
            // 
            // cmbSite
            // 
            this.cmbSite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSite.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSite.FormattingEnabled = true;
            this.cmbSite.Location = new System.Drawing.Point(119, 25);
            this.cmbSite.Name = "cmbSite";
            this.cmbSite.Size = new System.Drawing.Size(147, 22);
            this.cmbSite.TabIndex = 0;
            this.cmbSite.SelectedIndexChanged += new System.EventHandler(this.cmbSite_SelectedIndexChanged);
            // 
            // lbSourceFile
            // 
            this.lbSourceFile.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSourceFile.Location = new System.Drawing.Point(8, 56);
            this.lbSourceFile.Name = "lbSourceFile";
            this.lbSourceFile.Size = new System.Drawing.Size(106, 16);
            this.lbSourceFile.TabIndex = 0;
            this.lbSourceFile.Text = "Source File Info";
            // 
            // lbSite
            // 
            this.lbSite.AutoSize = true;
            this.lbSite.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSite.Location = new System.Drawing.Point(8, 28);
            this.lbSite.Name = "lbSite";
            this.lbSite.Size = new System.Drawing.Size(31, 14);
            this.lbSite.TabIndex = 25;
            this.lbSite.Text = "Site";
            // 
            // lbRuleFile
            // 
            this.lbRuleFile.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRuleFile.Location = new System.Drawing.Point(6, 85);
            this.lbRuleFile.Name = "lbRuleFile";
            this.lbRuleFile.Size = new System.Drawing.Size(107, 21);
            this.lbRuleFile.TabIndex = 15;
            this.lbRuleFile.Text = "Rule File";
            // 
            // cmbRuleFile
            // 
            this.cmbRuleFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbRuleFile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRuleFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.cmbRuleFile.Location = new System.Drawing.Point(119, 83);
            this.cmbRuleFile.Name = "cmbRuleFile";
            this.cmbRuleFile.Size = new System.Drawing.Size(738, 21);
            this.cmbRuleFile.TabIndex = 20;
            // 
            // chkRemainingTrans
            // 
            this.chkRemainingTrans.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkRemainingTrans.AutoSize = true;
            this.chkRemainingTrans.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkRemainingTrans.Location = new System.Drawing.Point(651, 31);
            this.chkRemainingTrans.Name = "chkRemainingTrans";
            this.chkRemainingTrans.Size = new System.Drawing.Size(135, 17);
            this.chkRemainingTrans.TabIndex = 8;
            this.chkRemainingTrans.Text = "OutGoing Trasanctions";
            this.chkRemainingTrans.UseVisualStyleBackColor = true;
            this.chkRemainingTrans.CheckedChanged += new System.EventHandler(this.chkRemainingTrans_CheckedChanged);
            // 
            // ctl_progress
            // 
            this.ctl_progress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ctl_progress.Location = new System.Drawing.Point(12, 394);
            this.ctl_progress.Name = "ctl_progress";
            this.ctl_progress.Size = new System.Drawing.Size(1032, 22);
            this.ctl_progress.TabIndex = 40;
            // 
            // rtbSummaryReport
            // 
            this.rtbSummaryReport.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbSummaryReport.Font = new System.Drawing.Font("Courier New", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbSummaryReport.Location = new System.Drawing.Point(12, 440);
            this.rtbSummaryReport.Name = "rtbSummaryReport";
            this.rtbSummaryReport.Size = new System.Drawing.Size(1031, 379);
            this.rtbSummaryReport.TabIndex = 50;
            this.rtbSummaryReport.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(9, 419);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 18);
            this.label1.TabIndex = 22;
            this.label1.Text = "Summary Report";
            // 
            // cmbMonth
            // 
            this.cmbMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.cmbMonth.FormattingEnabled = true;
            this.cmbMonth.Location = new System.Drawing.Point(482, 27);
            this.cmbMonth.Name = "cmbMonth";
            this.cmbMonth.Size = new System.Drawing.Size(142, 21);
            this.cmbMonth.TabIndex = 5;
            this.cmbMonth.SelectedIndexChanged += new System.EventHandler(this.cmbMonth_SelectedIndexChanged);
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonth.Location = new System.Drawing.Point(417, 28);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(59, 18);
            this.lblMonth.TabIndex = 0;
            this.lblMonth.Text = "Month:";
            // 
            // lblYear
            // 
            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblYear.Location = new System.Drawing.Point(256, 28);
            this.lblYear.Name = "lblYear";
            this.lblYear.Size = new System.Drawing.Size(49, 18);
            this.lblYear.TabIndex = 23;
            this.lblYear.Text = "Year:";
            // 
            // cmbYear
            // 
            this.cmbYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.cmbYear.FormattingEnabled = true;
            this.cmbYear.Location = new System.Drawing.Point(311, 27);
            this.cmbYear.Name = "cmbYear";
            this.cmbYear.Size = new System.Drawing.Size(83, 21);
            this.cmbYear.TabIndex = 0;
            this.cmbYear.SelectedIndexChanged += new System.EventHandler(this.cmbYear_SelectedIndexChanged);
            // 
            // groupBoxMerge
            // 
            this.groupBoxMerge.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxMerge.Controls.Add(this.lblMergeInfoFilePath);
            this.groupBoxMerge.Controls.Add(this.btnMergeInvoices);
            this.groupBoxMerge.Controls.Add(this.label4);
            this.groupBoxMerge.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxMerge.Location = new System.Drawing.Point(12, 183);
            this.groupBoxMerge.Name = "groupBoxMerge";
            this.groupBoxMerge.Size = new System.Drawing.Size(1031, 57);
            this.groupBoxMerge.TabIndex = 20;
            this.groupBoxMerge.TabStop = false;
            this.groupBoxMerge.Text = "Merging genereted invoices";
            // 
            // lblMergeInfoFilePath
            // 
            this.lblMergeInfoFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMergeInfoFilePath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMergeInfoFilePath.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMergeInfoFilePath.Location = new System.Drawing.Point(119, 23);
            this.lblMergeInfoFilePath.Name = "lblMergeInfoFilePath";
            this.lblMergeInfoFilePath.Size = new System.Drawing.Size(739, 20);
            this.lblMergeInfoFilePath.TabIndex = 0;
            // 
            // btnMergeInvoices
            // 
            this.btnMergeInvoices.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMergeInvoices.Location = new System.Drawing.Point(882, 20);
            this.btnMergeInvoices.Name = "btnMergeInvoices";
            this.btnMergeInvoices.Size = new System.Drawing.Size(135, 23);
            this.btnMergeInvoices.TabIndex = 10;
            this.btnMergeInvoices.Text = "Merge";
            this.btnMergeInvoices.UseVisualStyleBackColor = true;
            this.btnMergeInvoices.Click += new System.EventHandler(this.btnMergeInvoices_Click);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(8, 24);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 21);
            this.label4.TabIndex = 15;
            this.label4.Text = "Merge Info File";
            // 
            // groupBoxMails
            // 
            this.groupBoxMails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxMails.Controls.Add(this.lblFromEmail);
            this.groupBoxMails.Controls.Add(this.btnSendMails);
            this.groupBoxMails.Controls.Add(this.label2);
            this.groupBoxMails.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxMails.Location = new System.Drawing.Point(12, 257);
            this.groupBoxMails.Name = "groupBoxMails";
            this.groupBoxMails.Size = new System.Drawing.Size(1031, 57);
            this.groupBoxMails.TabIndex = 30;
            this.groupBoxMails.TabStop = false;
            this.groupBoxMails.Text = "Send mails";
            // 
            // lblFromEmail
            // 
            this.lblFromEmail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFromEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFromEmail.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromEmail.Location = new System.Drawing.Point(119, 23);
            this.lblFromEmail.Name = "lblFromEmail";
            this.lblFromEmail.Size = new System.Drawing.Size(739, 20);
            this.lblFromEmail.TabIndex = 0;
            // 
            // btnSendMails
            // 
            this.btnSendMails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSendMails.Location = new System.Drawing.Point(882, 20);
            this.btnSendMails.Name = "btnSendMails";
            this.btnSendMails.Size = new System.Drawing.Size(135, 23);
            this.btnSendMails.TabIndex = 10;
            this.btnSendMails.Text = "Send";
            this.btnSendMails.UseVisualStyleBackColor = true;
            this.btnSendMails.Click += new System.EventHandler(this.SendEmails_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 21);
            this.label2.TabIndex = 15;
            this.label2.Text = "From Email";
            // 
            // groupBoxMassUpload
            // 
            this.groupBoxMassUpload.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxMassUpload.Controls.Add(this.lblMassUploadFile);
            this.groupBoxMassUpload.Controls.Add(this.btnMassUpload);
            this.groupBoxMassUpload.Controls.Add(this.label5);
            this.groupBoxMassUpload.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxMassUpload.Location = new System.Drawing.Point(13, 331);
            this.groupBoxMassUpload.Name = "groupBoxMassUpload";
            this.groupBoxMassUpload.Size = new System.Drawing.Size(1031, 57);
            this.groupBoxMassUpload.TabIndex = 35;
            this.groupBoxMassUpload.TabStop = false;
            this.groupBoxMassUpload.Text = "Mass upload";
            // 
            // lblMassUploadFile
            // 
            this.lblMassUploadFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblMassUploadFile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMassUploadFile.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMassUploadFile.Location = new System.Drawing.Point(118, 23);
            this.lblMassUploadFile.Name = "lblMassUploadFile";
            this.lblMassUploadFile.Size = new System.Drawing.Size(740, 20);
            this.lblMassUploadFile.TabIndex = 0;
            // 
            // btnMassUpload
            // 
            this.btnMassUpload.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMassUpload.Location = new System.Drawing.Point(882, 20);
            this.btnMassUpload.Name = "btnMassUpload";
            this.btnMassUpload.Size = new System.Drawing.Size(135, 23);
            this.btnMassUpload.TabIndex = 10;
            this.btnMassUpload.Text = "Upload";
            this.btnMassUpload.UseVisualStyleBackColor = true;
            this.btnMassUpload.Click += new System.EventHandler(this.btnMassUpload_Click);
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(8, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 21);
            this.label5.TabIndex = 15;
            this.label5.Text = "Mass Upload File";
            // 
            // InvoicingTransaction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 831);
            this.Controls.Add(this.groupBoxMassUpload);
            this.Controls.Add(this.groupBoxMails);
            this.Controls.Add(this.groupBoxMerge);
            this.Controls.Add(this.cmbYear);
            this.Controls.Add(this.lblYear);
            this.Controls.Add(this.cmbMonth);
            this.Controls.Add(this.chkRemainingTrans);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.rtbSummaryReport);
            this.Controls.Add(this.ctl_progress);
            this.Controls.Add(this.grpBoxInvoices);
            this.Controls.Add(this.menuMain);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuMain;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(650, 370);
            this.Name = "InvoicingTransaction";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Invoicing Efficiency: Transaction Overview";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ExitApplication);
            this.menuMain.ResumeLayout(false);
            this.menuMain.PerformLayout();
            this.grpBoxInvoices.ResumeLayout(false);
            this.grpBoxInvoices.PerformLayout();
            this.groupBoxMerge.ResumeLayout(false);
            this.groupBoxMails.ResumeLayout(false);
            this.groupBoxMassUpload.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.MenuStrip menuMain;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuFile_Exit;
        private System.Windows.Forms.ToolStripMenuItem menuSettings;
        private System.Windows.Forms.ToolStripMenuItem menuSetUpSettings;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuHelp_About;
        private System.Windows.Forms.GroupBox grpBoxInvoices;
        private System.Windows.Forms.Label lbSourceFile;
        private System.Windows.Forms.Label lbRuleFile;
        private System.Windows.Forms.ProgressBar ctl_progress;
        private System.Windows.Forms.RichTextBox rtbSummaryReport;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbRuleFile;
        private System.Windows.Forms.ComboBox cmbMonth;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.CheckBox chkRemainingTrans;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.ComboBox cmbYear;
        private System.Windows.Forms.OpenFileDialog openFileBatchMode;
        private System.Windows.Forms.Label lbSite;
        private System.Windows.Forms.ComboBox cmbSite;
        private System.Windows.Forms.Button btnGenerateInvoices;
        private System.Windows.Forms.Button buttonEditSites;
        private System.Windows.Forms.Label lblSourceFileInfo;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.GroupBox groupBoxMerge;
        private System.Windows.Forms.Button btnMergeInvoices;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBoxMails;
        private System.Windows.Forms.Button btnSendMails;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMergeInfoFilePath;
        private System.Windows.Forms.Label lblFromEmail;
        private System.Windows.Forms.Label lblSourceFileName;
        private System.Windows.Forms.Label lblSourceFileNameInfo;
        private System.Windows.Forms.GroupBox groupBoxMassUpload;
        private System.Windows.Forms.Label lblMassUploadFile;
        private System.Windows.Forms.Button btnMassUpload;
        private System.Windows.Forms.Label label5;
    }
}

