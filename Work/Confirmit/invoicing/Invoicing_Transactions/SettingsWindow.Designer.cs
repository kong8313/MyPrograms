
namespace InvoicingTransactions
{
    partial class SettingsWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsWindow));
            this.btRestore = new System.Windows.Forms.Button();
            this.btOK = new System.Windows.Forms.Button();
            this.btCancel = new System.Windows.Forms.Button();
            this.folderBrowserDialogSourceFileLocation = new System.Windows.Forms.FolderBrowserDialog();
            this.openFileDialog_Templates = new System.Windows.Forms.OpenFileDialog();
            this.tbcSettings = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtRuleFilesFolder = new System.Windows.Forms.TextBox();
            this.btnChangeRuleFilesFolder = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtPivotTablesFolder = new System.Windows.Forms.TextBox();
            this.btChangePivotTablesFolder = new System.Windows.Forms.Button();
            this.grpFileLocation = new System.Windows.Forms.GroupBox();
            this.txtSourceFilesFolder = new System.Windows.Forms.TextBox();
            this.btChangeSourceFilesFolder = new System.Windows.Forms.Button();
            this.grpExclude = new System.Windows.Forms.GroupBox();
            this.chkMinTrans = new System.Windows.Forms.CheckBox();
            this.lblMinNumTrans = new System.Windows.Forms.Label();
            this.minNumTrans = new System.Windows.Forms.NumericUpDown();
            this.chkExcludeNULLs = new System.Windows.Forms.CheckBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtInvoiceFolder = new System.Windows.Forms.TextBox();
            this.btChangeInvoicesFolder = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTemplateFilePath = new System.Windows.Forms.TextBox();
            this.btChangeTemplateFilePath = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btChangeCompaniesFilePath = new System.Windows.Forms.Button();
            this.txtCompaniesFilePath = new System.Windows.Forms.TextBox();
            this.groupEmailAddress = new System.Windows.Forms.GroupBox();
            this.txtEmailAddress = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtMassUploadFilePath = new System.Windows.Forms.TextBox();
            this.btnChangeMassUploadFilePath = new System.Windows.Forms.Button();
            this.tbcSettings.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.grpFileLocation.SuspendLayout();
            this.grpExclude.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.minNumTrans)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupEmailAddress.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btRestore
            // 
            this.btRestore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btRestore.Location = new System.Drawing.Point(21, 48);
            this.btRestore.Name = "btRestore";
            this.btRestore.Size = new System.Drawing.Size(89, 23);
            this.btRestore.TabIndex = 20;
            this.btRestore.Text = "Restore Default";
            this.btRestore.UseVisualStyleBackColor = true;
            this.btRestore.Click += new System.EventHandler(this.btRestore_Click);
            // 
            // btOK
            // 
            this.btOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btOK.Location = new System.Drawing.Point(638, 308);
            this.btOK.Name = "btOK";
            this.btOK.Size = new System.Drawing.Size(75, 23);
            this.btOK.TabIndex = 20;
            this.btOK.Text = "OK";
            this.btOK.UseVisualStyleBackColor = true;
            this.btOK.Click += new System.EventHandler(this.btOK_Click);
            // 
            // btCancel
            // 
            this.btCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btCancel.Location = new System.Drawing.Point(728, 308);
            this.btCancel.Name = "btCancel";
            this.btCancel.Size = new System.Drawing.Size(75, 23);
            this.btCancel.TabIndex = 25;
            this.btCancel.Text = "Cancel";
            this.btCancel.UseVisualStyleBackColor = true;
            this.btCancel.Click += new System.EventHandler(this.btCancel_Click);
            // 
            // folderBrowserDialogSourceFileLocation
            // 
            this.folderBrowserDialogSourceFileLocation.RootFolder = System.Environment.SpecialFolder.MyComputer;
            // 
            // openFileDialog_Templates
            // 
            this.openFileDialog_Templates.Filter = "Excel Files | *.xls";
            // 
            // tbcSettings
            // 
            this.tbcSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbcSettings.Controls.Add(this.tabPage1);
            this.tbcSettings.Controls.Add(this.tabPage2);
            this.tbcSettings.Controls.Add(this.tabPage3);
            this.tbcSettings.Controls.Add(this.tabPage4);
            this.tbcSettings.Location = new System.Drawing.Point(3, 1);
            this.tbcSettings.Name = "tbcSettings";
            this.tbcSettings.SelectedIndex = 0;
            this.tbcSettings.Size = new System.Drawing.Size(804, 301);
            this.tbcSettings.TabIndex = 7;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox5);
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.grpFileLocation);
            this.tabPage1.Controls.Add(this.grpExclude);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(796, 275);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "General";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.txtRuleFilesFolder);
            this.groupBox5.Controls.Add(this.btnChangeRuleFilesFolder);
            this.groupBox5.Location = new System.Drawing.Point(9, 73);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(781, 50);
            this.groupBox5.TabIndex = 5;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Rules Folder";
            // 
            // txtRuleFilesFolder
            // 
            this.txtRuleFilesFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRuleFilesFolder.Location = new System.Drawing.Point(10, 21);
            this.txtRuleFilesFolder.Name = "txtRuleFilesFolder";
            this.txtRuleFilesFolder.Size = new System.Drawing.Size(680, 20);
            this.txtRuleFilesFolder.TabIndex = 0;
            // 
            // btnChangeRuleFilesFolder
            // 
            this.btnChangeRuleFilesFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangeRuleFilesFolder.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnChangeRuleFilesFolder.Location = new System.Drawing.Point(697, 19);
            this.btnChangeRuleFilesFolder.Name = "btnChangeRuleFilesFolder";
            this.btnChangeRuleFilesFolder.Size = new System.Drawing.Size(75, 23);
            this.btnChangeRuleFilesFolder.TabIndex = 5;
            this.btnChangeRuleFilesFolder.Text = "Change";
            this.btnChangeRuleFilesFolder.UseVisualStyleBackColor = true;
            this.btnChangeRuleFilesFolder.Click += new System.EventHandler(this.btnChangeRuleFilesFolder_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.txtPivotTablesFolder);
            this.groupBox2.Controls.Add(this.btChangePivotTablesFolder);
            this.groupBox2.Location = new System.Drawing.Point(9, 129);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(778, 50);
            this.groupBox2.TabIndex = 10;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Pivot Tables Folder";
            // 
            // txtPivotTablesFolder
            // 
            this.txtPivotTablesFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPivotTablesFolder.Location = new System.Drawing.Point(10, 17);
            this.txtPivotTablesFolder.Name = "txtPivotTablesFolder";
            this.txtPivotTablesFolder.Size = new System.Drawing.Size(680, 20);
            this.txtPivotTablesFolder.TabIndex = 0;
            // 
            // btChangePivotTablesFolder
            // 
            this.btChangePivotTablesFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btChangePivotTablesFolder.Location = new System.Drawing.Point(697, 15);
            this.btChangePivotTablesFolder.Name = "btChangePivotTablesFolder";
            this.btChangePivotTablesFolder.Size = new System.Drawing.Size(75, 23);
            this.btChangePivotTablesFolder.TabIndex = 5;
            this.btChangePivotTablesFolder.Text = "Change";
            this.btChangePivotTablesFolder.UseVisualStyleBackColor = true;
            this.btChangePivotTablesFolder.Click += new System.EventHandler(this.btChangePivotTablesFolder_Click);
            // 
            // grpFileLocation
            // 
            this.grpFileLocation.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpFileLocation.Controls.Add(this.txtSourceFilesFolder);
            this.grpFileLocation.Controls.Add(this.btChangeSourceFilesFolder);
            this.grpFileLocation.Location = new System.Drawing.Point(9, 17);
            this.grpFileLocation.Name = "grpFileLocation";
            this.grpFileLocation.Size = new System.Drawing.Size(778, 50);
            this.grpFileLocation.TabIndex = 0;
            this.grpFileLocation.TabStop = false;
            this.grpFileLocation.Text = "Source Files Folder";
            // 
            // txtSourceFilesFolder
            // 
            this.txtSourceFilesFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSourceFilesFolder.Location = new System.Drawing.Point(10, 21);
            this.txtSourceFilesFolder.Name = "txtSourceFilesFolder";
            this.txtSourceFilesFolder.Size = new System.Drawing.Size(680, 20);
            this.txtSourceFilesFolder.TabIndex = 0;
            // 
            // btChangeSourceFilesFolder
            // 
            this.btChangeSourceFilesFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btChangeSourceFilesFolder.Location = new System.Drawing.Point(697, 19);
            this.btChangeSourceFilesFolder.Name = "btChangeSourceFilesFolder";
            this.btChangeSourceFilesFolder.Size = new System.Drawing.Size(75, 23);
            this.btChangeSourceFilesFolder.TabIndex = 5;
            this.btChangeSourceFilesFolder.Text = "Change";
            this.btChangeSourceFilesFolder.UseVisualStyleBackColor = true;
            this.btChangeSourceFilesFolder.Click += new System.EventHandler(this.btChangeSourceFilesFolder_Click);
            // 
            // grpExclude
            // 
            this.grpExclude.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpExclude.Controls.Add(this.chkMinTrans);
            this.grpExclude.Controls.Add(this.lblMinNumTrans);
            this.grpExclude.Controls.Add(this.minNumTrans);
            this.grpExclude.Controls.Add(this.btRestore);
            this.grpExclude.Controls.Add(this.chkExcludeNULLs);
            this.grpExclude.Location = new System.Drawing.Point(9, 185);
            this.grpExclude.Name = "grpExclude";
            this.grpExclude.Size = new System.Drawing.Size(778, 77);
            this.grpExclude.TabIndex = 15;
            this.grpExclude.TabStop = false;
            this.grpExclude.Text = "Excludes";
            // 
            // chkMinTrans
            // 
            this.chkMinTrans.AutoSize = true;
            this.chkMinTrans.Checked = true;
            this.chkMinTrans.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMinTrans.Location = new System.Drawing.Point(237, 23);
            this.chkMinTrans.Name = "chkMinTrans";
            this.chkMinTrans.Size = new System.Drawing.Size(213, 17);
            this.chkMinTrans.TabIndex = 5;
            this.chkMinTrans.Text = "Minimum Number Transactions (Type 1)";
            this.chkMinTrans.UseVisualStyleBackColor = true;
            this.chkMinTrans.CheckedChanged += new System.EventHandler(this.chkMinTrans_CheckedChanged);
            // 
            // lblMinNumTrans
            // 
            this.lblMinNumTrans.AutoSize = true;
            this.lblMinNumTrans.Location = new System.Drawing.Point(332, 48);
            this.lblMinNumTrans.Name = "lblMinNumTrans";
            this.lblMinNumTrans.Size = new System.Drawing.Size(64, 13);
            this.lblMinNumTrans.TabIndex = 2;
            this.lblMinNumTrans.Text = "Min Number";
            // 
            // minNumTrans
            // 
            this.minNumTrans.Location = new System.Drawing.Point(402, 46);
            this.minNumTrans.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.minNumTrans.Name = "minNumTrans";
            this.minNumTrans.Size = new System.Drawing.Size(46, 20);
            this.minNumTrans.TabIndex = 10;
            this.minNumTrans.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // chkExcludeNULLs
            // 
            this.chkExcludeNULLs.AutoSize = true;
            this.chkExcludeNULLs.Checked = true;
            this.chkExcludeNULLs.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkExcludeNULLs.Location = new System.Drawing.Point(21, 23);
            this.chkExcludeNULLs.Name = "chkExcludeNULLs";
            this.chkExcludeNULLs.Size = new System.Drawing.Size(129, 17);
            this.chkExcludeNULLs.TabIndex = 0;
            this.chkExcludeNULLs.Text = "Exclude NULL values";
            this.chkExcludeNULLs.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox4);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(796, 275);
            this.tabPage2.TabIndex = 2;
            this.tabPage2.Text = "Invoices Setup";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.label1);
            this.groupBox4.Controls.Add(this.txtInvoiceFolder);
            this.groupBox4.Controls.Add(this.btChangeInvoicesFolder);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.txtTemplateFilePath);
            this.groupBox4.Controls.Add(this.btChangeTemplateFilePath);
            this.groupBox4.Location = new System.Drawing.Point(17, 17);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(740, 145);
            this.groupBox4.TabIndex = 0;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Prepaid Transaction Overview Files Location";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(9, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Invoices Folder";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // txtInvoiceFolder
            // 
            this.txtInvoiceFolder.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInvoiceFolder.Location = new System.Drawing.Point(12, 114);
            this.txtInvoiceFolder.Name = "txtInvoiceFolder";
            this.txtInvoiceFolder.Size = new System.Drawing.Size(641, 20);
            this.txtInvoiceFolder.TabIndex = 10;
            // 
            // btChangeInvoicesFolder
            // 
            this.btChangeInvoicesFolder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btChangeInvoicesFolder.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btChangeInvoicesFolder.Location = new System.Drawing.Point(659, 112);
            this.btChangeInvoicesFolder.Name = "btChangeInvoicesFolder";
            this.btChangeInvoicesFolder.Size = new System.Drawing.Size(75, 23);
            this.btChangeInvoicesFolder.TabIndex = 15;
            this.btChangeInvoicesFolder.Text = "Change";
            this.btChangeInvoicesFolder.UseVisualStyleBackColor = true;
            this.btChangeInvoicesFolder.Click += new System.EventHandler(this.btChangeInvoicesFolder_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label2.Location = new System.Drawing.Point(12, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(95, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Template File Path";
            // 
            // txtTemplateFilePath
            // 
            this.txtTemplateFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTemplateFilePath.Location = new System.Drawing.Point(15, 48);
            this.txtTemplateFilePath.Name = "txtTemplateFilePath";
            this.txtTemplateFilePath.Size = new System.Drawing.Size(638, 20);
            this.txtTemplateFilePath.TabIndex = 0;
            // 
            // btChangeTemplateFilePath
            // 
            this.btChangeTemplateFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btChangeTemplateFilePath.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btChangeTemplateFilePath.Location = new System.Drawing.Point(659, 46);
            this.btChangeTemplateFilePath.Name = "btChangeTemplateFilePath";
            this.btChangeTemplateFilePath.Size = new System.Drawing.Size(75, 23);
            this.btChangeTemplateFilePath.TabIndex = 5;
            this.btChangeTemplateFilePath.Text = "Change";
            this.btChangeTemplateFilePath.UseVisualStyleBackColor = true;
            this.btChangeTemplateFilePath.Click += new System.EventHandler(this.btChangeTemplateFilePath_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.groupBox3);
            this.tabPage3.Controls.Add(this.groupEmailAddress);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(796, 275);
            this.tabPage3.TabIndex = 3;
            this.tabPage3.Text = "Email";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.btChangeCompaniesFilePath);
            this.groupBox3.Controls.Add(this.txtCompaniesFilePath);
            this.groupBox3.Location = new System.Drawing.Point(15, 127);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(736, 64);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Companies File Path";
            // 
            // btChangeCompaniesFilePath
            // 
            this.btChangeCompaniesFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btChangeCompaniesFilePath.Location = new System.Drawing.Point(649, 26);
            this.btChangeCompaniesFilePath.Name = "btChangeCompaniesFilePath";
            this.btChangeCompaniesFilePath.Size = new System.Drawing.Size(75, 23);
            this.btChangeCompaniesFilePath.TabIndex = 5;
            this.btChangeCompaniesFilePath.Text = "Change";
            this.btChangeCompaniesFilePath.UseVisualStyleBackColor = true;
            this.btChangeCompaniesFilePath.Click += new System.EventHandler(this.btChangeCompaniesFilePath_Click);
            // 
            // txtCompaniesFilePath
            // 
            this.txtCompaniesFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCompaniesFilePath.Location = new System.Drawing.Point(14, 28);
            this.txtCompaniesFilePath.Name = "txtCompaniesFilePath";
            this.txtCompaniesFilePath.Size = new System.Drawing.Size(626, 20);
            this.txtCompaniesFilePath.TabIndex = 0;
            // 
            // groupEmailAddress
            // 
            this.groupEmailAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupEmailAddress.Controls.Add(this.txtEmailAddress);
            this.groupEmailAddress.Location = new System.Drawing.Point(15, 28);
            this.groupEmailAddress.Name = "groupEmailAddress";
            this.groupEmailAddress.Size = new System.Drawing.Size(743, 82);
            this.groupEmailAddress.TabIndex = 0;
            this.groupEmailAddress.TabStop = false;
            this.groupEmailAddress.Text = "From Email Address";
            // 
            // txtEmailAddress
            // 
            this.txtEmailAddress.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmailAddress.Location = new System.Drawing.Point(14, 31);
            this.txtEmailAddress.Name = "txtEmailAddress";
            this.txtEmailAddress.Size = new System.Drawing.Size(710, 20);
            this.txtEmailAddress.TabIndex = 0;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.ForeColor = System.Drawing.Color.OrangeRed;
            this.label9.Location = new System.Drawing.Point(28, 133);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(98, 13);
            this.label9.TabIndex = 6;
            this.label9.Text = "RULE file AUS Site";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.OrangeRed;
            this.label3.Location = new System.Drawing.Point(29, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "RULE file US Site";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.OrangeRed;
            this.label6.Location = new System.Drawing.Point(29, 24);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 13);
            this.label6.TabIndex = 3;
            this.label6.Text = "RULE file UK Site";
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.groupBox1);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(796, 275);
            this.tabPage4.TabIndex = 4;
            this.tabPage4.Text = "Mass Upload";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.txtMassUploadFilePath);
            this.groupBox1.Controls.Add(this.btnChangeMassUploadFilePath);
            this.groupBox1.Location = new System.Drawing.Point(5, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(778, 50);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Mass Upload File Path";
            // 
            // txtMassUploadFilePath
            // 
            this.txtMassUploadFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtMassUploadFilePath.Location = new System.Drawing.Point(10, 21);
            this.txtMassUploadFilePath.Name = "txtMassUploadFilePath";
            this.txtMassUploadFilePath.Size = new System.Drawing.Size(680, 20);
            this.txtMassUploadFilePath.TabIndex = 0;
            // 
            // btnChangeMassUploadFilePath
            // 
            this.btnChangeMassUploadFilePath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnChangeMassUploadFilePath.Location = new System.Drawing.Point(697, 19);
            this.btnChangeMassUploadFilePath.Name = "btnChangeMassUploadFilePath";
            this.btnChangeMassUploadFilePath.Size = new System.Drawing.Size(75, 23);
            this.btnChangeMassUploadFilePath.TabIndex = 5;
            this.btnChangeMassUploadFilePath.Text = "Change";
            this.btnChangeMassUploadFilePath.UseVisualStyleBackColor = true;
            this.btnChangeMassUploadFilePath.Click += new System.EventHandler(this.btnChangeMassUploadFilePath_Click);
            // 
            // SettingsWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 341);
            this.Controls.Add(this.tbcSettings);
            this.Controls.Add(this.btCancel);
            this.Controls.Add(this.btOK);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(515, 380);
            this.Name = "SettingsWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Importing Settings";
            this.tbcSettings.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.grpFileLocation.ResumeLayout(false);
            this.grpFileLocation.PerformLayout();
            this.grpExclude.ResumeLayout(false);
            this.grpExclude.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.minNumTrans)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupEmailAddress.ResumeLayout(false);
            this.groupEmailAddress.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btRestore;
        private System.Windows.Forms.Button btOK;
        private System.Windows.Forms.Button btCancel;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialogSourceFileLocation;
        private System.Windows.Forms.TabControl tbcSettings;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox grpFileLocation;
        private System.Windows.Forms.TextBox txtSourceFilesFolder;
        private System.Windows.Forms.Button btChangeSourceFilesFolder;
        private System.Windows.Forms.GroupBox grpExclude;
        private System.Windows.Forms.CheckBox chkMinTrans;
        private System.Windows.Forms.Label lblMinNumTrans;
        private System.Windows.Forms.NumericUpDown minNumTrans;
        private System.Windows.Forms.CheckBox chkExcludeNULLs;
        private System.Windows.Forms.OpenFileDialog openFileDialog_Templates;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtInvoiceFolder;
        private System.Windows.Forms.Button btChangeInvoicesFolder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTemplateFilePath;
        private System.Windows.Forms.Button btChangeTemplateFilePath;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtPivotTablesFolder;
        private System.Windows.Forms.Button btChangePivotTablesFolder;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox txtEmailAddress;
        private System.Windows.Forms.GroupBox groupEmailAddress;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btChangeCompaniesFilePath;
        private System.Windows.Forms.TextBox txtCompaniesFilePath;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtRuleFilesFolder;
        private System.Windows.Forms.Button btnChangeRuleFilesFolder;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtMassUploadFilePath;
        private System.Windows.Forms.Button btnChangeMassUploadFilePath;
    }
}