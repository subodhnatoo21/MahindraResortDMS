namespace MahindraResortDMS.UI.Controls
{
    partial class ucCartonConfiguration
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ucCartonConfiguration));
            this.pnlMain = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.gbConfiguration = new System.Windows.Forms.GroupBox();
            this.gbCartonSize = new System.Windows.Forms.GroupBox();
            this.dgvCartonConfiguration = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatusID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CAFStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FolderSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblFolder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtFormSize = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.lblFolderSize = new System.Windows.Forms.Label();
            this.txtFolderSize = new KaireeSystemsNumberTextBox.NumberTextBox();
            this.cmbAgency = new System.Windows.Forms.ComboBox();
            this.lblAgencyName = new System.Windows.Forms.Label();
            this.tsToolBox = new System.Windows.Forms.ToolStrip();
            this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.pnlMain.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.gbConfiguration.SuspendLayout();
            this.gbCartonSize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartonConfiguration)).BeginInit();
            this.tsToolBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlMain.Controls.Add(this.groupBox2);
            this.pnlMain.Controls.Add(this.gbConfiguration);
            this.pnlMain.Location = new System.Drawing.Point(46, 48);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(617, 384);
            this.pnlMain.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnExit);
            this.groupBox2.Controls.Add(this.btnSave);
            this.groupBox2.Controls.Add(this.btnReset);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(119, 294);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(379, 57);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.Location = new System.Drawing.Point(206, 17);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(85, 23);
            this.btnExit.TabIndex = 3;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(88, 17);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 23);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(179, 17);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(21, 23);
            this.btnReset.TabIndex = 2;
            this.btnReset.Text = "&Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Visible = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // gbConfiguration
            // 
            this.gbConfiguration.Controls.Add(this.gbCartonSize);
            this.gbConfiguration.Controls.Add(this.label2);
            this.gbConfiguration.Controls.Add(this.label1);
            this.gbConfiguration.Controls.Add(this.label3);
            this.gbConfiguration.Controls.Add(this.txtFormSize);
            this.gbConfiguration.Controls.Add(this.lblFolderSize);
            this.gbConfiguration.Controls.Add(this.txtFolderSize);
            this.gbConfiguration.Controls.Add(this.cmbAgency);
            this.gbConfiguration.Controls.Add(this.lblAgencyName);
            this.gbConfiguration.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbConfiguration.Location = new System.Drawing.Point(64, 23);
            this.gbConfiguration.Name = "gbConfiguration";
            this.gbConfiguration.Size = new System.Drawing.Size(488, 271);
            this.gbConfiguration.TabIndex = 0;
            this.gbConfiguration.TabStop = false;
            this.gbConfiguration.Text = "For All Agency";
            // 
            // gbCartonSize
            // 
            this.gbCartonSize.Controls.Add(this.dgvCartonConfiguration);
            this.gbCartonSize.Location = new System.Drawing.Point(6, 36);
            this.gbCartonSize.Name = "gbCartonSize";
            this.gbCartonSize.Size = new System.Drawing.Size(476, 184);
            this.gbCartonSize.TabIndex = 16;
            this.gbCartonSize.TabStop = false;
            this.gbCartonSize.Text = "1 Carton =";
            // 
            // dgvCartonConfiguration
            // 
            this.dgvCartonConfiguration.AllowUserToAddRows = false;
            this.dgvCartonConfiguration.AllowUserToDeleteRows = false;
            this.dgvCartonConfiguration.AllowUserToResizeColumns = false;
            this.dgvCartonConfiguration.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCartonConfiguration.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCartonConfiguration.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCartonConfiguration.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCartonConfiguration.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.CAFStatusID,
            this.CAFStatus,
            this.FolderSize,
            this.lblFolder});
            this.dgvCartonConfiguration.Location = new System.Drawing.Point(6, 26);
            this.dgvCartonConfiguration.MultiSelect = false;
            this.dgvCartonConfiguration.Name = "dgvCartonConfiguration";
            this.dgvCartonConfiguration.RowHeadersVisible = false;
            this.dgvCartonConfiguration.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCartonConfiguration.Size = new System.Drawing.Size(464, 136);
            this.dgvCartonConfiguration.TabIndex = 2;
            this.dgvCartonConfiguration.DataError += new System.Windows.Forms.DataGridViewDataErrorEventHandler(this.dgvCartonConfiguration_DataError);
            // 
            // ID
            // 
            this.ID.DataPropertyName = "ID";
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.Visible = false;
            // 
            // CAFStatusID
            // 
            this.CAFStatusID.DataPropertyName = "CAFStatusID";
            this.CAFStatusID.HeaderText = "CAFStatusID";
            this.CAFStatusID.Name = "CAFStatusID";
            this.CAFStatusID.Visible = false;
            // 
            // CAFStatus
            // 
            this.CAFStatus.DataPropertyName = "CAFStatus";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.CAFStatus.DefaultCellStyle = dataGridViewCellStyle2;
            this.CAFStatus.HeaderText = "CAF Status";
            this.CAFStatus.Name = "CAFStatus";
            this.CAFStatus.ReadOnly = true;
            // 
            // FolderSize
            // 
            this.FolderSize.DataPropertyName = "FolderSize";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.FolderSize.DefaultCellStyle = dataGridViewCellStyle3;
            this.FolderSize.HeaderText = "Folder Size";
            this.FolderSize.MaxInputLength = 3;
            this.FolderSize.Name = "FolderSize";
            // 
            // lblFolder
            // 
            this.lblFolder.DataPropertyName = "lblFolder";
            this.lblFolder.HeaderText = "";
            this.lblFolder.Name = "lblFolder";
            this.lblFolder.ReadOnly = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(135, 241);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 14);
            this.label2.TabIndex = 15;
            this.label2.Text = "1 Folder =";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(544, 119);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 14);
            this.label1.TabIndex = 14;
            this.label1.Text = "= 1 Carton";
            this.label1.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(272, 240);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 14);
            this.label3.TabIndex = 12;
            this.label3.Text = "Forms";
            // 
            // txtFormSize
            // 
            this.txtFormSize.AllowDecimal = false;
            this.txtFormSize.AllowMinusSign = false;
            this.txtFormSize.BackColor = System.Drawing.SystemColors.Info;
            this.txtFormSize.DecimalPlaces = 0;
            this.txtFormSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFormSize.Location = new System.Drawing.Point(217, 238);
            this.txtFormSize.MaxLength = 3;
            this.txtFormSize.Name = "txtFormSize";
            this.txtFormSize.ReadOnly = true;
            this.txtFormSize.Size = new System.Drawing.Size(49, 20);
            this.txtFormSize.TabIndex = 13;
            this.txtFormSize.TabStop = false;
            this.txtFormSize.Text = "100";
            this.txtFormSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblFolderSize
            // 
            this.lblFolderSize.AutoSize = true;
            this.lblFolderSize.Location = new System.Drawing.Point(544, 79);
            this.lblFolderSize.Name = "lblFolderSize";
            this.lblFolderSize.Size = new System.Drawing.Size(85, 14);
            this.lblFolderSize.TabIndex = 10;
            this.lblFolderSize.Text = "Folder Size :";
            this.lblFolderSize.Visible = false;
            // 
            // txtFolderSize
            // 
            this.txtFolderSize.AllowDecimal = false;
            this.txtFolderSize.AllowMinusSign = false;
            this.txtFolderSize.BackColor = System.Drawing.SystemColors.Info;
            this.txtFolderSize.DecimalPlaces = 0;
            this.txtFolderSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFolderSize.Location = new System.Drawing.Point(556, 96);
            this.txtFolderSize.MaxLength = 2;
            this.txtFolderSize.Name = "txtFolderSize";
            this.txtFolderSize.Size = new System.Drawing.Size(39, 20);
            this.txtFolderSize.TabIndex = 11;
            this.txtFolderSize.TabStop = false;
            this.txtFolderSize.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtFolderSize.Visible = false;
            // 
            // cmbAgency
            // 
            this.cmbAgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAgency.FormattingEnabled = true;
            this.cmbAgency.Location = new System.Drawing.Point(557, 54);
            this.cmbAgency.Name = "cmbAgency";
            this.cmbAgency.Size = new System.Drawing.Size(38, 22);
            this.cmbAgency.TabIndex = 9;
            this.cmbAgency.Visible = false;
            this.cmbAgency.SelectedIndexChanged += new System.EventHandler(this.cmbAgency_SelectedIndexChanged);
            // 
            // lblAgencyName
            // 
            this.lblAgencyName.AutoSize = true;
            this.lblAgencyName.Location = new System.Drawing.Point(519, 28);
            this.lblAgencyName.Name = "lblAgencyName";
            this.lblAgencyName.Size = new System.Drawing.Size(101, 14);
            this.lblAgencyName.TabIndex = 8;
            this.lblAgencyName.Text = "Agency Name :";
            this.lblAgencyName.Visible = false;
            // 
            // tsToolBox
            // 
            this.tsToolBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("tsToolBox.BackgroundImage")));
            this.tsToolBox.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsToolBox.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripButton1,
            this.toolStripLabel1});
            this.tsToolBox.Location = new System.Drawing.Point(0, 0);
            this.tsToolBox.Name = "tsToolBox";
            this.tsToolBox.Size = new System.Drawing.Size(716, 25);
            this.tsToolBox.TabIndex = 65;
            this.tsToolBox.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            this.toolStripButton1.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripButton1.AutoSize = false;
            this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton1.Image = global::MahindraResortDMS.UI.Properties.Resources.Close;
            this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton1.Name = "toolStripButton1";
            this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton1.Text = "Close";
            this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.toolStripLabel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(124, 22);
            this.toolStripLabel1.Text = "Carton Configuration";
            // 
            // ucCartonConfiguration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tsToolBox);
            this.Controls.Add(this.pnlMain);
            this.Name = "ucCartonConfiguration";
            this.Size = new System.Drawing.Size(716, 447);
            this.Load += new System.EventHandler(this.ucCartonConfiguration_Load);
            this.pnlMain.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.gbConfiguration.ResumeLayout(false);
            this.gbConfiguration.PerformLayout();
            this.gbCartonSize.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCartonConfiguration)).EndInit();
            this.tsToolBox.ResumeLayout(false);
            this.tsToolBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox gbConfiguration;
        private System.Windows.Forms.ToolStrip tsToolBox;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton toolStripButton1;
        private System.Windows.Forms.ComboBox cmbAgency;
        private System.Windows.Forms.Label lblAgencyName;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label label3;
        private KaireeSystemsNumberTextBox.NumberTextBox txtFormSize;
        private System.Windows.Forms.Label lblFolderSize;
        private KaireeSystemsNumberTextBox.NumberTextBox txtFolderSize;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbCartonSize;
        private System.Windows.Forms.DataGridView dgvCartonConfiguration;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatusID;
        private System.Windows.Forms.DataGridViewTextBoxColumn CAFStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn FolderSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn lblFolder;
    }
}
